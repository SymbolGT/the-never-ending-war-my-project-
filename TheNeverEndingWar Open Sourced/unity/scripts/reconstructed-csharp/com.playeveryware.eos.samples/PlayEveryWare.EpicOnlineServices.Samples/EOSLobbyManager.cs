using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.Lobby;
using Epic.OnlineServices.RTC;
using Epic.OnlineServices.RTCAudio;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000027")]
public class EOSLobbyManager : IEOSSubManager
{
	[Token(Token = "0x2000028")]
	public delegate void OnLobbyCallback(Result result);

	[Token(Token = "0x2000029")]
	public delegate void OnLobbySearchCallback(Result result);

	[Token(Token = "0x200002A")]
	public delegate void OnMemberUpdateCallback(string LobbyId, ProductUserId MemberId);

	[Token(Token = "0x200002B")]
	public class LobbyChangeEventArgs
	{
		[Token(Token = "0x17000005")]
		[field: Token(Token = "0x40000D4")]
		[field: FieldOffset(Offset = "0x10")]
		public string LobbyId
		{
			[Token(Token = "0x600014F")]
			[Address(RVA = "0x1C0C128", Offset = "0x1C08128", Length = "0x8")]
			get;
		}

		[Token(Token = "0x17000006")]
		[field: Token(Token = "0x40000D5")]
		[field: FieldOffset(Offset = "0x18")]
		public LobbyChangeType LobbyChangeType
		{
			[Token(Token = "0x6000150")]
			[Address(RVA = "0x1C0C130", Offset = "0x1C08130", Length = "0x8")]
			get;
		}

		[Token(Token = "0x6000151")]
		[Address(RVA = "0x1C0C138", Offset = "0x1C08138", Length = "0x3C")]
		public LobbyChangeEventArgs(string lobbyId, LobbyChangeType changeType)
		{
			object obj = this + 16;
			obj = lobbyId;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x200002C")]
	public delegate void LobbyChangeEventHandler(object sender, LobbyChangeEventArgs e);

	[CompilerGenerated]
	[Token(Token = "0x200002E")]
	private sealed class _003C_003Ec__DisplayClass69_0
	{
		[Token(Token = "0x40000E2")]
		[FieldOffset(Offset = "0x10")]
		public ProductUserId targetUserId;

		[Token(Token = "0x6000163")]
		[Address(RVA = "0x1C0C8B8", Offset = "0x1C088B8", Length = "0x8")]
		public _003C_003Ec__DisplayClass69_0()
		{
		}

		[Token(Token = "0x6000164")]
		[Address(RVA = "0x1C0C8C0", Offset = "0x1C088C0", Length = "0x20")]
		internal bool _003CToggleMute_003Eb__0(LobbyMember x)
		{
			if (x != null)
			{
				return x.ProductId == targetUserId;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200002F")]
	private sealed class _003C_003Ec__DisplayClass70_0
	{
		[Token(Token = "0x40000E3")]
		[FieldOffset(Offset = "0x10")]
		public ProductUserId targetProductUserId;

		[Token(Token = "0x6000165")]
		[Address(RVA = "0x1C0C8E0", Offset = "0x1C088E0", Length = "0x8")]
		public _003C_003Ec__DisplayClass70_0()
		{
		}

		[Token(Token = "0x6000166")]
		[Address(RVA = "0x1C0C8E8", Offset = "0x1C088E8", Length = "0x20")]
		internal bool _003CSetMemberMuteStatus_003Eb__0(LobbyMember x)
		{
			if (x != null)
			{
				return x.ProductId == targetProductUserId;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[Token(Token = "0x40000BD")]
	[FieldOffset(Offset = "0x10")]
	private Lobby CurrentLobby;

	[Token(Token = "0x40000BE")]
	[FieldOffset(Offset = "0x18")]
	private LobbyJoinRequest ActiveJoin;

	[Token(Token = "0x40000BF")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<ProductUserId, LobbyInvite> Invites;

	[Token(Token = "0x40000C0")]
	[FieldOffset(Offset = "0x28")]
	private LobbyInvite CurrentInvite;

	[Token(Token = "0x40000C1")]
	[FieldOffset(Offset = "0x30")]
	private LobbySearch CurrentSearch;

	[Token(Token = "0x40000C2")]
	[FieldOffset(Offset = "0x38")]
	private Dictionary<Lobby, LobbyDetails> SearchResults;

	[Token(Token = "0x40000C3")]
	[FieldOffset(Offset = "0x40")]
	private NotifyEventHandle LobbyUpdateNotification;

	[Token(Token = "0x40000C4")]
	[FieldOffset(Offset = "0x48")]
	private NotifyEventHandle LobbyMemberUpdateNotification;

	[Token(Token = "0x40000C5")]
	[FieldOffset(Offset = "0x50")]
	private NotifyEventHandle LobbyMemberStatusNotification;

	[Token(Token = "0x40000C6")]
	[FieldOffset(Offset = "0x58")]
	private NotifyEventHandle LobbyInviteNotification;

	[Token(Token = "0x40000C7")]
	[FieldOffset(Offset = "0x60")]
	private NotifyEventHandle LobbyInviteAcceptedNotification;

	[Token(Token = "0x40000C8")]
	[FieldOffset(Offset = "0x68")]
	private NotifyEventHandle JoinLobbyAcceptedNotification;

	[Token(Token = "0x40000C9")]
	[FieldOffset(Offset = "0x70")]
	private NotifyEventHandle LeaveLobbyRequestedNotification;

	[Token(Token = "0x40000CA")]
	private const ulong EOS_INVALID_NOTIFICATIONID = 0uL;

	[Token(Token = "0x40000CB")]
	[FieldOffset(Offset = "0x78")]
	public bool _Dirty = true;

	[Token(Token = "0x40000CC")]
	[FieldOffset(Offset = "0x80")]
	private OnLobbySearchCallback LobbySearchCallback;

	[Token(Token = "0x40000CD")]
	[FieldOffset(Offset = "0x88")]
	private List<OnMemberUpdateCallback> MemberUpdateCallbacks;

	[Token(Token = "0x40000CE")]
	public const string ATTRIBUTE_KEY_LEVEL = "LEVEL";

	[Token(Token = "0x40000CF")]
	public const string ATTRIBUTE_KEY_BUCKET = "bucket";

	[CompilerGenerated]
	[Token(Token = "0x40000D0")]
	[FieldOffset(Offset = "0x90")]
	private LobbyChangeEventHandler m_LobbyChanged;

	[Token(Token = "0x40000D1")]
	[FieldOffset(Offset = "0x98")]
	private List<Action> LobbyUpdateCallbacks;

	[Token(Token = "0x40000D2")]
	[FieldOffset(Offset = "0xA0")]
	private EOSUserInfoManager UserInfoManager;

	[Token(Token = "0x40000D3")]
	[FieldOffset(Offset = "0xA8")]
	public LocalRTCOptions? customLocalRTCOptions;

	[Token(Token = "0x14000003")]
	public event LobbyChangeEventHandler LobbyChanged
	{
		[CompilerGenerated]
		[Token(Token = "0x60000F4")]
		[Address(RVA = "0x1BF4910", Offset = "0x1BF0910", Length = "0xB0")]
		add
		{
			// not recovered: Unmanaged memory load: [3CE23C8]
			object obj = 0;
			object obj2 = this + 144;
			Delegate obj3 = (Delegate)obj2;
			Delegate obj6 = default;
			while (true)
			{
				Delegate obj4 = Delegate.Combine(obj3, value);
				if ((object)obj4 != null && obj4 != obj)
				{
					break;
				}
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj5 = (((object)obj6 != obj3) ? obj6 : obj3);
				// not recovered: Method not found @1835088
				bool flag = (object)obj5 != obj3;
				obj3 = obj5;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
		[CompilerGenerated]
		[Token(Token = "0x60000F5")]
		[Address(RVA = "0x1C00D08", Offset = "0x1BFCD08", Length = "0xB0")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CE23C8]
			object obj = 0;
			object obj2 = this + 144;
			Delegate obj3 = (Delegate)obj2;
			Delegate obj6 = default;
			while (true)
			{
				Delegate obj4 = Delegate.Remove(obj3, value);
				if ((object)obj4 != null && obj4 != obj)
				{
					break;
				}
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj5 = (((object)obj6 != obj3) ? obj6 : obj3);
				// not recovered: Method not found @1835088
				bool flag = (object)obj5 != obj3;
				obj3 = obj5;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
	}

	[Token(Token = "0x60000F6")]
	[Address(RVA = "0x1C00DB8", Offset = "0x1BFCDB8", Length = "0x28")]
	protected virtual void OnLobbyChanged(LobbyChangeEventArgs args)
	{
		LobbyChangeEventHandler lobbyChangeEventHandler = this.m_LobbyChanged;
		if (this.m_LobbyChanged != null)
		{
			IntPtr method_code = ((Delegate)lobbyChangeEventHandler).method_code;
			IntPtr method = ((Delegate)lobbyChangeEventHandler).method;
			IntPtr invoke_impl = ((Delegate)lobbyChangeEventHandler).invoke_impl;
			// not recovered: Indirect jump: v6 @ X4_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x60000F7")]
	[Address(RVA = "0x1C00DE0", Offset = "0x1BFCDE0", Length = "0x2AC")]
	public EOSLobbyManager()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE2AC8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE2A90]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE2AE0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE2AC0]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CE2AE8]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE2AB8]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CE2AD8]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [3CE15E0]
		object obj8 = 0;
		// not recovered: Method not found @207FFB0
		object obj9 = this + 160;
		object obj10 = default;
		obj9 = obj10;
		// not recovered: Method not found @1833880
		Lobby lobby = new Lobby();
		object obj11 = this + 16;
		obj11 = lobby;
		// not recovered: Method not found @1833880
		LobbyJoinRequest lobbyJoinRequest = new LobbyJoinRequest();
		object obj12 = this + 24;
		obj12 = lobbyJoinRequest;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj13 = this + 32;
		obj13 = dictionary;
		// not recovered: Method not found @1833880
		object obj14 = this + 40;
		obj14 = 0;
		// not recovered: Method not found @1833880
		LobbySearch lobbySearch = new LobbySearch();
		object obj15 = this + 48;
		obj15 = lobbySearch;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> dictionary2 = new Dictionary<System.__Canon, System.__Canon>();
		object obj16 = this + 56;
		obj16 = dictionary2;
		// not recovered: Method not found @1833880
		object obj17 = this + 128;
		obj17 = 0;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj18 = this + 136;
		obj18 = list;
		// not recovered: Method not found @1833880
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj19 = this + 152;
		obj19 = list2;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60000F8")]
	[Address(RVA = "0x1C0108C", Offset = "0x1BFD08C", Length = "0x8")]
	public Lobby GetCurrentLobby()
	{
		return CurrentLobby;
	}

	[Token(Token = "0x60000F9")]
	[Address(RVA = "0x1C01094", Offset = "0x1BFD094", Length = "0x8")]
	public Dictionary<ProductUserId, LobbyInvite> GetInvites()
	{
		return Invites;
	}

	[Token(Token = "0x60000FA")]
	[Address(RVA = "0x1C0109C", Offset = "0x1BFD09C", Length = "0x8")]
	public LobbyInvite GetCurrentInvite()
	{
		return CurrentInvite;
	}

	[Token(Token = "0x60000FB")]
	[Address(RVA = "0x1C010A4", Offset = "0x1BFD0A4", Length = "0x8")]
	public LobbySearch GetCurrentSearch()
	{
		return CurrentSearch;
	}

	[Token(Token = "0x60000FC")]
	[Address(RVA = "0x1C010AC", Offset = "0x1BFD0AC", Length = "0x8")]
	public Dictionary<Lobby, LobbyDetails> GetSearchResults()
	{
		return SearchResults;
	}

	[Token(Token = "0x60000FD")]
	[Address(RVA = "0x1C010B4", Offset = "0x1BFD0B4", Length = "0x20")]
	private bool IsLobbyNotificationValid(NotifyEventHandle handle)
	{
		if (handle != null)
		{
			nint num = (nint)handle;
			// not recovered: Unmanaged memory load: [v2 @ X9_v1 (Il2CppClass<PlayEveryWare.EpicOnlineServices.NotifyEventHandle>)+190]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v2 @ X9_v1 (Il2CppClass<PlayEveryWare.EpicOnlineServices.NotifyEventHandle>)+198]
			object obj2 = 0;
			// not recovered: Indirect jump: v4 @ X2_v1 (should have been resolved before IL gen)
		}
		return false;
	}

	[Token(Token = "0x60000FE")]
	[Address(RVA = "0x1C010D4", Offset = "0x1BFD0D4", Length = "0x30")]
	private ulong AddNotifyLobbyUpdateReceived(LobbyInterface lobbyInterface, OnLobbyUpdateReceivedCallback notificationFn)
	{
		AddNotifyLobbyUpdateReceivedOptions options = default;
		if ((object)lobbyInterface != null)
		{
			return lobbyInterface.AddNotifyLobbyUpdateReceived(ref options, null, notificationFn);
		}
		NullReferenceException ex = new NullReferenceException();
		return (ulong)(long)ex;
	}

	[Token(Token = "0x60000FF")]
	[Address(RVA = "0x1C01104", Offset = "0x1BFD104", Length = "0x30")]
	private ulong AddNotifyLobbyMemberUpdateReceived(LobbyInterface lobbyInterface, OnLobbyMemberUpdateReceivedCallback notificationFn)
	{
		AddNotifyLobbyMemberUpdateReceivedOptions options = default;
		if ((object)lobbyInterface != null)
		{
			return lobbyInterface.AddNotifyLobbyMemberUpdateReceived(ref options, null, notificationFn);
		}
		NullReferenceException ex = new NullReferenceException();
		return (ulong)(long)ex;
	}

	[Token(Token = "0x6000100")]
	[Address(RVA = "0x1C01134", Offset = "0x1BFD134", Length = "0x30")]
	private ulong AddNotifyLobbyMemberStatusReceived(LobbyInterface lobbyInterface, OnLobbyMemberStatusReceivedCallback notificationFn)
	{
		AddNotifyLobbyMemberStatusReceivedOptions options = default;
		if ((object)lobbyInterface != null)
		{
			return lobbyInterface.AddNotifyLobbyMemberStatusReceived(ref options, null, notificationFn);
		}
		NullReferenceException ex = new NullReferenceException();
		return (ulong)(long)ex;
	}

	[Token(Token = "0x6000101")]
	[Address(RVA = "0x1C01164", Offset = "0x1BFD164", Length = "0x30")]
	private ulong AddNotifyLeaveLobbyRequested(LobbyInterface lobbyInterface, OnLeaveLobbyRequestedCallback notificationFn)
	{
		AddNotifyLeaveLobbyRequestedOptions options = default;
		if ((object)lobbyInterface != null)
		{
			return lobbyInterface.AddNotifyLeaveLobbyRequested(ref options, null, notificationFn);
		}
		NullReferenceException ex = new NullReferenceException();
		return (ulong)(long)ex;
	}

	[Token(Token = "0x6000102")]
	[Address(RVA = "0x1C01194", Offset = "0x1BFD194", Length = "0x540")]
	private void SubscribeToLobbyUpdates()
	{
		object obj = this + 64;
		object obj2 = obj;
		if (obj != null)
		{
			object obj3 = obj2;
			// not recovered: Indirect call: [v60 @ X8_v64+190] (should have been resolved before IL gen)
			object obj5 = default;
			object obj4 = obj5 & 1;
			bool flag = obj4 == null;
			object obj6 = !flag;
			if (obj6 != null)
			{
				goto IL_01aa;
			}
		}
		object obj7 = this + 72;
		object obj8 = obj7;
		if (obj7 != null)
		{
			object obj9 = obj8;
			// not recovered: Indirect call: [v101 @ X8_v63+190] (should have been resolved before IL gen)
			object obj11 = default;
			object obj10 = obj11 & 1;
			bool flag2 = obj10 == null;
			object obj12 = !flag2;
			if (obj12 != null)
			{
				goto IL_01aa;
			}
		}
		object obj13 = this + 80;
		object obj14 = obj13;
		if (obj13 != null)
		{
			object obj15 = obj14;
			// not recovered: Indirect call: [v102 @ X8_v62+190] (should have been resolved before IL gen)
			object obj17 = default;
			object obj16 = obj17 & 1;
			bool flag3 = obj16 == null;
			object obj18 = !flag3;
			if (obj18 != null)
			{
				goto IL_01aa;
			}
		}
		object obj19 = this + 112;
		object obj20 = obj19;
		if (obj19 != null)
		{
			object obj21 = obj20;
			// not recovered: Indirect call: [v100 @ X8_v61+190] (should have been resolved before IL gen)
			object obj23 = default;
			object obj22 = obj23 & 1;
			if (obj22 != null)
			{
				goto IL_01aa;
			}
		}
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		LobbyInterface eOSLobbyInterface = instance.GetEOSLobbyInterface();
		// not recovered: Unmanaged memory load: [3CE2B28]
		object obj24 = 0;
		object obj25 = default;
		OnLobbyUpdateReceivedCallback onLobbyUpdateReceivedCallback = new OnLobbyUpdateReceivedCallback(this, (IntPtr)obj25);
		// not recovered: Unmanaged memory load: [3CE2AF8]
		obj25 = 0;
		ulong aLong = ((EOSLobbyManager)(object)onLobbyUpdateReceivedCallback).AddNotifyLobbyUpdateReceived(eOSLobbyInterface, onLobbyUpdateReceivedCallback);
		// not recovered: Unmanaged memory load: [3CE2B50]
		object obj26 = 0;
		object obj27 = obj26;
		// not recovered: Unmanaged memory load: [v262 @ X8_v20+98]
		object obj28 = 0;
		// not recovered: Unmanaged memory load: [v264 @ X8_v21+8]
		NotifyEventHandle.RemoveDelegate aRemoveDelegate = (NotifyEventHandle.RemoveDelegate)0;
		// not recovered: Unmanaged memory load: [v264 @ X8_v21+8]
		bool flag4 = (nint)0 == 0;
		object obj29 = !flag4;
		if (obj29 == null)
		{
			// not recovered: Unmanaged memory load: [3CE1828]
			object obj30 = 0;
			object obj31 = default;
			NotifyEventHandle.RemoveDelegate removeDelegate = new NotifyEventHandle.RemoveDelegate(obj28, (IntPtr)obj31);
			// not recovered: Unmanaged memory load: [3CE2B30]
			obj31 = 0;
			object obj32 = obj26;
			// not recovered: Unmanaged memory load: [v308 @ X8_v58+98]
			object obj33 = 0;
			// not recovered: Unmanaged memory load: [v308 @ X8_v58+98]
			object obj34 = (nint)0 + (nint)8;
			// not recovered: Method not found @1833880
			aRemoveDelegate = removeDelegate;
		}
		// not recovered: Unmanaged memory load: [3CE1818]
		object obj35 = 0;
		NotifyEventHandle lobbyUpdateNotification = new NotifyEventHandle(aLong, aRemoveDelegate);
		LobbyUpdateNotification = lobbyUpdateNotification;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE2B20]
		object obj36 = 0;
		object obj37 = default;
		OnLobbyMemberUpdateReceivedCallback onLobbyMemberUpdateReceivedCallback = new OnLobbyMemberUpdateReceivedCallback(this, (IntPtr)obj37);
		// not recovered: Unmanaged memory load: [3CE2B08]
		obj37 = 0;
		ulong aLong2 = ((EOSLobbyManager)(object)onLobbyMemberUpdateReceivedCallback).AddNotifyLobbyMemberUpdateReceived(eOSLobbyInterface, onLobbyMemberUpdateReceivedCallback);
		object obj38 = obj26;
		// not recovered: Unmanaged memory load: [v331 @ X8_v27+98]
		object obj39 = 0;
		// not recovered: Unmanaged memory load: [v333 @ X8_v28+10]
		NotifyEventHandle.RemoveDelegate aRemoveDelegate2 = (NotifyEventHandle.RemoveDelegate)0;
		// not recovered: Unmanaged memory load: [v333 @ X8_v28+10]
		bool flag5 = (nint)0 == 0;
		object obj40 = !flag5;
		if (obj40 == null)
		{
			// not recovered: Unmanaged memory load: [3CE1828]
			object obj41 = 0;
			object obj42 = default;
			NotifyEventHandle.RemoveDelegate removeDelegate2 = new NotifyEventHandle.RemoveDelegate(obj39, (IntPtr)obj42);
			// not recovered: Unmanaged memory load: [3CE2B38]
			obj42 = 0;
			object obj43 = obj26;
			// not recovered: Unmanaged memory load: [v366 @ X8_v54+98]
			object obj44 = 0;
			// not recovered: Unmanaged memory load: [v366 @ X8_v54+98]
			object obj45 = (nint)0 + (nint)16;
			// not recovered: Method not found @1833880
			aRemoveDelegate2 = removeDelegate2;
		}
		NotifyEventHandle lobbyMemberUpdateNotification = new NotifyEventHandle(aLong2, aRemoveDelegate2);
		LobbyMemberUpdateNotification = lobbyMemberUpdateNotification;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE2B18]
		object obj46 = 0;
		object obj47 = default;
		OnLobbyMemberStatusReceivedCallback onLobbyMemberStatusReceivedCallback = new OnLobbyMemberStatusReceivedCallback(this, (IntPtr)obj47);
		// not recovered: Unmanaged memory load: [3CE2B00]
		obj47 = 0;
		ulong aLong3 = ((EOSLobbyManager)(object)onLobbyMemberStatusReceivedCallback).AddNotifyLobbyMemberStatusReceived(eOSLobbyInterface, onLobbyMemberStatusReceivedCallback);
		object obj48 = obj26;
		// not recovered: Unmanaged memory load: [v384 @ X8_v34+98]
		object obj49 = 0;
		// not recovered: Unmanaged memory load: [v386 @ X8_v35+18]
		NotifyEventHandle.RemoveDelegate aRemoveDelegate3 = (NotifyEventHandle.RemoveDelegate)0;
		// not recovered: Unmanaged memory load: [v386 @ X8_v35+18]
		bool flag6 = (nint)0 == 0;
		object obj50 = !flag6;
		if (obj50 == null)
		{
			// not recovered: Unmanaged memory load: [3CE1828]
			object obj51 = 0;
			object obj52 = default;
			NotifyEventHandle.RemoveDelegate removeDelegate3 = new NotifyEventHandle.RemoveDelegate(obj49, (IntPtr)obj52);
			// not recovered: Unmanaged memory load: [3CE2B40]
			obj52 = 0;
			object obj53 = obj26;
			// not recovered: Unmanaged memory load: [v419 @ X8_v50+98]
			object obj54 = 0;
			// not recovered: Unmanaged memory load: [v419 @ X8_v50+98]
			object obj55 = (nint)0 + (nint)24;
			// not recovered: Method not found @1833880
			aRemoveDelegate3 = removeDelegate3;
		}
		NotifyEventHandle lobbyMemberStatusNotification = new NotifyEventHandle(aLong3, aRemoveDelegate3);
		LobbyMemberStatusNotification = lobbyMemberStatusNotification;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE2B10]
		object obj56 = 0;
		object obj57 = default;
		OnLeaveLobbyRequestedCallback onLeaveLobbyRequestedCallback = new OnLeaveLobbyRequestedCallback(this, (IntPtr)obj57);
		// not recovered: Unmanaged memory load: [3CE2AF0]
		obj57 = 0;
		ulong aLong4 = ((EOSLobbyManager)(object)onLeaveLobbyRequestedCallback).AddNotifyLeaveLobbyRequested(eOSLobbyInterface, onLeaveLobbyRequestedCallback);
		object obj58 = obj26;
		// not recovered: Unmanaged memory load: [v437 @ X8_v41+98]
		object obj59 = 0;
		// not recovered: Unmanaged memory load: [v439 @ X8_v42+20]
		NotifyEventHandle.RemoveDelegate aRemoveDelegate4 = (NotifyEventHandle.RemoveDelegate)0;
		// not recovered: Unmanaged memory load: [v439 @ X8_v42+20]
		bool flag7 = (nint)0 == 0;
		object obj60 = !flag7;
		if (obj60 == null)
		{
			// not recovered: Unmanaged memory load: [3CE1828]
			object obj61 = 0;
			object obj62 = default;
			NotifyEventHandle.RemoveDelegate removeDelegate4 = new NotifyEventHandle.RemoveDelegate(obj59, (IntPtr)obj62);
			// not recovered: Unmanaged memory load: [3CE2B48]
			obj62 = 0;
			object obj63 = obj26;
			// not recovered: Unmanaged memory load: [v467 @ X8_v46+98]
			object obj64 = 0;
			// not recovered: Unmanaged memory load: [v467 @ X8_v46+98]
			object obj65 = (nint)0 + (nint)32;
			// not recovered: Method not found @1833880
			aRemoveDelegate4 = removeDelegate4;
		}
		NotifyEventHandle notifyEventHandle = new NotifyEventHandle(aLong4, aRemoveDelegate4);
		obj19 = notifyEventHandle;
		// not recovered: Method not found @1833880
		return;
		IL_01aa:
		// not recovered: Unmanaged memory load: [3CE2B58]
		object message = 0;
		Debug.LogError(message);
	}

	[Token(Token = "0x6000103")]
	[Address(RVA = "0x1C016D4", Offset = "0x1BFD6D4", Length = "0x50")]
	private void UnsubscribeFromLobbyUpdates()
	{
		// not recovered: Method not found @28D9B9C
		// not recovered: Method not found @28D9B9C
		// not recovered: Method not found @28D9B9C
		// not recovered: Method not found @28D9B9C
	}

	[Token(Token = "0x6000104")]
	[Address(RVA = "0x1C01724", Offset = "0x1BFD724", Length = "0x484")]
	private void SubscribeToLobbyInvites()
	{
		object obj = this + 88;
		object obj2 = obj;
		if (obj != null)
		{
			object obj3 = obj2;
			// not recovered: Indirect call: [v60 @ X8_v51+190] (should have been resolved before IL gen)
			object obj5 = default;
			object obj4 = obj5 & 1;
			bool flag = obj4 == null;
			object obj6 = !flag;
			if (obj6 != null)
			{
				goto IL_0132;
			}
		}
		object obj7 = this + 96;
		object obj8 = obj7;
		if (obj7 != null)
		{
			object obj9 = obj8;
			// not recovered: Indirect call: [v95 @ X8_v50+190] (should have been resolved before IL gen)
			object obj11 = default;
			object obj10 = obj11 & 1;
			bool flag2 = obj10 == null;
			object obj12 = !flag2;
			if (obj12 != null)
			{
				goto IL_0132;
			}
		}
		object obj13 = this + 104;
		object obj14 = obj13;
		if (obj13 != null)
		{
			object obj15 = obj14;
			// not recovered: Indirect call: [v94 @ X8_v49+190] (should have been resolved before IL gen)
			object obj17 = default;
			object obj16 = obj17 & 1;
			if (obj16 != null)
			{
				goto IL_0132;
			}
		}
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		LobbyInterface eOSLobbyInterface = instance.GetEOSLobbyInterface();
		// not recovered: Unmanaged memory load: [3CE2B88]
		object obj18 = 0;
		object obj19 = default;
		OnLobbyInviteReceivedCallback notificationFn = new OnLobbyInviteReceivedCallback(this, (IntPtr)obj19);
		// not recovered: Unmanaged memory load: [3CE2B70]
		obj19 = 0;
		AddNotifyLobbyInviteReceivedOptions options = default;
		ulong aLong = eOSLobbyInterface.AddNotifyLobbyInviteReceived(ref options, null, notificationFn);
		// not recovered: Unmanaged memory load: [3CE2B50]
		object obj20 = 0;
		object obj21 = obj20;
		// not recovered: Unmanaged memory load: [v263 @ X8_v19+98]
		object obj22 = 0;
		// not recovered: Unmanaged memory load: [v265 @ X8_v20+28]
		NotifyEventHandle.RemoveDelegate aRemoveDelegate = (NotifyEventHandle.RemoveDelegate)0;
		// not recovered: Unmanaged memory load: [v265 @ X8_v20+28]
		bool flag3 = (nint)0 == 0;
		object obj23 = !flag3;
		if (obj23 == null)
		{
			// not recovered: Unmanaged memory load: [3CE1828]
			object obj24 = 0;
			object obj25 = default;
			NotifyEventHandle.RemoveDelegate removeDelegate = new NotifyEventHandle.RemoveDelegate(obj22, (IntPtr)obj25);
			// not recovered: Unmanaged memory load: [3CE2B90]
			obj25 = 0;
			object obj26 = obj20;
			// not recovered: Unmanaged memory load: [v305 @ X8_v46+98]
			object obj27 = 0;
			// not recovered: Unmanaged memory load: [v305 @ X8_v46+98]
			object obj28 = (nint)0 + (nint)40;
			// not recovered: Method not found @1833880
			aRemoveDelegate = removeDelegate;
		}
		// not recovered: Unmanaged memory load: [3CE1818]
		object obj29 = 0;
		NotifyEventHandle lobbyInviteNotification = new NotifyEventHandle(aLong, aRemoveDelegate);
		LobbyInviteNotification = lobbyInviteNotification;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE2B80]
		object obj30 = 0;
		object obj31 = default;
		OnLobbyInviteAcceptedCallback notificationFn2 = new OnLobbyInviteAcceptedCallback(this, (IntPtr)obj31);
		// not recovered: Unmanaged memory load: [3CE2B68]
		obj31 = 0;
		AddNotifyLobbyInviteAcceptedOptions options2 = default;
		ulong aLong2 = eOSLobbyInterface.AddNotifyLobbyInviteAccepted(ref options2, null, notificationFn2);
		object obj32 = obj20;
		// not recovered: Unmanaged memory load: [v326 @ X8_v26+98]
		object obj33 = 0;
		// not recovered: Unmanaged memory load: [v328 @ X8_v27+30]
		NotifyEventHandle.RemoveDelegate aRemoveDelegate2 = (NotifyEventHandle.RemoveDelegate)0;
		// not recovered: Unmanaged memory load: [v328 @ X8_v27+30]
		bool flag4 = (nint)0 == 0;
		object obj34 = !flag4;
		if (obj34 == null)
		{
			// not recovered: Unmanaged memory load: [3CE1828]
			object obj35 = 0;
			object obj36 = default;
			NotifyEventHandle.RemoveDelegate removeDelegate2 = new NotifyEventHandle.RemoveDelegate(obj33, (IntPtr)obj36);
			// not recovered: Unmanaged memory load: [3CE2B98]
			obj36 = 0;
			object obj37 = obj20;
			// not recovered: Unmanaged memory load: [v361 @ X8_v42+98]
			object obj38 = 0;
			// not recovered: Unmanaged memory load: [v361 @ X8_v42+98]
			object obj39 = (nint)0 + (nint)48;
			// not recovered: Method not found @1833880
			aRemoveDelegate2 = removeDelegate2;
		}
		NotifyEventHandle lobbyInviteAcceptedNotification = new NotifyEventHandle(aLong2, aRemoveDelegate2);
		LobbyInviteAcceptedNotification = lobbyInviteAcceptedNotification;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE2B78]
		object obj40 = 0;
		object obj41 = default;
		OnJoinLobbyAcceptedCallback notificationFn3 = new OnJoinLobbyAcceptedCallback(this, (IntPtr)obj41);
		// not recovered: Unmanaged memory load: [3CE2B60]
		obj41 = 0;
		AddNotifyJoinLobbyAcceptedOptions options3 = default;
		ulong aLong3 = eOSLobbyInterface.AddNotifyJoinLobbyAccepted(ref options3, null, notificationFn3);
		object obj42 = obj20;
		// not recovered: Unmanaged memory load: [v381 @ X8_v33+98]
		object obj43 = 0;
		// not recovered: Unmanaged memory load: [v383 @ X8_v34+38]
		NotifyEventHandle.RemoveDelegate aRemoveDelegate3 = (NotifyEventHandle.RemoveDelegate)0;
		// not recovered: Unmanaged memory load: [v383 @ X8_v34+38]
		bool flag5 = (nint)0 == 0;
		object obj44 = !flag5;
		if (obj44 == null)
		{
			// not recovered: Unmanaged memory load: [3CE1828]
			object obj45 = 0;
			object obj46 = default;
			NotifyEventHandle.RemoveDelegate removeDelegate3 = new NotifyEventHandle.RemoveDelegate(obj43, (IntPtr)obj46);
			// not recovered: Unmanaged memory load: [3CE2BA0]
			obj46 = 0;
			object obj47 = obj20;
			// not recovered: Unmanaged memory load: [v411 @ X8_v38+98]
			object obj48 = 0;
			// not recovered: Unmanaged memory load: [v411 @ X8_v38+98]
			object obj49 = (nint)0 + (nint)56;
			// not recovered: Method not found @1833880
			aRemoveDelegate3 = removeDelegate3;
		}
		NotifyEventHandle notifyEventHandle = new NotifyEventHandle(aLong3, aRemoveDelegate3);
		obj13 = notifyEventHandle;
		// not recovered: Method not found @1833880
		return;
		IL_0132:
		// not recovered: Unmanaged memory load: [3CE2BA8]
		object message = 0;
		Debug.LogError(message);
	}

	[Token(Token = "0x6000105")]
	[Address(RVA = "0x1C01BA8", Offset = "0x1BFDBA8", Length = "0x40")]
	private void UnsubscribeFromLobbyInvites()
	{
		// not recovered: Method not found @28D9B9C
		// not recovered: Method not found @28D9B9C
		// not recovered: Method not found @28D9B9C
	}

	[Token(Token = "0x6000106")]
	[Address(RVA = "0x1C01BE8", Offset = "0x1BFDBE8", Length = "0x2C0")]
	private unsafe string GetRTCRoomName()
	{
		Lobby currentLobby = CurrentLobby;
		IndexOutOfRangeException ex = default;
		if (CurrentLobby != null)
		{
			Utf8String utf8String = currentLobby.Id;
			// not recovered: Method not found @1833880
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			bool flag = instance == null;
			nint num = (nint)utf8String;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v236 @ X0_v21+98]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v238 @ X8_v11+10]
				num = 0;
				GetRTCRoomNameOptions getRTCRoomNameOptions = default;
				object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref getRTCRoomNameOptions, 8));
				// not recovered: Method not found @1833880
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				bool flag2 = instance2 == null;
				GetRTCRoomNameOptions getRTCRoomNameOptions2 = getRTCRoomNameOptions;
				if (!flag2)
				{
					LobbyInterface eOSLobbyInterface = instance2.GetEOSLobbyInterface();
					bool flag3 = (object)eOSLobbyInterface == null;
					getRTCRoomNameOptions2 = getRTCRoomNameOptions;
					num = unchecked((nint)null);
					if (!flag3)
					{
						// not recovered: Unmanaged memory load: [3CD4F58]
						object obj5 = 0;
						GetRTCRoomNameOptions options = default;
						Result rTCRoomName = eOSLobbyInterface.GetRTCRoomName(ref options, out var outBuffer);
						// not recovered: Unknown call target operand: "SzArrayNew"
						object[] array = default;
						if (rTCRoomName != Result.Success)
						{
							// not recovered: Unmanaged memory load: [3CD87B0]
							object obj6 = 0;
							// not recovered: Method not found @1833988
							bool flag4 = array == null;
							object obj7 = 0;
							object obj8 = (object)(&outBuffer);
							getRTCRoomNameOptions2 = getRTCRoomNameOptions;
							object obj9 = default;
							num = (nint)(&obj9);
							if (flag4)
							{
								goto IL_03ed;
							}
							object obj10 = default;
							bool flag5 = obj10 == null;
							nint num2 = (nint)(&obj9);
							if (!flag5)
							{
								nint num3 = (nint)array;
								// not recovered: Unmanaged memory load: [v170 @ X8_v30 (Il2CppClass<System.Object[]>)+40]
								num2 = 0;
								// not recovered: Method not found @1833984
								bool flag6 = ex == null;
								obj7 = 0;
								obj8 = (object)(&outBuffer);
								getRTCRoomNameOptions2 = getRTCRoomNameOptions;
								// not recovered: Unmanaged memory load: [v170 @ X8_v30 (Il2CppClass<System.Object[]>)+40]
								num = 0;
								if (flag6)
								{
									goto IL_0409;
								}
							}
							bool flag7 = array.Length == 0;
							obj7 = 0;
							obj8 = (object)(&outBuffer);
							getRTCRoomNameOptions2 = getRTCRoomNameOptions;
							num = num2;
							if (!flag7)
							{
								// not recovered: Unmanaged memory load: [3CE2BB0]
								object format = 0;
								object obj11 = array + 32;
								obj11 = obj10;
								// not recovered: Method not found @1833880
								Debug.LogFormat((string)format, array);
								// not recovered: Unmanaged memory load: [3CE0FF0]
								object obj12 = 0;
								object obj13 = obj12;
								// not recovered: Unmanaged memory load: [v294 @ X8_v28+98]
								return (string)0;
							}
						}
						else
						{
							bool flag8 = array == null;
							object obj7 = 0;
							object obj8 = (object)(&outBuffer);
							getRTCRoomNameOptions2 = getRTCRoomNameOptions;
							num = 1;
							if (flag8)
							{
								goto IL_03ed;
							}
							bool flag9 = (object)outBuffer == null;
							nint num4 = 1;
							if (!flag9)
							{
								nint num5 = (nint)array;
								// not recovered: Unmanaged memory load: [v171 @ X8_v20 (Il2CppClass<System.Object[]>)+40]
								num4 = 0;
								// not recovered: Method not found @1833984
								bool flag10 = ex == null;
								obj7 = 0;
								obj8 = (object)(&outBuffer);
								getRTCRoomNameOptions2 = getRTCRoomNameOptions;
								// not recovered: Unmanaged memory load: [v171 @ X8_v20 (Il2CppClass<System.Object[]>)+40]
								num = 0;
								if (flag10)
								{
									goto IL_0409;
								}
							}
							bool flag11 = array.Length == 0;
							obj7 = 0;
							obj8 = (object)(&outBuffer);
							getRTCRoomNameOptions2 = getRTCRoomNameOptions;
							num = num4;
							if (!flag11)
							{
								object obj14 = array + 32;
								obj14 = outBuffer;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CE2BB8]
								object format2 = 0;
								Debug.LogFormat((string)format2, array);
								return outBuffer;
							}
						}
						goto IL_03fb;
					}
				}
			}
		}
		goto IL_03ed;
		IL_0409:
		// not recovered: Method not found @1833D8C
		return (string)(object)new ArgumentNullException();
		IL_03fb:
		ex = new IndexOutOfRangeException();
		goto IL_0409;
		IL_03ed:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_03fb;
	}

	[Token(Token = "0x6000107")]
	[Address(RVA = "0x1C01EA8", Offset = "0x1BFDEA8", Length = "0x8C")]
	private void UnsubscribeFromRTCEvents()
	{
		Lobby currentLobby = CurrentLobby;
		if (~(currentLobby.RTCRoomEnabled ? 1u : 0u) == 0)
		{
			// not recovered: Method not found @28D9B9C
			Lobby currentLobby2 = CurrentLobby;
			// not recovered: Method not found @28D9B9C
			Lobby currentLobby3 = CurrentLobby;
			// not recovered: Method not found @28D9B9C
			// not recovered: Unmanaged memory load: [3CE0FF0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v64 @ X8_v7+98]
			object obj3 = 0;
			object obj4 = CurrentLobby + 72;
			obj4 = obj3;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000108")]
	[Address(RVA = "0x1C01F34", Offset = "0x1BFDF34", Length = "0x900")]
	private unsafe void SubscribeToRTCEvents()
	{
		Lobby currentLobby = CurrentLobby;
		bool flag = CurrentLobby == null;
		IntPtr intPtr = default;
		object obj = (nint)intPtr;
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			if (~(currentLobby.RTCRoomEnabled ? 1u : 0u) != 0)
			{
				// not recovered: Unmanaged memory load: [3CE2C10]
				object message = 0;
				Debug.LogWarning(message);
				return;
			}
			string rTCRoomName = GetRTCRoomName();
			object obj2 = CurrentLobby + 72;
			obj2 = rTCRoomName;
			// not recovered: Method not found @1833880
			Lobby currentLobby2 = CurrentLobby;
			bool flag2 = CurrentLobby == null;
			obj = rTCRoomName;
			if (!flag2)
			{
				if (string.IsNullOrEmpty(currentLobby2.RTCRoomName))
				{
					// not recovered: Unmanaged memory load: [3CE2C08]
					object message2 = 0;
					Debug.LogError(message2);
					return;
				}
				EOSManager.EOSSingleton instance = EOSManager.Instance;
				bool flag3 = instance == null;
				obj = null;
				if (!flag3)
				{
					LobbyInterface eOSLobbyInterface = instance.GetEOSLobbyInterface();
					// not recovered: Unmanaged memory load: [3CE2BE8]
					object obj3 = 0;
					object obj4 = default;
					OnRTCRoomConnectionChangedCallback notificationFn = new OnRTCRoomConnectionChangedCallback(this, (IntPtr)obj4);
					// not recovered: Unmanaged memory load: [3CE2BC0]
					obj4 = 0;
					nint num = (nint)obj4;
					bool flag4 = (object)eOSLobbyInterface == null;
					object obj5 = 0;
					obj = this;
					if (!flag4)
					{
						AddNotifyRTCRoomConnectionChangedOptions options = default;
						ulong num2 = eOSLobbyInterface.AddNotifyRTCRoomConnectionChanged(ref options, null, notificationFn);
						// not recovered: Unmanaged memory load: [3CE2B50]
						object obj6 = 0;
						object obj7 = obj6;
						// not recovered: Unmanaged memory load: [v530 @ X8_v21+98]
						object obj8 = 0;
						// not recovered: Unmanaged memory load: [v532 @ X8_v22+40]
						NotifyEventHandle.RemoveDelegate removeDelegate = (NotifyEventHandle.RemoveDelegate)0;
						// not recovered: Unmanaged memory load: [v532 @ X8_v22+40]
						bool flag5 = (nint)0 == 0;
						object obj9 = !flag5;
						if (obj9 == null)
						{
							// not recovered: Unmanaged memory load: [3CE1828]
							object obj10 = 0;
							object obj11 = default;
							NotifyEventHandle.RemoveDelegate removeDelegate2 = new NotifyEventHandle.RemoveDelegate(obj8, (IntPtr)obj11);
							// not recovered: Unmanaged memory load: [3CE2BF0]
							obj11 = 0;
							object obj12 = obj6;
							// not recovered: Unmanaged memory load: [v567 @ X8_v100+98]
							object obj13 = 0;
							// not recovered: Unmanaged memory load: [v567 @ X8_v100+98]
							object obj14 = (nint)0 + (nint)64;
							// not recovered: Method not found @1833880
							removeDelegate = removeDelegate2;
						}
						// not recovered: Unmanaged memory load: [3CE1818]
						object obj15 = 0;
						NotifyEventHandle notifyEventHandle = new NotifyEventHandle(num2, removeDelegate);
						bool flag6 = CurrentLobby == null;
						object obj16 = 0;
						num = (nint)removeDelegate;
						obj5 = 0;
						obj = num2;
						if (!flag6)
						{
							object obj17 = CurrentLobby + 88;
							obj17 = notifyEventHandle;
							// not recovered: Method not found @1833880
							Lobby currentLobby3 = CurrentLobby;
							bool flag7 = CurrentLobby == null;
							obj16 = 0;
							num = (nint)removeDelegate;
							obj5 = 0;
							obj = notifyEventHandle;
							if (!flag7)
							{
								NotifyEventHandle rTCRoomConnectionChanged = currentLobby3.RTCRoomConnectionChanged;
								bool flag8 = currentLobby3.RTCRoomConnectionChanged == null;
								obj16 = 0;
								num = (nint)removeDelegate;
								obj5 = 0;
								obj = notifyEventHandle;
								if (!flag8)
								{
									nint num3 = (nint)rTCRoomConnectionChanged;
									// not recovered: Unmanaged memory load: [v581 @ X8_v25 (Il2CppClass<PlayEveryWare.EpicOnlineServices.NotifyEventHandle>)+198]
									obj = 0;
									// not recovered: Indirect call: [v581 @ X8_v25 (Il2CppClass<PlayEveryWare.EpicOnlineServices.NotifyEventHandle>)+190] (should have been resolved before IL gen)
									object obj19 = default;
									object obj18 = obj19 & 1;
									if (obj18 == null)
									{
										// not recovered: Unmanaged memory load: [3CE2C28]
										object message3 = 0;
										Debug.LogError(message3);
										return;
									}
									Lobby currentLobby4 = CurrentLobby;
									bool flag9 = CurrentLobby == null;
									obj16 = 0;
									num = (nint)removeDelegate;
									obj5 = 0;
									if (!flag9)
									{
										Utf8String utf8String = currentLobby4.Id;
										// not recovered: Method not found @1833880
										EOSManager.EOSSingleton instance2 = EOSManager.Instance;
										bool flag10 = instance2 == null;
										obj16 = 0;
										num = (nint)removeDelegate;
										obj5 = 0;
										obj = utf8String;
										if (!flag10)
										{
											// not recovered: Unmanaged memory load: [3CD8890]
											object obj20 = 0;
											object obj21 = obj20;
											// not recovered: Unmanaged memory load: [v647 @ X0_v51+98]
											object obj22 = 0;
											object obj24 = default;
											object obj23 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj24, 8));
											// not recovered: Method not found @1833880
											IsRTCRoomConnectedOptions options2 = default;
											object obj28 = default;
											if (eOSLobbyInterface.IsRTCRoomConnected(ref options2, out var outIsConnected) != Result.Success)
											{
												// not recovered: Unmanaged memory load: [3CD4F58]
												object obj25 = 0;
												// not recovered: Unknown call target operand: "SzArrayNew"
												// not recovered: Unmanaged memory load: [3CD87B0]
												object obj26 = 0;
												// not recovered: Method not found @1833988
												object[] array = default;
												bool flag11 = array == null;
												object obj27 = obj24;
												obj16 = 0;
												num = (nint)(&outIsConnected);
												obj5 = 0;
												obj = (object)(&obj28);
												if (!flag11)
												{
													object obj29 = default;
													bool flag12 = obj29 == null;
													object obj30 = (object)(&obj28);
													if (!flag12)
													{
														nint num4 = (nint)array;
														// not recovered: Unmanaged memory load: [v362 @ X8_v96 (Il2CppClass<System.Object[]>)+40]
														obj30 = 0;
														// not recovered: Method not found @1833984
														bool flag13 = ex == null;
														obj27 = obj24;
														obj16 = 0;
														num = (nint)(&outIsConnected);
														obj5 = 0;
														// not recovered: Unmanaged memory load: [v362 @ X8_v96 (Il2CppClass<System.Object[]>)+40]
														obj = 0;
														if (flag13)
														{
															goto IL_0dcd;
														}
													}
													bool flag14 = array.Length == 0;
													obj27 = obj24;
													obj16 = 0;
													num = (nint)(&outIsConnected);
													obj5 = 0;
													obj = obj30;
													if (!flag14)
													{
														object obj31 = array + 32;
														obj31 = obj29;
														// not recovered: Method not found @1833880
														// not recovered: Unmanaged memory load: [3CE2C30]
														object format = 0;
														Debug.LogFormat((string)format, array);
														return;
													}
													goto IL_0dbf;
												}
											}
											else
											{
												Lobby currentLobby5 = CurrentLobby;
												bool flag15 = CurrentLobby == null;
												object obj27 = obj24;
												obj16 = 0;
												num = (nint)(&outIsConnected);
												obj5 = 0;
												obj = (object)(&options2);
												if (!flag15)
												{
													currentLobby5.RTCRoomConnected = outIsConnected;
													EOSManager.EOSSingleton instance3 = EOSManager.Instance;
													bool flag16 = instance3 == null;
													obj27 = obj24;
													obj16 = 0;
													num = (nint)(&outIsConnected);
													obj5 = 0;
													obj = (object)(&options2);
													if (!flag16)
													{
														RTCInterface eOSRTCInterface = instance3.GetEOSRTCInterface();
														bool flag17 = (object)eOSRTCInterface == null;
														obj27 = obj24;
														obj16 = 0;
														num = (nint)(&outIsConnected);
														obj5 = 0;
														obj = null;
														if (!flag17)
														{
															RTCAudioInterface audioInterface = eOSRTCInterface.GetAudioInterface();
															EOSManager.EOSSingleton instance4 = EOSManager.Instance;
															bool flag18 = instance4 == null;
															obj27 = obj24;
															obj16 = 0;
															num = (nint)(&outIsConnected);
															obj5 = 0;
															obj = null;
															if (!flag18)
															{
																object obj32 = obj20;
																// not recovered: Unmanaged memory load: [v696 @ X0_v64+98]
																object obj33 = 0;
																// not recovered: Method not found @1833880
																Lobby currentLobby6 = CurrentLobby;
																bool flag19 = CurrentLobby == null;
																obj27 = obj24;
																obj16 = 0;
																num = (nint)(&outIsConnected);
																obj5 = 0;
																// not recovered: Unmanaged memory load: [v698 @ X8_v42+10]
																obj = 0;
																if (!flag19)
																{
																	Utf8String utf8String2 = currentLobby6.RTCRoomName;
																	object obj34 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj28, 8));
																	// not recovered: Method not found @1833880
																	// not recovered: Unmanaged memory load: [3CE2BD8]
																	object obj35 = 0;
																	object obj36 = default;
																	OnParticipantStatusChangedCallback completionDelegate = new OnParticipantStatusChangedCallback(this, (IntPtr)obj36);
																	// not recovered: Unmanaged memory load: [3CE2BD0]
																	obj36 = 0;
																	AddNotifyParticipantStatusChangedOptions options3 = default;
																	ulong num5 = eOSRTCInterface.AddNotifyParticipantStatusChanged(ref options3, null, completionDelegate);
																	object obj37 = obj6;
																	// not recovered: Unmanaged memory load: [v721 @ X8_v48+98]
																	object obj38 = 0;
																	// not recovered: Unmanaged memory load: [v722 @ X8_v49+48]
																	NotifyEventHandle.RemoveDelegate removeDelegate3 = (NotifyEventHandle.RemoveDelegate)0;
																	// not recovered: Unmanaged memory load: [v722 @ X8_v49+48]
																	bool flag20 = (nint)0 == 0;
																	object obj39 = !flag20;
																	if (obj39 == null)
																	{
																		// not recovered: Unmanaged memory load: [3CE1828]
																		object obj40 = 0;
																		object obj41 = default;
																		NotifyEventHandle.RemoveDelegate removeDelegate4 = new NotifyEventHandle.RemoveDelegate(obj38, (IntPtr)obj41);
																		// not recovered: Unmanaged memory load: [3CE2BF8]
																		obj41 = 0;
																		object obj42 = obj6;
																		// not recovered: Unmanaged memory load: [v747 @ X8_v82+98]
																		object obj43 = 0;
																		// not recovered: Unmanaged memory load: [v747 @ X8_v82+98]
																		object obj44 = (nint)0 + (nint)72;
																		// not recovered: Method not found @1833880
																		removeDelegate3 = removeDelegate4;
																	}
																	NotifyEventHandle notifyEventHandle2 = new NotifyEventHandle(num5, removeDelegate3);
																	bool flag21 = CurrentLobby == null;
																	// not recovered: Unmanaged memory load: [v698 @ X8_v42+10]
																	obj27 = 0;
																	obj16 = 0;
																	num = (nint)removeDelegate3;
																	obj5 = 0;
																	obj = num5;
																	if (!flag21)
																	{
																		object obj45 = CurrentLobby + 96;
																		obj45 = notifyEventHandle2;
																		// not recovered: Method not found @1833880
																		Lobby currentLobby7 = CurrentLobby;
																		bool flag22 = CurrentLobby == null;
																		// not recovered: Unmanaged memory load: [v698 @ X8_v42+10]
																		obj27 = 0;
																		obj16 = 0;
																		num = (nint)removeDelegate3;
																		obj5 = 0;
																		obj = notifyEventHandle2;
																		if (!flag22)
																		{
																			NotifyEventHandle rTCRoomParticipantUpdate = currentLobby7.RTCRoomParticipantUpdate;
																			bool flag23 = currentLobby7.RTCRoomParticipantUpdate == null;
																			// not recovered: Unmanaged memory load: [v698 @ X8_v42+10]
																			obj27 = 0;
																			obj16 = 0;
																			num = (nint)removeDelegate3;
																			obj5 = 0;
																			obj = notifyEventHandle2;
																			if (!flag23)
																			{
																				nint num6 = (nint)rTCRoomParticipantUpdate;
																				// not recovered: Unmanaged memory load: [v750 @ X8_v52 (Il2CppClass<PlayEveryWare.EpicOnlineServices.NotifyEventHandle>)+198]
																				obj = 0;
																				// not recovered: Indirect call: [v750 @ X8_v52 (Il2CppClass<PlayEveryWare.EpicOnlineServices.NotifyEventHandle>)+190] (should have been resolved before IL gen)
																				object obj47 = default;
																				object obj46 = obj47 & 1;
																				bool flag24 = obj46 == null;
																				object obj48 = !flag24;
																				if (obj48 == null)
																				{
																					// not recovered: Unmanaged memory load: [3CE2C18]
																					object message4 = 0;
																					Debug.LogError(message4);
																					obj = null;
																				}
																				EOSManager.EOSSingleton instance5 = EOSManager.Instance;
																				bool flag25 = instance5 == null;
																				// not recovered: Unmanaged memory load: [v698 @ X8_v42+10]
																				obj27 = 0;
																				obj16 = 0;
																				num = (nint)removeDelegate3;
																				obj5 = 0;
																				if (!flag25)
																				{
																					object obj49 = obj20;
																					// not recovered: Unmanaged memory load: [v785 @ X0_v87+98]
																					object obj50 = 0;
																					// not recovered: Method not found @1833880
																					Lobby currentLobby8 = CurrentLobby;
																					bool flag26 = CurrentLobby == null;
																					// not recovered: Unmanaged memory load: [v698 @ X8_v42+10]
																					obj27 = 0;
																					obj16 = 0;
																					num = (nint)removeDelegate3;
																					obj5 = 0;
																					// not recovered: Unmanaged memory load: [v787 @ X8_v57+10]
																					obj = 0;
																					if (!flag26)
																					{
																						Utf8String utf8String3 = currentLobby8.RTCRoomName;
																						object obj52 = default;
																						object obj51 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj52, 8));
																						// not recovered: Method not found @1833880
																						// not recovered: Unmanaged memory load: [3CE2BE0]
																						object obj53 = 0;
																						object obj54 = default;
																						OnParticipantUpdatedCallback completionDelegate2 = new OnParticipantUpdatedCallback(this, (IntPtr)obj54);
																						// not recovered: Unmanaged memory load: [3CE2BC8]
																						obj54 = 0;
																						num = (nint)obj54;
																						bool flag27 = (object)audioInterface == null;
																						// not recovered: Unmanaged memory load: [v787 @ X8_v57+10]
																						obj27 = 0;
																						obj16 = 0;
																						obj5 = 0;
																						obj = this;
																						if (!flag27)
																						{
																							AddNotifyParticipantUpdatedOptions options4 = default;
																							ulong num7 = audioInterface.AddNotifyParticipantUpdated(ref options4, null, completionDelegate2);
																							object obj55 = obj6;
																							// not recovered: Unmanaged memory load: [v804 @ X8_v63+98]
																							object obj56 = 0;
																							// not recovered: Unmanaged memory load: [v805 @ X8_v64+50]
																							NotifyEventHandle.RemoveDelegate removeDelegate5 = (NotifyEventHandle.RemoveDelegate)0;
																							// not recovered: Unmanaged memory load: [v805 @ X8_v64+50]
																							bool flag28 = (nint)0 == 0;
																							object obj57 = !flag28;
																							if (obj57 == null)
																							{
																								// not recovered: Unmanaged memory load: [3CE1828]
																								object obj58 = 0;
																								object obj59 = default;
																								NotifyEventHandle.RemoveDelegate removeDelegate6 = new NotifyEventHandle.RemoveDelegate(obj56, (IntPtr)obj59);
																								// not recovered: Unmanaged memory load: [3CE2C00]
																								obj59 = 0;
																								object obj60 = obj6;
																								// not recovered: Unmanaged memory load: [v830 @ X8_v72+98]
																								object obj61 = 0;
																								// not recovered: Unmanaged memory load: [v830 @ X8_v72+98]
																								object obj62 = (nint)0 + (nint)80;
																								// not recovered: Method not found @1833880
																								removeDelegate5 = removeDelegate6;
																							}
																							NotifyEventHandle notifyEventHandle3 = new NotifyEventHandle(num7, removeDelegate5);
																							bool flag29 = CurrentLobby == null;
																							// not recovered: Unmanaged memory load: [v787 @ X8_v57+10]
																							obj27 = 0;
																							obj16 = 0;
																							num = (nint)removeDelegate5;
																							obj5 = 0;
																							obj = num7;
																							if (!flag29)
																							{
																								object obj63 = CurrentLobby + 104;
																								obj63 = notifyEventHandle3;
																								// not recovered: Method not found @1833880
																								// not recovered: Unmanaged memory load: [3CE2C20]
																								object obj64 = 0;
																								Utf8String utf8String4 = (string)obj64;
																								// not recovered: Method not found @1833880
																								// not recovered: Unmanaged memory load: [3CE2C38]
																								object obj65 = 0;
																								Utf8String utf8String5 = (string)obj65;
																								SetSettingOptions options5 = default;
																								object obj66 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options5, 8));
																								// not recovered: Method not found @1833880
																								Result result = eOSRTCInterface.SetSetting(ref options5);
																								return;
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0dbf;
		IL_0dcd:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_0dbf:
		ex = new IndexOutOfRangeException();
		goto IL_0dcd;
	}

	[Token(Token = "0x6000109")]
	[Address(RVA = "0x1C02834", Offset = "0x1BFE834", Length = "0x43C")]
	private unsafe void OnRTCRoomConnectionChangedReceived(ref RTCRoomConnectionChangedCallbackInfo data)
	{
		// not recovered: Unmanaged memory load: [3CD4F58]
		object[] array = (object[])0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object[] array2 = default;
		bool flag = array2 == null;
		object[] array3 = (object[])3;
		Utf8String utf8String = (Utf8String)66658304;
		if (flag)
		{
			goto IL_0847;
		}
		utf8String = data.LobbyId__BackingField;
		bool flag2 = (object)data.LobbyId__BackingField == null;
		array3 = (object[])3;
		List<System.__Canon>.Enumerator enumerator = default;
		ArgumentNullException ex2;
		Result result = default;
		NullReferenceException ex = default;
		object[] array4;
		if (!flag2)
		{
			nint num = (nint)array2;
			// not recovered: Unmanaged memory load: [v144 @ X8_v51 (Il2CppClass<System.Object[]>)+40]
			array3 = (object[])0;
			// not recovered: Method not found @1833984
			bool flag3 = ex == null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			ex2 = (ArgumentNullException)result;
			// not recovered: Unmanaged memory load: [v144 @ X8_v51 (Il2CppClass<System.Object[]>)+40]
			array4 = (object[])0;
			array = array2;
			if (flag3)
			{
				goto IL_08a9;
			}
		}
		bool flag4 = array2.Length == 0;
		ex2 = (ArgumentNullException)result;
		array = array2;
		object obj15 = default;
		object obj16;
		List<System.__Canon>.Enumerator enumerator3 = default;
		object obj17 = default;
		Handle handle;
		List<System.__Canon>.Enumerator enumerator4;
		object obj4;
		nint num4;
		if (!flag4)
		{
			object obj = array2 + 32;
			obj = utf8String;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CDA688]
			object obj2 = 0;
			// not recovered: Method not found @1833988
			Utf8String utf8String2 = default;
			bool flag5 = (object)utf8String2 == null;
			bool flag6 = default;
			array3 = (object[])(&flag6);
			if (!flag5)
			{
				nint num2 = (nint)array2;
				// not recovered: Unmanaged memory load: [v301 @ X8_v50 (Il2CppClass<System.Object[]>)+40]
				array3 = (object[])0;
				// not recovered: Method not found @1833984
				bool flag7 = ex == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				ex2 = (ArgumentNullException)result;
				// not recovered: Unmanaged memory load: [v301 @ X8_v50 (Il2CppClass<System.Object[]>)+40]
				array4 = (object[])0;
				array = array2;
				if (flag7)
				{
					goto IL_08a9;
				}
			}
			object obj3 = array2.Length & 0xFFFFFFFEL;
			bool flag8 = obj3 == null;
			ex2 = (ArgumentNullException)result;
			array = array2;
			if (!flag8)
			{
				// not recovered: Unmanaged memory load: [3CD87B0]
				obj4 = 0;
				object obj5 = array2 + 40;
				obj5 = utf8String2;
				// not recovered: Method not found @1833880
				// not recovered: Method not found @1833988
				Utf8String utf8String3 = default;
				bool flag9 = (object)utf8String3 == null;
				array3 = (object[])(&result);
				if (!flag9)
				{
					nint num3 = (nint)array2;
					// not recovered: Unmanaged memory load: [v302 @ X8_v49 (Il2CppClass<System.Object[]>)+40]
					array3 = (object[])0;
					// not recovered: Method not found @1833984
					bool flag10 = ex == null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					ex2 = (ArgumentNullException)data.DisconnectReason__BackingField;
					// not recovered: Unmanaged memory load: [v302 @ X8_v49 (Il2CppClass<System.Object[]>)+40]
					array4 = (object[])0;
					array = array2;
					if (flag10)
					{
						goto IL_08a9;
					}
				}
				bool flag11 = array2.Length < 2;
				object obj6 = !flag11;
				object obj7 = array2.Length - 2;
				bool flag12 = obj7 == null;
				object obj8 = ~obj6;
				object obj9 = obj8 | flag12;
				ex2 = (ArgumentNullException)data.DisconnectReason__BackingField;
				array = array2;
				if (obj9 == null)
				{
					// not recovered: Unmanaged memory load: [3CE2C40]
					obj4 = 0;
					object obj10 = array2 + 48;
					obj10 = utf8String3;
					// not recovered: Method not found @1833880
					Debug.LogFormat((string)obj4, array2);
					Lobby currentLobby = CurrentLobby;
					bool flag13 = CurrentLobby == null;
					num4 = unchecked((nint)null);
					result = data.DisconnectReason__BackingField;
					array3 = array2;
					array = array2;
					if (!flag13)
					{
						bool flag14 = string.IsNullOrEmpty(currentLobby.Id);
						bool flag15 = !flag14;
						object obj11 = !flag15;
						if (obj11 != null)
						{
							return;
						}
						Lobby currentLobby2 = CurrentLobby;
						bool flag16 = CurrentLobby == null;
						num4 = unchecked((nint)null);
						result = data.DisconnectReason__BackingField;
						array3 = null;
						array = array2;
						if (!flag16)
						{
							Utf8String utf8String4 = currentLobby2.Id;
							bool flag17 = utf8String4 != data.LobbyId__BackingField;
							bool flag18 = !flag17;
							object obj12 = !flag18;
							if (obj12 != null)
							{
								return;
							}
							EOSManager.EOSSingleton instance = EOSManager.Instance;
							bool flag19 = instance == null;
							num4 = unchecked((nint)null);
							result = data.DisconnectReason__BackingField;
							array3 = (object[])(object)data.LobbyId__BackingField;
							array = (object[])(object)currentLobby2.Id;
							if (!flag19)
							{
								// not recovered: Unmanaged memory load: [3CD8890]
								array = (object[])0;
								nint num5 = (nint)array;
								// not recovered: Unmanaged memory load: [v666 @ X0_v71 (Il2CppClass<System.Object[]>)+98]
								object obj13 = 0;
								// not recovered: Unmanaged memory load: [v627 @ X8_v36+10]
								bool flag20 = (Handle)0 != data.LocalUserId__BackingField;
								bool flag21 = !flag20;
								object obj14 = !flag21;
								if (obj14 != null)
								{
									return;
								}
								Lobby currentLobby3 = CurrentLobby;
								bool flag22 = CurrentLobby == null;
								num4 = unchecked((nint)null);
								result = data.DisconnectReason__BackingField;
								obj4 = 66646016;
								array3 = (object[])(object)data.LocalUserId__BackingField;
								if (!flag22)
								{
									currentLobby3.RTCRoomConnected = data.IsConnected__BackingField;
									Lobby currentLobby4 = CurrentLobby;
									bool flag23 = CurrentLobby == null;
									num4 = unchecked((nint)null);
									result = data.DisconnectReason__BackingField;
									obj4 = 66646016;
									array3 = (object[])(object)data.LocalUserId__BackingField;
									if (!flag23)
									{
										bool flag24 = currentLobby4.Members == null;
										num4 = unchecked((nint)null);
										result = data.DisconnectReason__BackingField;
										obj4 = 66646016;
										array3 = (object[])(object)data.LocalUserId__BackingField;
										if (!flag24)
										{
											List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)currentLobby4.Members).GetEnumerator();
											num4 = unchecked((nint)null);
											while (enumerator.MoveNext())
											{
												bool flag25 = obj15 == null;
												obj16 = 0;
												enumerator = enumerator3;
												obj17 = 0;
												enumerator4 = enumerator3;
												ex2 = (ArgumentNullException)(&enumerator);
												obj4 = 66646016;
												array3 = null;
												if (flag25)
												{
													goto IL_087d;
												}
												EOSManager.EOSSingleton instance2 = EOSManager.Instance;
												bool flag26 = instance2 == null;
												obj16 = 0;
												enumerator = enumerator3;
												obj17 = 0;
												enumerator4 = enumerator3;
												ex2 = (ArgumentNullException)(&enumerator);
												obj4 = 66646016;
												array3 = null;
												if (!flag26)
												{
													nint num6 = (nint)array;
													// not recovered: Unmanaged memory load: [v700 @ X0_v85 (Il2CppClass<System.Object[]>)+98]
													object obj18 = 0;
													// not recovered: Unmanaged memory load: [v681 @ X8_v45+10]
													handle = (Handle)0;
													// not recovered: Unmanaged memory load: [v322 @ stack_-70_v7+10]
													nint num7 = 0;
													// not recovered: Unmanaged memory load: [v681 @ X8_v45+10]
													bool flag27 = (Handle)num7 == (Handle)0;
													bool flag28 = !flag27;
													num4 = unchecked((nint)null);
													if (flag28)
													{
														continue;
													}
													goto IL_06de;
												}
												goto IL_088b;
											}
											goto IL_0a45;
										}
									}
								}
							}
						}
					}
					goto IL_0847;
				}
			}
		}
		goto IL_085d;
		IL_0acd:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_08a9:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		handle = null;
		goto IL_08c6;
		IL_088b:
		ex = new NullReferenceException();
		obj15 = obj16;
		array4 = array3;
		goto IL_08a9;
		IL_08eb:
		NullReferenceException ex4 = new NullReferenceException();
		object obj19;
		object obj20;
		NullReferenceException ex5;
		if ((nint)handle == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj19 = 1;
			obj20 = obj17;
		}
		else
		{
			bool flag29 = (nint)handle != 1;
			ex5 = ex4;
			if (flag29)
			{
				goto IL_0acd;
			}
			// not recovered: Method not found @3AE3D70
			object obj21 = default;
			obj20 = obj21;
			// not recovered: Method not found @3AE3D80
			obj17 = obj21;
		}
		// not recovered: Method not found @277284C
		bool flag30 = obj20 == null;
		handle = null;
		ex3 = ex2;
		if (flag30)
		{
			goto IL_0807;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		handle = null;
		ex5 = (NullReferenceException)(object)ex6;
		goto IL_0acd;
		IL_0a45:
		// not recovered: Method not found @277284C
		obj19 = 0;
		enumerator = enumerator3;
		obj17 = 0;
		enumerator4 = enumerator3;
		ex2 = (ArgumentNullException)(&enumerator);
		obj4 = 66646016;
		handle = null;
		ex3 = (ArgumentNullException)(&enumerator);
		goto IL_0807;
		IL_06de:
		// not recovered: Unmanaged memory load: [v322 @ stack_-70_v7+20]
		object obj22 = 0;
		// not recovered: Unmanaged memory load: [v322 @ stack_-70_v7+20]
		bool flag31 = (nint)0 == 0;
		obj19 = 0;
		enumerator = enumerator3;
		obj17 = 0;
		enumerator4 = enumerator3;
		num4 = unchecked((nint)null);
		ex2 = (ArgumentNullException)(&enumerator);
		obj4 = 66646016;
		if (flag31)
		{
			goto IL_08dd;
		}
		_ = data.IsConnected__BackingField;
		bool flag32 = !data.IsConnected__BackingField;
		object obj23 = !flag32;
		num4 = unchecked((nint)null);
		if (obj23 == null)
		{
			// not recovered: Unmanaged memory load: [v322 @ stack_-70_v7+20]
			object obj24 = 0;
			// not recovered: Unmanaged memory load: [v322 @ stack_-70_v7+20]
			bool flag33 = (nint)0 == 0;
			obj19 = 0;
			enumerator = enumerator3;
			obj17 = 0;
			enumerator4 = enumerator3;
			num4 = unchecked((nint)null);
			ex2 = (ArgumentNullException)(&enumerator);
			obj4 = 66646016;
			if (flag33)
			{
				goto IL_08eb;
			}
			_ = 0;
			num4 = unchecked((nint)null);
		}
		goto IL_0a45;
		IL_0847:
		NullReferenceException ex7 = new NullReferenceException();
		ex2 = (ArgumentNullException)result;
		goto IL_085d;
		IL_0807:
		bool flag34 = obj19 == null;
		object obj25 = !flag34;
		obj15 = obj19;
		if (obj25 == null)
		{
			_Dirty = true;
			return;
		}
		goto IL_08c6;
		IL_085d:
		IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
		obj16 = obj15;
		enumerator = (List<System.__Canon>.Enumerator)0;
		goto IL_087d;
		IL_08c6:
		// not recovered: Method not found @186C100
		obj19 = obj15;
		goto IL_08dd;
		IL_08dd:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_08eb;
		IL_087d:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_088b;
	}

	[Token(Token = "0x600010A")]
	[Address(RVA = "0x1C02C70", Offset = "0x1BFEC70", Length = "0x454")]
	private unsafe void OnRTCRoomParticipantStatusChanged(ref ParticipantStatusChangedCallbackInfo data)
	{
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		ParticipantMetadata[] array = data.ParticipantMetadata__BackingField;
		// not recovered: Unmanaged memory load: [3CE2448]
		object obj2 = 0;
		ArgumentNullException ex = ((data.ParticipantMetadata__BackingField == null) ? null : ((ArgumentNullException)array.Length));
		// not recovered: Unknown call target operand: "SzArrayNew"
		StringComparison stringComparison = (StringComparison)obj2;
		// not recovered: Method not found @1F2BC64
		object[] array2 = default;
		bool flag = array2 == null;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		object[] array3 = (object[])3;
		object[] array4;
		ArgumentNullException ex3 = default;
		string text5 = default;
		string text6;
		List<System.__Canon>.Enumerator enumerator3 = default;
		object obj26 = default;
		Handle handle;
		NullReferenceException ex2 = default;
		List<System.__Canon>.Enumerator enumerator4;
		object obj25;
		if (!flag)
		{
			string text = default;
			bool flag2 = text == null;
			array4 = (object[])3;
			string text2;
			if (!flag2)
			{
				nint num = (nint)array2;
				// not recovered: Unmanaged memory load: [v200 @ X8_v51 (Il2CppClass<System.Object[]>)+40]
				array4 = (object[])0;
				// not recovered: Method not found @1833984
				bool flag3 = ex2 == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				text2 = text;
				// not recovered: Unmanaged memory load: [v200 @ X8_v51 (Il2CppClass<System.Object[]>)+40]
				array3 = (object[])0;
				if (flag3)
				{
					goto IL_0a3f;
				}
			}
			bool flag4 = array2.Length == 0;
			text2 = text;
			if (!flag4)
			{
				object obj3 = array2 + 32;
				obj3 = text;
				// not recovered: Method not found @1833880
				text2 = data.RoomName__BackingField;
				bool flag5 = (object)data.RoomName__BackingField == null;
				array4 = (object[])(object)text;
				if (!flag5)
				{
					nint num2 = (nint)array2;
					// not recovered: Unmanaged memory load: [v272 @ X8_v50 (Il2CppClass<System.Object[]>)+40]
					array4 = (object[])0;
					// not recovered: Method not found @1833984
					bool flag6 = ex2 == null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					// not recovered: Unmanaged memory load: [v272 @ X8_v50 (Il2CppClass<System.Object[]>)+40]
					array3 = (object[])0;
					if (flag6)
					{
						goto IL_0a3f;
					}
				}
				object obj4 = array2.Length & 0xFFFFFFFEL;
				if (obj4 != null)
				{
					object obj5 = array2 + 40;
					obj5 = text2;
					// not recovered: Method not found @1833880
					stringComparison = (StringComparison)obj2;
					// not recovered: Method not found @1F2BC64
					string text3 = default;
					bool flag7 = text3 == null;
					array4 = (object[])3;
					if (!flag7)
					{
						nint num3 = (nint)array2;
						// not recovered: Unmanaged memory load: [v273 @ X8_v49 (Il2CppClass<System.Object[]>)+40]
						array4 = (object[])0;
						// not recovered: Method not found @1833984
						bool flag8 = ex2 == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						text2 = text3;
						// not recovered: Unmanaged memory load: [v273 @ X8_v49 (Il2CppClass<System.Object[]>)+40]
						array3 = (object[])0;
						if (flag8)
						{
							goto IL_0a3f;
						}
					}
					bool flag9 = array2.Length < 2;
					object obj6 = !flag9;
					object obj7 = array2.Length - 2;
					bool flag10 = obj7 == null;
					object obj8 = ~obj6;
					object obj9 = obj8 | flag10;
					text2 = text3;
					if (obj9 == null)
					{
						// not recovered: Unmanaged memory load: [3CE2C50]
						object obj10 = 0;
						object obj11 = array2 + 48;
						obj11 = text3;
						// not recovered: Method not found @1833880
						text2 = (string)obj10;
						object obj12;
						if (data.ParticipantStatus__BackingField == RTCParticipantStatus.Joined)
						{
							// not recovered: Unmanaged memory load: [3CE2C48]
							obj12 = 0;
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD6008]
							obj12 = 0;
						}
						obj2 = obj12;
						bool flag11 = obj12 == null;
						array4 = (object[])(object)text3;
						if (!flag11)
						{
							nint num4 = (nint)array2;
							// not recovered: Unmanaged memory load: [v274 @ X8_v46 (Il2CppClass<System.Object[]>)+40]
							array4 = (object[])0;
							// not recovered: Method not found @1833984
							bool flag12 = ex2 == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							// not recovered: Unmanaged memory load: [v274 @ X8_v46 (Il2CppClass<System.Object[]>)+40]
							array3 = (object[])0;
							if (flag12)
							{
								goto IL_0a3f;
							}
						}
						object obj13 = array2.Length & 0xFFFFFFFCL;
						if (obj13 != null)
						{
							object obj14 = array2 + 56;
							obj14 = obj2;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [3CD4FE0]
							object obj15 = 0;
							// not recovered: Method not found @1833988
							object obj16 = default;
							bool flag13 = obj16 == null;
							array4 = (object[])(&ex3);
							if (!flag13)
							{
								nint num5 = (nint)array2;
								// not recovered: Unmanaged memory load: [v275 @ X8_v45 (Il2CppClass<System.Object[]>)+40]
								array4 = (object[])0;
								// not recovered: Method not found @1833984
								bool flag14 = ex2 == null;
								enumerator = (List<System.__Canon>.Enumerator)0;
								ex3 = ex;
								// not recovered: Unmanaged memory load: [v275 @ X8_v45 (Il2CppClass<System.Object[]>)+40]
								array3 = (object[])0;
								if (flag14)
								{
									goto IL_0a3f;
								}
							}
							bool flag15 = array2.Length < 4;
							object obj17 = !flag15;
							object obj18 = array2.Length - 4;
							bool flag16 = obj18 == null;
							object obj19 = ~obj17;
							object obj20 = obj19 | flag16;
							ex3 = ex;
							if (obj20 == null)
							{
								object obj21 = array2 + 64;
								obj21 = obj16;
								// not recovered: Method not found @1833880
								Debug.LogFormat(text2, array2);
								Lobby currentLobby = CurrentLobby;
								bool flag17 = CurrentLobby == null;
								enumerator = (List<System.__Canon>.Enumerator)0;
								ex3 = ex;
								array3 = array2;
								stringComparison = StringComparison.CurrentCulture;
								if (!flag17)
								{
									bool flag18 = string.IsNullOrEmpty(currentLobby.RTCRoomName);
									bool flag19 = !flag18;
									object obj22 = !flag19;
									if (obj22 != null)
									{
										return;
									}
									Lobby currentLobby2 = CurrentLobby;
									bool flag20 = CurrentLobby == null;
									enumerator = (List<System.__Canon>.Enumerator)0;
									ex3 = ex;
									array3 = null;
									stringComparison = StringComparison.CurrentCulture;
									if (!flag20)
									{
										// not recovered: Unmanaged memory load: [3CD87A0]
										object obj23 = 0;
										object obj24 = obj23;
										// not recovered: Unmanaged memory load: [v725 @ X0_v70+DC]
										array = (ParticipantMetadata[])0;
										string text4 = data.RoomName__BackingField;
										bool flag21 = currentLobby2.RTCRoomName == null;
										enumerator = (List<System.__Canon>.Enumerator)0;
										ex3 = ex;
										array3 = null;
										stringComparison = StringComparison.CurrentCulture;
										if (!flag21)
										{
											if (!currentLobby2.RTCRoomName.Equals(text4, StringComparison.OrdinalIgnoreCase))
											{
												return;
											}
											Lobby currentLobby3 = CurrentLobby;
											bool flag22 = CurrentLobby == null;
											enumerator = (List<System.__Canon>.Enumerator)0;
											obj25 = 0;
											ex3 = ex;
											array3 = (object[])(object)text4;
											stringComparison = StringComparison.OrdinalIgnoreCase;
											if (!flag22)
											{
												bool flag23 = currentLobby3.Members == null;
												enumerator = (List<System.__Canon>.Enumerator)0;
												obj25 = 0;
												ex3 = ex;
												array3 = (object[])(object)text4;
												stringComparison = StringComparison.OrdinalIgnoreCase;
												if (!flag23)
												{
													List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)currentLobby3.Members).GetEnumerator();
													stringComparison = StringComparison.OrdinalIgnoreCase;
													while (true)
													{
														bool flag24 = enumerator.MoveNext();
														bool flag25 = !flag24;
														array = (ParticipantMetadata[])(&enumerator);
														if (flag25)
														{
															break;
														}
														bool flag26 = text5 == null;
														text6 = null;
														enumerator = enumerator3;
														obj26 = 0;
														enumerator4 = enumerator3;
														obj25 = 0;
														array = (ParticipantMetadata[])(&enumerator);
														ex3 = (ArgumentNullException)(&enumerator);
														array4 = null;
														if (!flag26)
														{
															handle = data.ParticipantId__BackingField;
															bool flag27 = (Handle)text5._stringLength != data.ParticipantId__BackingField;
															bool flag28 = !flag27;
															object obj27 = !flag28;
															stringComparison = StringComparison.CurrentCulture;
															if (obj27 != null)
															{
																continue;
															}
															goto IL_0844;
														}
														goto IL_0a13;
													}
													goto IL_0c5b;
												}
											}
										}
									}
								}
								goto IL_0a31;
							}
						}
					}
				}
			}
			IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
			text6 = text5;
			enumerator = (List<System.__Canon>.Enumerator)0;
			goto IL_0a13;
		}
		goto IL_0a31;
		IL_0a81:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0a8f;
		IL_0a8f:
		NullReferenceException ex6 = new NullReferenceException();
		string text7;
		object obj28;
		NullReferenceException ex7;
		if ((nint)handle == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			text7 = (string)1;
			obj28 = obj26;
		}
		else
		{
			bool flag29 = (nint)handle != 1;
			ex7 = ex6;
			if (flag29)
			{
				goto IL_0cf1;
			}
			// not recovered: Method not found @3AE3D70
			object obj29 = default;
			obj28 = obj29;
			// not recovered: Method not found @3AE3D80
			obj26 = obj29;
		}
		// not recovered: Method not found @277284C
		bool flag30 = obj28 == null;
		handle = null;
		ArgumentNullException ex8 = ex3;
		if (flag30)
		{
			goto IL_09c2;
		}
		OutOfMemoryException ex9 = new OutOfMemoryException();
		handle = null;
		ex7 = (NullReferenceException)(object)ex9;
		goto IL_0cf1;
		IL_0a31:
		ex2 = new NullReferenceException();
		goto IL_0a3f;
		IL_09c2:
		bool flag31 = text7 == null;
		object obj30 = !flag31;
		text5 = text7;
		if (obj30 == null)
		{
			return;
		}
		goto IL_0a5c;
		IL_0a5c:
		// not recovered: Method not found @186C100
		text7 = text5;
		goto IL_0a73;
		IL_0844:
		// not recovered: Unmanaged memory load: [v344 @ stack_-78_v7 (System.String)+20]
		object obj31 = 0;
		if (data.ParticipantStatus__BackingField != RTCParticipantStatus.Joined)
		{
			// not recovered: Unmanaged memory load: [v344 @ stack_-78_v7 (System.String)+20]
			bool flag32 = (nint)0 == 0;
			text7 = null;
			enumerator = enumerator3;
			obj26 = 0;
			enumerator4 = enumerator3;
			obj25 = 0;
			ex3 = (ArgumentNullException)(&enumerator);
			stringComparison = StringComparison.CurrentCulture;
			if (flag32)
			{
				goto IL_0a73;
			}
			_ = 0;
			// not recovered: Unmanaged memory load: [v344 @ stack_-78_v7 (System.String)+20]
			object obj32 = 0;
			// not recovered: Unmanaged memory load: [v344 @ stack_-78_v7 (System.String)+20]
			bool flag33 = (nint)0 == 0;
			text7 = null;
			enumerator = enumerator3;
			obj26 = 0;
			enumerator4 = enumerator3;
			obj25 = 0;
			ex3 = (ArgumentNullException)(&enumerator);
			stringComparison = StringComparison.CurrentCulture;
			if (flag33)
			{
				goto IL_0a81;
			}
			_ = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [v344 @ stack_-78_v7 (System.String)+20]
			bool flag34 = (nint)0 == 0;
			text7 = null;
			enumerator = enumerator3;
			obj26 = 0;
			enumerator4 = enumerator3;
			obj25 = 0;
			ex3 = (ArgumentNullException)(&enumerator);
			stringComparison = StringComparison.CurrentCulture;
			if (flag34)
			{
				goto IL_0a8f;
			}
			_ = 1;
			array = (ParticipantMetadata[])1;
		}
		_Dirty = true;
		stringComparison = StringComparison.CurrentCulture;
		goto IL_0c5b;
		IL_0a73:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_0a81;
		IL_0cf1:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0a13:
		NullReferenceException ex11 = new NullReferenceException();
		text5 = text6;
		array3 = array4;
		goto IL_0a31;
		IL_0c5b:
		// not recovered: Method not found @277284C
		text7 = null;
		enumerator = enumerator3;
		obj26 = 0;
		enumerator4 = enumerator3;
		obj25 = 0;
		ex3 = (ArgumentNullException)(&enumerator);
		handle = null;
		ex8 = (ArgumentNullException)(&enumerator);
		goto IL_09c2;
		IL_0a3f:
		// not recovered: Method not found @1833D8C
		ex8 = new ArgumentNullException();
		handle = null;
		goto IL_0a5c;
	}

	[Token(Token = "0x600010B")]
	[Address(RVA = "0x1C030C4", Offset = "0x1BFF0C4", Length = "0x2A8")]
	private unsafe void OnRTCRoomParticipantAudioUpdateRecieved(ref ParticipantUpdatedCallbackInfo data)
	{
		Lobby currentLobby = CurrentLobby;
		bool flag = CurrentLobby == null;
		Utf8String utf8String2 = default;
		Utf8String utf8String = utf8String2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		string text = (string)System.Runtime.CompilerServices.Unsafe.AsPointer(ref data);
		NullReferenceException ex = default;
		bool flag10;
		nint num;
		object obj4;
		if (!flag)
		{
			bool flag2 = string.IsNullOrEmpty(currentLobby.RTCRoomName);
			bool flag3 = !flag2;
			object obj = !flag3;
			if (obj != null)
			{
				return;
			}
			Lobby currentLobby2 = CurrentLobby;
			bool flag4 = CurrentLobby == null;
			utf8String = utf8String2;
			enumerator = (List<System.__Canon>.Enumerator)0;
			text = null;
			if (!flag4)
			{
				// not recovered: Unmanaged memory load: [3CD87A0]
				object obj2 = 0;
				object obj3 = obj2;
				// not recovered: Unmanaged memory load: [v238 @ X0_v32+DC]
				ex = (NullReferenceException)0;
				string text2 = data.RoomName__BackingField;
				bool flag5 = currentLobby2.RTCRoomName == null;
				utf8String = utf8String2;
				enumerator = (List<System.__Canon>.Enumerator)0;
				text = null;
				if (!flag5)
				{
					if (!currentLobby2.RTCRoomName.Equals(text2, StringComparison.OrdinalIgnoreCase))
					{
						return;
					}
					Lobby currentLobby3 = CurrentLobby;
					bool flag6 = CurrentLobby == null;
					utf8String = utf8String2;
					enumerator = (List<System.__Canon>.Enumerator)0;
					obj4 = 0;
					num = 5;
					text = text2;
					if (!flag6)
					{
						bool flag7 = currentLobby3.Members == null;
						utf8String = utf8String2;
						enumerator = (List<System.__Canon>.Enumerator)0;
						obj4 = 0;
						num = 5;
						text = text2;
						if (!flag7)
						{
							List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)currentLobby3.Members).GetEnumerator();
							num = 5;
							while (true)
							{
								bool flag8 = enumerator.MoveNext();
								bool flag9 = !flag8;
								flag10 = (byte)(&enumerator) != 0;
								if (flag9)
								{
									break;
								}
								if ((object)utf8String2 != null)
								{
									bool flag11 = (Handle)utf8String2.Length__BackingField != data.ParticipantId__BackingField;
									bool flag12 = !flag11;
									object obj5 = !flag12;
									num = unchecked((nint)null);
									if (obj5 != null)
									{
										continue;
									}
									goto IL_0259;
								}
								goto IL_0471;
							}
							goto IL_0643;
						}
					}
				}
			}
		}
		goto IL_04bb;
		IL_04bb:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_04c9;
		IL_04fc:
		NullReferenceException ex3 = new NullReferenceException();
		object obj6;
		object obj7 = default;
		NullReferenceException ex4;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			utf8String = (Utf8String)1;
			obj6 = obj7;
		}
		else
		{
			bool flag13 = (nint)text != 1;
			ex4 = ex3;
			if (flag13)
			{
				goto IL_06f7;
			}
			// not recovered: Method not found @3AE3D70
			object obj8 = default;
			obj6 = obj8;
			// not recovered: Method not found @3AE3D80
			obj7 = obj8;
		}
		// not recovered: Method not found @277284C
		bool flag14 = obj6 == null;
		text = null;
		NullReferenceException ex5 = default;
		ex2 = ex5;
		if (flag14)
		{
			goto IL_0440;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		text = null;
		ex4 = (NullReferenceException)(object)ex6;
		goto IL_06f7;
		IL_0259:
		// not recovered: Unmanaged memory load: [v54 @ stack_-58 (Epic.OnlineServices.Utf8String)+20]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v54 @ stack_-58 (Epic.OnlineServices.Utf8String)+20]
		bool flag15 = (nint)0 == 0;
		utf8String = null;
		List<System.__Canon>.Enumerator enumerator3 = default;
		enumerator = enumerator3;
		obj7 = 0;
		List<System.__Canon>.Enumerator enumerator4 = enumerator3;
		ex5 = (NullReferenceException)(&enumerator);
		obj4 = 0;
		num = unchecked((nint)null);
		flag10 = (byte)(&enumerator) != 0;
		text = (string)(object)data.ParticipantId__BackingField;
		if (flag15)
		{
			goto IL_04e0;
		}
		flag10 = data.Speaking__BackingField;
		// not recovered: Unmanaged memory load: [v232 @ X8_v20+11]
		if ((nint)0 != (data.Speaking__BackingField ? 1 : 0))
		{
			_ = data.Speaking__BackingField;
		}
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		bool flag16 = instance == null;
		utf8String = null;
		enumerator = enumerator3;
		obj7 = 0;
		enumerator4 = enumerator3;
		ex5 = (NullReferenceException)(&enumerator);
		obj4 = 0;
		num = unchecked((nint)null);
		text = (string)(object)data.ParticipantId__BackingField;
		if (flag16)
		{
			goto IL_04ee;
		}
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj10 = 0;
		object obj11 = obj10;
		// not recovered: Unmanaged memory load: [v501 @ X0_v54+98]
		object obj12 = 0;
		int num2 = utf8String2.Length__BackingField;
		// not recovered: Unmanaged memory load: [v503 @ X8_v27+10]
		if ((Handle)num2 != (Handle)0)
		{
			// not recovered: Unmanaged memory load: [v54 @ stack_-58 (Epic.OnlineServices.Utf8String)+20]
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [v54 @ stack_-58 (Epic.OnlineServices.Utf8String)+20]
			bool flag17 = (nint)0 == 0;
			utf8String = null;
			enumerator = enumerator3;
			obj7 = 0;
			enumerator4 = enumerator3;
			ex5 = (NullReferenceException)(&enumerator);
			obj4 = 0;
			num = unchecked((nint)null);
			// not recovered: Unmanaged memory load: [v503 @ X8_v27+10]
			text = (string)0;
			if (flag17)
			{
				goto IL_04fc;
			}
			object obj14 = data.AudioStatus__BackingField - 1;
			bool flag18 = obj14 == null;
			bool flag19 = !flag18;
			flag10 = flag19;
		}
		_Dirty = true;
		num = unchecked((nint)null);
		goto IL_0643;
		IL_04ee:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_04fc;
		IL_0643:
		// not recovered: Method not found @277284C
		utf8String = null;
		enumerator = enumerator3;
		obj7 = 0;
		enumerator4 = enumerator3;
		ex5 = (NullReferenceException)(&enumerator);
		obj4 = 0;
		text = null;
		ex2 = (NullReferenceException)(&enumerator);
		goto IL_0440;
		IL_04c9:
		// not recovered: Method not found @186C100
		flag10 = (byte)(int)ex != 0;
		goto IL_04e0;
		IL_0440:
		bool flag20 = (object)utf8String == null;
		object obj15 = !flag20;
		ex = (NullReferenceException)flag10;
		if (obj15 == null)
		{
			return;
		}
		goto IL_04c9;
		IL_04e0:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_04ee;
		IL_06f7:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0471:
		NullReferenceException ex9 = new NullReferenceException();
		utf8String = null;
		enumerator = enumerator3;
		obj7 = 0;
		enumerator4 = enumerator3;
		ex5 = (NullReferenceException)(&enumerator);
		obj4 = 0;
		ex = (NullReferenceException)(&enumerator);
		text = null;
		goto IL_04bb;
	}

	[Token(Token = "0x600010C")]
	[Address(RVA = "0x1C0336C", Offset = "0x1BFF36C", Length = "0x13C")]
	public void OnLoggedIn()
	{
		// not recovered: Unmanaged memory load: [3CE2A90]
		object obj = 0;
		_Dirty = true;
		object obj2 = this + 40;
		obj2 = 0;
		// not recovered: Method not found @1833880
		Lobby lobby = new Lobby();
		object obj3 = this + 16;
		obj3 = lobby;
		// not recovered: Method not found @1833880
		SubscribeToLobbyUpdates();
		SubscribeToLobbyInvites();
		object obj4 = this + 128;
		obj4 = 0;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE0EF0]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v69 @ X8_v6+98]
		object obj7 = 0;
		object obj8 = obj7;
		object obj9 = obj8;
		// not recovered: Unmanaged memory load: [3CE14F8]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v74 @ X8_v8+126]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v74 @ X8_v8+126]
		if ((nint)0 == 0)
		{
			goto IL_010f;
		}
		// not recovered: Unmanaged memory load: [v74 @ X8_v8+90]
		object obj12 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v130 @ X10_v7-8]
			if (0 == (nint)obj10)
			{
				break;
			}
			obj11--;
			obj12 += 16;
			if ((nint)obj11 != 1)
			{
				continue;
			}
			goto IL_010f;
		}
		object obj13 = obj12 + 11;
		object obj14 = obj9 + obj13;
		object obj15 = obj14 + 304;
		goto IL_01dd;
		IL_010f:
		// not recovered: Method not found @186D9C8
		goto IL_01dd;
		IL_01dd:
		object obj16 = obj15;
		// not recovered: Unmanaged memory load: [v189 @ X0_v16+8]
		object obj17 = 0;
		// not recovered: Indirect jump: v145 @ X2_v2 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600010D")]
	[Address(RVA = "0x1C034A8", Offset = "0x1BFF4A8", Length = "0x124")]
	public void OnLoggedOut()
	{
		// not recovered: Unmanaged memory load: [3CE2A90]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE2AE0]
		object obj2 = 0;
		LeaveLobby(null);
		UnsubscribeFromLobbyInvites();
		UnsubscribeFromLobbyUpdates();
		Lobby lobby = new Lobby();
		object obj3 = this + 16;
		obj3 = lobby;
		// not recovered: Method not found @1833880
		LobbyJoinRequest lobbyJoinRequest = new LobbyJoinRequest();
		object obj4 = this + 24;
		obj4 = lobbyJoinRequest;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE2AE8]
		object obj5 = 0;
		// not recovered: Method not found @26BF84C
		object obj6 = this + 40;
		obj6 = 0;
		// not recovered: Method not found @1833880
		LobbySearch lobbySearch = new LobbySearch();
		object obj7 = this + 48;
		obj7 = lobbySearch;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @26BF84C
	}

	[Token(Token = "0x600010E")]
	[Address(RVA = "0x1C035CC", Offset = "0x1BFF5CC", Length = "0x3BC")]
	public unsafe void CreateLobby(Lobby lobbyProperties, OnLobbyCallback CreateLobbyCompleted)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		bool flag = instance == null;
		uint num = 0u;
		OnLobbyCallback onLobbyCallback = CreateLobbyCompleted;
		Lobby lobby = lobbyProperties;
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v147 @ X0_v15+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v166 @ X8_v10+10]
			bool flag2 = (nint)0 == 0;
			num = 0u;
			onLobbyCallback = CreateLobbyCompleted;
			lobby = lobbyProperties;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [v166 @ X8_v10+10]
				if (!((ProductUserId)0).IsValid())
				{
					// not recovered: Unmanaged memory load: [3CE2C60]
					object message = 0;
					Debug.LogError(message);
					if (CreateLobbyCompleted != null)
					{
						IntPtr method_code = ((Delegate)CreateLobbyCompleted).method_code;
						IntPtr method = ((Delegate)CreateLobbyCompleted).method;
						IntPtr invoke_impl = ((Delegate)CreateLobbyCompleted).invoke_impl;
						// not recovered: Indirect jump: v284 @ X3_v5 (System.IntPtr) (should have been resolved before IL gen)
					}
					return;
				}
				object obj4 = this + 16;
				object obj5 = obj4;
				bool flag3 = obj4 == null;
				num = 0u;
				onLobbyCallback = CreateLobbyCompleted;
				lobby = null;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [v167 @ X8_v17+10]
					bool flag4 = string.IsNullOrEmpty((string)0);
					bool flag5 = !flag4;
					object obj6 = !flag5;
					onLobbyCallback = CreateLobbyCompleted;
					if (obj6 != null)
					{
						goto IL_02b7;
					}
					// not recovered: Unmanaged memory load: [3CD4F58]
					object obj7 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					object obj8 = obj4;
					bool flag6 = obj4 == null;
					num = 0u;
					onLobbyCallback = CreateLobbyCompleted;
					lobby = (Lobby)1;
					if (!flag6)
					{
						object[] array = default;
						bool flag7 = array == null;
						num = 0u;
						onLobbyCallback = CreateLobbyCompleted;
						lobby = (Lobby)1;
						if (!flag7)
						{
							// not recovered: Unmanaged memory load: [v168 @ X8_v41+10]
							bool flag8 = (nint)0 == 0;
							Lobby lobby2 = (Lobby)1;
							if (!flag8)
							{
								nint num2 = (nint)array;
								// not recovered: Unmanaged memory load: [v255 @ X8_v49 (Il2CppClass<System.Object[]>)+40]
								lobby2 = (Lobby)0;
								// not recovered: Method not found @1833984
								bool flag9 = ex == null;
								num = 0u;
								onLobbyCallback = CreateLobbyCompleted;
								// not recovered: Unmanaged memory load: [v255 @ X8_v49 (Il2CppClass<System.Object[]>)+40]
								lobby = (Lobby)0;
								if (flag9)
								{
									goto IL_0593;
								}
							}
							bool flag10 = array.Length == 0;
							num = 0u;
							onLobbyCallback = CreateLobbyCompleted;
							lobby = lobby2;
							if (!flag10)
							{
								object obj9 = array + 32;
								// not recovered: Unmanaged memory load: [v168 @ X8_v41+10]
								obj9 = 0;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CE2C68]
								object format = 0;
								Debug.LogWarningFormat((string)format, array);
								LeaveLobby(null);
								onLobbyCallback = null;
								goto IL_02b7;
							}
							goto IL_0585;
						}
					}
				}
			}
		}
		goto IL_0577;
		IL_0585:
		ex = new IndexOutOfRangeException();
		goto IL_0593;
		IL_0577:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0585;
		IL_02b7:
		// not recovered: Method not found @1833880
		bool flag11 = lobbyProperties == null;
		num = 0u;
		// not recovered: Unmanaged memory load: [v166 @ X8_v10+10]
		lobby = (Lobby)0;
		if (!flag11)
		{
			num = lobbyProperties.MaxNumLobbyMembers;
			Utf8String utf8String = lobbyProperties.BucketId;
			CreateLobbyOptions options = default;
			object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 24));
			// not recovered: Method not found @1833880
			bool? flag12 = (bool?)(object)(lobbyProperties + 69);
			bool flag13 = flag12 == (object)0;
			lobby = (Lobby)(object)utf8String;
			if (!flag13)
			{
				bool value = ((bool?*)flag12)->Value;
				lobby = null;
			}
			if (~(lobbyProperties.RTCRoomEnabled ? 1u : 0u) == 0)
			{
				object obj11 = this + 168;
				if (obj11 != null)
				{
					num = (uint)(int)obj11;
				}
			}
			EOSManager.EOSSingleton instance2 = EOSManager.Instance;
			if (instance2 != null)
			{
				LobbyInterface eOSLobbyInterface = instance2.GetEOSLobbyInterface();
				// not recovered: Unmanaged memory load: [3CD9920]
				object obj12 = 0;
				object obj13 = default;
				OnCreateLobbyCallback onCreateLobbyCallback = new OnCreateLobbyCallback(this, (IntPtr)obj13);
				// not recovered: Unmanaged memory load: [3CE2C58]
				obj13 = 0;
				bool flag14 = (object)eOSLobbyInterface == null;
				nint num3 = unchecked((nint)null);
				onLobbyCallback = (OnLobbyCallback)obj13;
				lobby = (Lobby)(object)this;
				if (!flag14)
				{
					eOSLobbyInterface.CreateLobby(ref options, CreateLobbyCompleted, onCreateLobbyCallback);
					object obj4 = lobbyProperties;
					// not recovered: Method not found @1833880
					object obj14 = obj4;
					bool flag15 = obj4 == null;
					object obj15 = 0;
					num3 = (nint)onCreateLobbyCallback;
					onLobbyCallback = CreateLobbyCompleted;
					lobby = lobbyProperties;
					if (!flag15)
					{
						_ = 1;
						bool flag16 = obj4 == null;
						obj15 = 0;
						num3 = (nint)onCreateLobbyCallback;
						onLobbyCallback = CreateLobbyCompleted;
						lobby = lobbyProperties;
						if (!flag16)
						{
							object obj16 = obj4 + 24;
							// not recovered: Unmanaged memory load: [v166 @ X8_v10+10]
							obj16 = 0;
							// not recovered: Method not found @1833880
							return;
						}
					}
				}
			}
		}
		goto IL_0577;
		IL_0593:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x600010F")]
	[Address(RVA = "0x1C03988", Offset = "0x1BFF988", Length = "0x8FC")]
	public unsafe void ModifyLobby(Lobby lobbyUpdates, OnLobbyCallback ModififyLobbyCompleted)
	{
		Lobby currentLobby = CurrentLobby;
		bool flag = CurrentLobby == null;
		UpdateLobbyOptions updateLobbyOptions = (UpdateLobbyOptions)0;
		Handle handle = null;
		LobbyModificationSetInvitesAllowedOptions lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
		LobbyModificationSetPermissionLevelOptions options = (LobbyModificationSetPermissionLevelOptions)0;
		LobbyModificationAddAttributeOptions options2 = (LobbyModificationAddAttributeOptions)0;
		LobbyModificationAddAttributeOptions lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
		LobbyModificationSetMaxMembersOptions options3 = (LobbyModificationSetMaxMembersOptions)0;
		LobbyModificationSetBucketIdOptions options4 = (LobbyModificationSetBucketIdOptions)0;
		LobbyModificationSetBucketIdOptions lobbyModificationSetBucketIdOptions = (LobbyModificationSetBucketIdOptions)0;
		LobbyModification outLobbyModificationHandle = null;
		UpdateLobbyModificationOptions options5 = (UpdateLobbyModificationOptions)0;
		OnLobbyCallback onLobbyCallback = ModififyLobbyCompleted;
		Handle handle2 = (Handle)(object)lobbyUpdates;
		EOSLobbyManager eOSLobbyManager = this;
		Lobby lobby = lobbyUpdates;
		ProductUserId productUserId = (ProductUserId)66658304;
		if (!flag)
		{
			if (string.IsNullOrEmpty(currentLobby.Id))
			{
				// not recovered: Unmanaged memory load: [3CE2C80]
				object message = 0;
				Debug.LogError(message);
				if (ModififyLobbyCompleted != null)
				{
					IntPtr method_code = ((Delegate)ModififyLobbyCompleted).method_code;
					IntPtr method = ((Delegate)ModififyLobbyCompleted).method;
					object obj = 38;
					goto IL_1a04;
				}
				return;
			}
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			bool flag2 = instance == null;
			updateLobbyOptions = (UpdateLobbyOptions)0;
			handle = null;
			lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
			options = (LobbyModificationSetPermissionLevelOptions)0;
			options2 = (LobbyModificationAddAttributeOptions)0;
			lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
			options3 = (LobbyModificationSetMaxMembersOptions)0;
			options4 = (LobbyModificationSetBucketIdOptions)0;
			lobbyModificationSetBucketIdOptions = (LobbyModificationSetBucketIdOptions)0;
			outLobbyModificationHandle = null;
			options5 = (UpdateLobbyModificationOptions)0;
			onLobbyCallback = ModififyLobbyCompleted;
			handle2 = null;
			eOSLobbyManager = this;
			lobby = lobbyUpdates;
			productUserId = (ProductUserId)66658304;
			if (!flag2)
			{
				goto IL_1a1b;
			}
		}
		goto IL_12de;
		IL_1828:
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		bool flag3 = instance2 == null;
		updateLobbyOptions = (UpdateLobbyOptions)outLobbyModificationHandle;
		handle = outLobbyModificationHandle;
		OnLobbyCallback onLobbyCallback2;
		onLobbyCallback = onLobbyCallback2;
		handle2 = outLobbyModificationHandle;
		nint num;
		if (!flag3)
		{
			LobbyInterface eOSLobbyInterface = instance2.GetEOSLobbyInterface();
			// not recovered: Unmanaged memory load: [3CD9940]
			object obj2 = 0;
			object obj3 = default;
			OnUpdateLobbyCallback completionDelegate = new OnUpdateLobbyCallback(eOSLobbyManager, (IntPtr)obj3);
			// not recovered: Unmanaged memory load: [3CE2400]
			obj3 = 0;
			bool flag4 = (object)eOSLobbyInterface == null;
			updateLobbyOptions = (UpdateLobbyOptions)outLobbyModificationHandle;
			handle = outLobbyModificationHandle;
			num = unchecked((nint)null);
			onLobbyCallback = (OnLobbyCallback)obj3;
			handle2 = (Handle)(object)eOSLobbyManager;
			lobby = (Lobby)(object)eOSLobbyInterface;
			if (!flag4)
			{
				eOSLobbyInterface.UpdateLobby(ref updateLobbyOptions, ModififyLobbyCompleted, completionDelegate);
				return;
			}
		}
		goto IL_12de;
		IL_0ba0:
		bool flag5 = lobbyUpdates.MaxNumLobbyMembers == 0;
		options3 = (LobbyModificationSetMaxMembersOptions)0;
		if (flag5)
		{
			goto IL_0d9e;
		}
		bool flag6 = (object)outLobbyModificationHandle == null;
		updateLobbyOptions = (UpdateLobbyOptions)0;
		handle = null;
		lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
		options = (LobbyModificationSetPermissionLevelOptions)0;
		options2 = (LobbyModificationAddAttributeOptions)0;
		lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
		options3 = (LobbyModificationSetMaxMembersOptions)lobbyUpdates.MaxNumLobbyMembers;
		num = unchecked((nint)null);
		eOSLobbyManager = this;
		lobby = lobbyUpdates;
		// not recovered: Unmanaged memory load: [v390 @ X8_v46+10]
		productUserId = (ProductUserId)0;
		AttributeData? attributeData;
		object format;
		EOSLobbyManager args;
		Result result2;
		if (!flag6)
		{
			Result result = outLobbyModificationHandle.SetMaxMembers(ref options3);
			bool flag7 = result == Result.Success;
			options3 = (LobbyModificationSetMaxMembersOptions)lobbyUpdates.MaxNumLobbyMembers;
			onLobbyCallback = null;
			handle2 = (Handle)(&options3);
			if (flag7)
			{
				goto IL_0d9e;
			}
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj4 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			EOSLobbyManager eOSLobbyManager2 = default;
			bool flag8 = eOSLobbyManager2 == null;
			updateLobbyOptions = (UpdateLobbyOptions)0;
			handle = null;
			lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
			options = (LobbyModificationSetPermissionLevelOptions)0;
			options2 = (LobbyModificationAddAttributeOptions)0;
			lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
			attributeData = (AttributeData?)(object)result;
			num = unchecked((nint)null);
			onLobbyCallback = null;
			handle2 = (Handle)(&attributeData);
			eOSLobbyManager = eOSLobbyManager2;
			lobby = lobbyUpdates;
			if (!flag8)
			{
				// not recovered: Method not found @15D4A90
				// not recovered: Method not found @15D4AC4
				// not recovered: Unmanaged memory load: [3CE2C98]
				format = 0;
				lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
				num = unchecked((nint)null);
				args = eOSLobbyManager2;
				result2 = result;
				goto IL_1a38;
			}
		}
		goto IL_12de;
		IL_166e:
		Lobby currentLobby2;
		object obj6 = (lobby.AllowInvites ? 1 : 0) - (currentLobby2.AllowInvites ? 1 : 0);
		Handle handle3;
		if (lobby.AllowInvites != currentLobby2.AllowInvites)
		{
			bool flag9 = (object)outLobbyModificationHandle == null;
			lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)lobby.AllowInvites;
			onLobbyCallback = onLobbyCallback2;
			handle2 = handle3;
			if (!flag9)
			{
				Result result3 = outLobbyModificationHandle.SetInvitesAllowed(ref lobbyModificationSetInvitesAllowedOptions);
				bool flag10 = result3 == Result.Success;
				onLobbyCallback2 = null;
				if (flag10)
				{
					goto IL_1828;
				}
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj7 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				// not recovered: Unmanaged memory load: [3CD87B0]
				object obj8 = 0;
				// not recovered: Method not found @1833988
				EOSLobbyManager eOSLobbyManager3 = default;
				bool flag11 = eOSLobbyManager3 == null;
				lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)lobby.AllowInvites;
				attributeData = (AttributeData?)(object)result3;
				onLobbyCallback = null;
				handle2 = (Handle)(&attributeData);
				eOSLobbyManager = eOSLobbyManager3;
				lobby = (Lobby)result3;
				if (!flag11)
				{
					// not recovered: Method not found @15D4A90
					// not recovered: Method not found @15D4AC4
					// not recovered: Unmanaged memory load: [3CE2C70]
					object format2 = 0;
					Debug.LogErrorFormat((string)format2, (object[])(object)eOSLobbyManager3);
					if (ModififyLobbyCompleted != null)
					{
						IntPtr invoke_impl = ((Delegate)ModififyLobbyCompleted).invoke_impl;
						IntPtr method_code2 = ((Delegate)ModififyLobbyCompleted).method_code;
						Result result4 = result3;
						goto IL_1b19;
					}
					return;
				}
			}
			goto IL_12de;
		}
		goto IL_1828;
		IL_0d9e:
		List<System.__Canon> attributes = (List<System.__Canon>)(object)lobbyUpdates.Attributes;
		bool flag12 = lobbyUpdates.Attributes == null;
		updateLobbyOptions = (UpdateLobbyOptions)0;
		handle = null;
		lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
		options = (LobbyModificationSetPermissionLevelOptions)0;
		options2 = (LobbyModificationAddAttributeOptions)0;
		lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
		num = unchecked((nint)null);
		eOSLobbyManager = this;
		lobby = lobbyUpdates;
		// not recovered: Unmanaged memory load: [v390 @ X8_v46+10]
		productUserId = (ProductUserId)0;
		if (flag12)
		{
			goto IL_12de;
		}
		options2 = (LobbyModificationAddAttributeOptions)0;
		LobbyModificationAddAttributeOptions lobbyModificationAddAttributeOptions3 = default;
		LobbyModificationAddAttributeOptions lobbyModificationAddAttributeOptions2 = lobbyModificationAddAttributeOptions3;
		LobbyModificationAddAttributeOptions lobbyModificationAddAttributeOptions5 = default;
		LobbyModificationAddAttributeOptions lobbyModificationAddAttributeOptions4 = lobbyModificationAddAttributeOptions5;
		LobbyModificationAddAttributeOptions lobbyModificationAddAttributeOptions7 = default;
		LobbyModificationAddAttributeOptions lobbyModificationAddAttributeOptions6 = lobbyModificationAddAttributeOptions7;
		LobbyModificationAddAttributeOptions lobbyModificationAddAttributeOptions8 = (LobbyModificationAddAttributeOptions)0;
		OnLobbyCallback onLobbyCallback3 = onLobbyCallback;
		Handle handle4 = handle2;
		int num2 = 0;
		LobbyModificationAddAttributeOptions lobbyModificationAddAttributeOptions9 = default;
		LobbyModificationAddAttributeOptions lobbyModificationAddAttributeOptions10 = default;
		Result result5;
		while (true)
		{
			obj6 = num2 - attributes._size;
			bool flag13 = obj6 == null;
			bool flag14 = num2 >= attributes._size;
			updateLobbyOptions = (UpdateLobbyOptions)0;
			handle = null;
			lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
			options = (LobbyModificationSetPermissionLevelOptions)0;
			lobbyModificationAddAttributeOptions3 = lobbyModificationAddAttributeOptions2;
			lobbyModificationAddAttributeOptions5 = lobbyModificationAddAttributeOptions4;
			lobbyModificationAddAttributeOptions7 = lobbyModificationAddAttributeOptions6;
			lobbyModificationAddAttributeOptions = lobbyModificationAddAttributeOptions8;
			num = unchecked((nint)null);
			onLobbyCallback = onLobbyCallback3;
			handle2 = handle4;
			eOSLobbyManager = this;
			lobby = lobbyUpdates;
			productUserId = (ProductUserId)num2;
			if (flag14)
			{
				break;
			}
			System.__Canon _Canon = attributes[num2];
			bool flag15 = _Canon == null;
			updateLobbyOptions = (UpdateLobbyOptions)0;
			handle = null;
			lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
			options = (LobbyModificationSetPermissionLevelOptions)0;
			lobbyModificationAddAttributeOptions3 = lobbyModificationAddAttributeOptions2;
			lobbyModificationAddAttributeOptions5 = lobbyModificationAddAttributeOptions4;
			lobbyModificationAddAttributeOptions7 = lobbyModificationAddAttributeOptions6;
			lobbyModificationAddAttributeOptions = lobbyModificationAddAttributeOptions8;
			num = unchecked((nint)null);
			onLobbyCallback = null;
			handle2 = (Handle)num2;
			eOSLobbyManager = this;
			lobby = lobbyUpdates;
			productUserId = (ProductUserId)num2;
			if (!flag15)
			{
				AttributeData asAttribute = ((LobbyAttribute)(object)_Canon).AsAttribute;
				attributeData = (AttributeData)(&lobbyModificationAddAttributeOptions9);
				// not recovered: Method not found @3AE3D60
				object obj9 = (nint)(&options2) | (nint)8;
				// not recovered: Method not found @1833880
				bool flag16 = lobbyUpdates.Attributes == null;
				updateLobbyOptions = (UpdateLobbyOptions)0;
				handle = null;
				lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
				options = (LobbyModificationSetPermissionLevelOptions)0;
				options2 = (LobbyModificationAddAttributeOptions)0;
				lobbyModificationAddAttributeOptions3 = (LobbyModificationAddAttributeOptions)0;
				lobbyModificationAddAttributeOptions9 = lobbyModificationAddAttributeOptions10;
				lobbyModificationAddAttributeOptions5 = (LobbyModificationAddAttributeOptions)0;
				lobbyModificationAddAttributeOptions7 = (LobbyModificationAddAttributeOptions)0;
				lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
				attributeData = (AttributeData?)(object)0;
				num = unchecked((nint)null);
				onLobbyCallback = (OnLobbyCallback)72;
				handle2 = null;
				eOSLobbyManager = this;
				lobby = lobbyUpdates;
				productUserId = (ProductUserId)num2;
				if (!flag16)
				{
					System.__Canon _Canon2 = ((List<System.__Canon>)(object)lobbyUpdates.Attributes)[num2];
					bool flag17 = _Canon2 == null;
					updateLobbyOptions = (UpdateLobbyOptions)0;
					handle = null;
					lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
					options = (LobbyModificationSetPermissionLevelOptions)0;
					options2 = (LobbyModificationAddAttributeOptions)0;
					lobbyModificationAddAttributeOptions3 = (LobbyModificationAddAttributeOptions)0;
					lobbyModificationAddAttributeOptions9 = lobbyModificationAddAttributeOptions10;
					lobbyModificationAddAttributeOptions5 = (LobbyModificationAddAttributeOptions)0;
					lobbyModificationAddAttributeOptions7 = (LobbyModificationAddAttributeOptions)0;
					lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
					attributeData = (AttributeData?)(object)0;
					num = unchecked((nint)null);
					onLobbyCallback = null;
					handle2 = (Handle)num2;
					eOSLobbyManager = this;
					lobby = lobbyUpdates;
					productUserId = (ProductUserId)num2;
					if (!flag17)
					{
						bool flag18 = (object)outLobbyModificationHandle == null;
						updateLobbyOptions = (UpdateLobbyOptions)0;
						handle = null;
						lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
						options = (LobbyModificationSetPermissionLevelOptions)0;
						options2 = (LobbyModificationAddAttributeOptions)0;
						lobbyModificationAddAttributeOptions3 = (LobbyModificationAddAttributeOptions)0;
						lobbyModificationAddAttributeOptions9 = lobbyModificationAddAttributeOptions10;
						lobbyModificationAddAttributeOptions5 = (LobbyModificationAddAttributeOptions)0;
						lobbyModificationAddAttributeOptions7 = (LobbyModificationAddAttributeOptions)0;
						lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
						attributeData = (AttributeData?)(object)0;
						num = unchecked((nint)null);
						onLobbyCallback = null;
						handle2 = (Handle)num2;
						eOSLobbyManager = this;
						lobby = lobbyUpdates;
						productUserId = (ProductUserId)num2;
						if (!flag18)
						{
							result5 = outLobbyModificationHandle.AddAttribute(ref options2);
							bool flag19 = result5 == Result.Success;
							object obj10 = !flag19;
							if (obj10 != null)
							{
								goto IL_148a;
							}
							attributes = (List<System.__Canon>)(object)lobbyUpdates.Attributes;
							productUserId = (ProductUserId)(num2 + 1);
							bool flag20 = lobbyUpdates.Attributes == null;
							object obj11 = !flag20;
							updateLobbyOptions = (UpdateLobbyOptions)0;
							handle = null;
							lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
							options = (LobbyModificationSetPermissionLevelOptions)0;
							options2 = (LobbyModificationAddAttributeOptions)0;
							lobbyModificationAddAttributeOptions3 = (LobbyModificationAddAttributeOptions)0;
							lobbyModificationAddAttributeOptions9 = lobbyModificationAddAttributeOptions10;
							lobbyModificationAddAttributeOptions5 = (LobbyModificationAddAttributeOptions)0;
							lobbyModificationAddAttributeOptions7 = (LobbyModificationAddAttributeOptions)0;
							lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
							attributeData = (AttributeData?)(object)0;
							num = unchecked((nint)null);
							onLobbyCallback = null;
							handle2 = (Handle)(&options2);
							eOSLobbyManager = this;
							lobby = lobbyUpdates;
							options2 = (LobbyModificationAddAttributeOptions)0;
							lobbyModificationAddAttributeOptions2 = (LobbyModificationAddAttributeOptions)0;
							lobbyModificationAddAttributeOptions9 = lobbyModificationAddAttributeOptions10;
							lobbyModificationAddAttributeOptions4 = (LobbyModificationAddAttributeOptions)0;
							lobbyModificationAddAttributeOptions6 = (LobbyModificationAddAttributeOptions)0;
							lobbyModificationAddAttributeOptions8 = (LobbyModificationAddAttributeOptions)0;
							attributeData = (AttributeData?)(object)0;
							onLobbyCallback3 = null;
							handle4 = (Handle)(&options2);
							num2 = (int)productUserId;
							if (obj11 != null)
							{
								continue;
							}
						}
					}
				}
			}
			goto IL_12de;
		}
		goto IL_12ec;
		IL_1a04:
		IntPtr invoke_impl2 = ((Delegate)ModififyLobbyCompleted).invoke_impl;
		// not recovered: Indirect jump: v696 @ X3_v8 (System.IntPtr) (should have been resolved before IL gen)
		goto IL_1a1b;
		IL_1a1b:
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj12 = 0;
		object obj13 = obj12;
		// not recovered: Unmanaged memory load: [v325 @ X0_v58+98]
		object obj14 = 0;
		// not recovered: Unmanaged memory load: [v390 @ X8_v46+10]
		bool flag21 = (nint)0 == 0;
		updateLobbyOptions = (UpdateLobbyOptions)0;
		handle = null;
		lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
		options = (LobbyModificationSetPermissionLevelOptions)0;
		options2 = (LobbyModificationAddAttributeOptions)0;
		lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
		options3 = (LobbyModificationSetMaxMembersOptions)0;
		options4 = (LobbyModificationSetBucketIdOptions)0;
		lobbyModificationSetBucketIdOptions = (LobbyModificationSetBucketIdOptions)0;
		outLobbyModificationHandle = null;
		options5 = (UpdateLobbyModificationOptions)0;
		onLobbyCallback = ModififyLobbyCompleted;
		handle2 = null;
		eOSLobbyManager = this;
		lobby = lobbyUpdates;
		// not recovered: Unmanaged memory load: [v390 @ X8_v46+10]
		productUserId = (ProductUserId)0;
		if (!flag21)
		{
			// not recovered: Unmanaged memory load: [v390 @ X8_v46+10]
			if (!((ProductUserId)0).IsValid())
			{
				// not recovered: Unmanaged memory load: [3CE2CB0]
				object message2 = 0;
				Debug.LogError(message2);
				if (ModififyLobbyCompleted != null)
				{
					IntPtr method_code = ((Delegate)ModififyLobbyCompleted).method_code;
					IntPtr method = ((Delegate)ModififyLobbyCompleted).method;
					object obj = 34;
					goto IL_1a04;
				}
				return;
			}
			Lobby currentLobby3 = CurrentLobby;
			bool flag22 = CurrentLobby == null;
			updateLobbyOptions = (UpdateLobbyOptions)0;
			handle = null;
			lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
			options = (LobbyModificationSetPermissionLevelOptions)0;
			options2 = (LobbyModificationAddAttributeOptions)0;
			lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
			options3 = (LobbyModificationSetMaxMembersOptions)0;
			options4 = (LobbyModificationSetBucketIdOptions)0;
			lobbyModificationSetBucketIdOptions = (LobbyModificationSetBucketIdOptions)0;
			outLobbyModificationHandle = null;
			options5 = (UpdateLobbyModificationOptions)0;
			onLobbyCallback = ModififyLobbyCompleted;
			handle2 = null;
			eOSLobbyManager = this;
			lobby = lobbyUpdates;
			// not recovered: Unmanaged memory load: [v390 @ X8_v46+10]
			productUserId = (ProductUserId)0;
			if (!flag22)
			{
				handle2 = currentLobby3.LobbyOwner;
				// not recovered: Unmanaged memory load: [v390 @ X8_v46+10]
				if (!((Handle)0 == currentLobby3.LobbyOwner))
				{
					// not recovered: Unmanaged memory load: [3CE2C88]
					object message3 = 0;
					Debug.LogError(message3);
					if (ModififyLobbyCompleted != null)
					{
						IntPtr method_code = ((Delegate)ModififyLobbyCompleted).method_code;
						IntPtr method = ((Delegate)ModififyLobbyCompleted).method;
						object obj = 9000;
						goto IL_1a04;
					}
					return;
				}
				Lobby currentLobby4 = CurrentLobby;
				bool flag23 = CurrentLobby == null;
				updateLobbyOptions = (UpdateLobbyOptions)0;
				handle = null;
				lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
				options = (LobbyModificationSetPermissionLevelOptions)0;
				options2 = (LobbyModificationAddAttributeOptions)0;
				lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
				options3 = (LobbyModificationSetMaxMembersOptions)0;
				options4 = (LobbyModificationSetBucketIdOptions)0;
				lobbyModificationSetBucketIdOptions = (LobbyModificationSetBucketIdOptions)0;
				outLobbyModificationHandle = null;
				options5 = (UpdateLobbyModificationOptions)0;
				onLobbyCallback = null;
				eOSLobbyManager = this;
				lobby = lobbyUpdates;
				// not recovered: Unmanaged memory load: [v390 @ X8_v46+10]
				productUserId = (ProductUserId)0;
				if (!flag23)
				{
					Utf8String utf8String = currentLobby4.Id;
					object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options5, 8));
					// not recovered: Method not found @1833880
					// not recovered: Method not found @1833880
					EOSManager.EOSSingleton instance3 = EOSManager.Instance;
					bool flag24 = instance3 == null;
					updateLobbyOptions = (UpdateLobbyOptions)0;
					handle = null;
					lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
					options = (LobbyModificationSetPermissionLevelOptions)0;
					options2 = (LobbyModificationAddAttributeOptions)0;
					lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
					options3 = (LobbyModificationSetMaxMembersOptions)0;
					options4 = (LobbyModificationSetBucketIdOptions)0;
					lobbyModificationSetBucketIdOptions = (LobbyModificationSetBucketIdOptions)0;
					outLobbyModificationHandle = null;
					// not recovered: Unmanaged memory load: [v390 @ X8_v46+10]
					options5 = (UpdateLobbyModificationOptions)0;
					onLobbyCallback = null;
					// not recovered: Unmanaged memory load: [v390 @ X8_v46+10]
					handle2 = (Handle)0;
					eOSLobbyManager = this;
					lobby = lobbyUpdates;
					// not recovered: Unmanaged memory load: [v390 @ X8_v46+10]
					productUserId = (ProductUserId)0;
					if (!flag24)
					{
						LobbyInterface eOSLobbyInterface2 = instance3.GetEOSLobbyInterface();
						bool flag25 = (object)eOSLobbyInterface2 == null;
						updateLobbyOptions = (UpdateLobbyOptions)0;
						handle = null;
						lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
						options = (LobbyModificationSetPermissionLevelOptions)0;
						options2 = (LobbyModificationAddAttributeOptions)0;
						lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
						options3 = (LobbyModificationSetMaxMembersOptions)0;
						options4 = (LobbyModificationSetBucketIdOptions)0;
						lobbyModificationSetBucketIdOptions = (LobbyModificationSetBucketIdOptions)0;
						outLobbyModificationHandle = null;
						// not recovered: Unmanaged memory load: [v390 @ X8_v46+10]
						options5 = (UpdateLobbyModificationOptions)0;
						onLobbyCallback = null;
						handle2 = null;
						eOSLobbyManager = this;
						lobby = lobbyUpdates;
						// not recovered: Unmanaged memory load: [v390 @ X8_v46+10]
						productUserId = (ProductUserId)0;
						if (!flag25)
						{
							Result result6 = eOSLobbyInterface2.UpdateLobbyModification(ref options5, out outLobbyModificationHandle);
							if (result6 != Result.Success)
							{
								// not recovered: Unmanaged memory load: [3CD4F58]
								object obj16 = 0;
								// not recovered: Unknown call target operand: "SzArrayNew"
								// not recovered: Unmanaged memory load: [3CD87B0]
								object obj17 = 0;
								// not recovered: Method not found @1833988
								EOSLobbyManager eOSLobbyManager4 = default;
								bool flag26 = eOSLobbyManager4 == null;
								updateLobbyOptions = (UpdateLobbyOptions)0;
								handle = null;
								lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
								options = (LobbyModificationSetPermissionLevelOptions)0;
								options2 = (LobbyModificationAddAttributeOptions)0;
								lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
								options3 = (LobbyModificationSetMaxMembersOptions)0;
								options4 = (LobbyModificationSetBucketIdOptions)0;
								lobbyModificationSetBucketIdOptions = (LobbyModificationSetBucketIdOptions)0;
								attributeData = (AttributeData?)(object)result6;
								num = unchecked((nint)null);
								onLobbyCallback = (OnLobbyCallback)(&outLobbyModificationHandle);
								handle2 = (Handle)(&attributeData);
								eOSLobbyManager = eOSLobbyManager4;
								lobby = lobbyUpdates;
								if (!flag26)
								{
									object obj18 = default;
									bool flag27 = obj18 == null;
									Handle handle5 = (Handle)(&attributeData);
									IndexOutOfRangeException ex = default;
									Handle handle6;
									if (!flag27)
									{
										nint num3 = (nint)eOSLobbyManager4;
										// not recovered: Unmanaged memory load: [v944 @ X8_v108 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.EOSLobbyManager>)+40]
										handle5 = (Handle)0;
										// not recovered: Method not found @1833984
										bool flag28 = ex == null;
										// not recovered: Unmanaged memory load: [v944 @ X8_v108 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.EOSLobbyManager>)+40]
										handle6 = (Handle)0;
										if (flag28)
										{
											goto IL_193e;
										}
									}
									if (eOSLobbyManager4.ActiveJoin != null)
									{
										object obj19 = eOSLobbyManager4 + 32;
										obj19 = obj18;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [3CE2C90]
										format = 0;
										lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
										num = unchecked((nint)null);
										args = eOSLobbyManager4;
										result2 = result6;
										goto IL_1a38;
									}
									ex = new IndexOutOfRangeException();
									handle6 = handle5;
									goto IL_193e;
								}
							}
							else
							{
								bool flag29 = lobbyUpdates == null;
								updateLobbyOptions = (UpdateLobbyOptions)0;
								handle = null;
								lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
								options = (LobbyModificationSetPermissionLevelOptions)0;
								options2 = (LobbyModificationAddAttributeOptions)0;
								lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
								options3 = (LobbyModificationSetMaxMembersOptions)0;
								options4 = (LobbyModificationSetBucketIdOptions)0;
								lobbyModificationSetBucketIdOptions = (LobbyModificationSetBucketIdOptions)0;
								num = unchecked((nint)null);
								// not recovered: Unmanaged memory load: [v390 @ X8_v46+10]
								options5 = (UpdateLobbyModificationOptions)0;
								onLobbyCallback = (OnLobbyCallback)(&outLobbyModificationHandle);
								handle2 = (Handle)(&options5);
								eOSLobbyManager = this;
								lobby = lobbyUpdates;
								// not recovered: Unmanaged memory load: [v390 @ X8_v46+10]
								productUserId = (ProductUserId)0;
								if (!flag29)
								{
									Lobby currentLobby5 = CurrentLobby;
									bool flag30 = CurrentLobby == null;
									updateLobbyOptions = (UpdateLobbyOptions)0;
									handle = null;
									lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
									options = (LobbyModificationSetPermissionLevelOptions)0;
									options2 = (LobbyModificationAddAttributeOptions)0;
									lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
									options3 = (LobbyModificationSetMaxMembersOptions)0;
									options4 = (LobbyModificationSetBucketIdOptions)0;
									lobbyModificationSetBucketIdOptions = (LobbyModificationSetBucketIdOptions)0;
									num = unchecked((nint)null);
									// not recovered: Unmanaged memory load: [v390 @ X8_v46+10]
									options5 = (UpdateLobbyModificationOptions)0;
									onLobbyCallback = (OnLobbyCallback)(&outLobbyModificationHandle);
									handle2 = (Handle)(&options5);
									eOSLobbyManager = this;
									lobby = lobbyUpdates;
									// not recovered: Unmanaged memory load: [v390 @ X8_v46+10]
									productUserId = (ProductUserId)0;
									if (!flag30)
									{
										bool flag31 = string.Equals(lobbyUpdates.BucketId, currentLobby5.BucketId);
										bool flag32 = !flag31;
										object obj20 = !flag32;
										options4 = (LobbyModificationSetBucketIdOptions)0;
										lobbyModificationSetBucketIdOptions = (LobbyModificationSetBucketIdOptions)0;
										onLobbyCallback = null;
										handle2 = (Handle)(object)currentLobby5.BucketId;
										if (obj20 != null)
										{
											goto IL_0ba0;
										}
										Utf8String utf8String2 = lobbyUpdates.BucketId;
										// not recovered: Method not found @1833880
										bool flag33 = 0 == 0;
										updateLobbyOptions = (UpdateLobbyOptions)0;
										handle = null;
										lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
										options = (LobbyModificationSetPermissionLevelOptions)0;
										options2 = (LobbyModificationAddAttributeOptions)0;
										lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
										options3 = (LobbyModificationSetMaxMembersOptions)0;
										options4 = lobbyModificationSetBucketIdOptions;
										num = unchecked((nint)null);
										onLobbyCallback = null;
										handle2 = (Handle)(object)utf8String2;
										eOSLobbyManager = this;
										lobby = lobbyUpdates;
										// not recovered: Unmanaged memory load: [v390 @ X8_v46+10]
										productUserId = (ProductUserId)0;
										if (!flag33)
										{
											Result result7 = ((LobbyModification)null).SetBucketId(ref options4);
											bool flag34 = result7 == Result.Success;
											options4 = lobbyModificationSetBucketIdOptions;
											onLobbyCallback = null;
											handle2 = (Handle)(&options4);
											if (flag34)
											{
												goto IL_0ba0;
											}
											// not recovered: Unmanaged memory load: [3CD4F58]
											object obj21 = 0;
											// not recovered: Unknown call target operand: "SzArrayNew"
											// not recovered: Unmanaged memory load: [3CD87B0]
											object obj22 = 0;
											// not recovered: Method not found @1833988
											EOSLobbyManager eOSLobbyManager5 = default;
											bool flag35 = eOSLobbyManager5 == null;
											updateLobbyOptions = (UpdateLobbyOptions)0;
											handle = null;
											lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
											options = (LobbyModificationSetPermissionLevelOptions)0;
											options2 = (LobbyModificationAddAttributeOptions)0;
											lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
											options3 = (LobbyModificationSetMaxMembersOptions)0;
											attributeData = (AttributeData?)(object)result7;
											num = unchecked((nint)null);
											onLobbyCallback = null;
											handle2 = (Handle)(&attributeData);
											eOSLobbyManager = eOSLobbyManager5;
											lobby = lobbyUpdates;
											if (!flag35)
											{
												// not recovered: Method not found @15D4A90
												// not recovered: Method not found @15D4AC4
												// not recovered: Unmanaged memory load: [3CE2CA8]
												format = 0;
												lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
												num = unchecked((nint)null);
												args = eOSLobbyManager5;
												result2 = result7;
												goto IL_1a38;
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_12de;
		IL_1a38:
		Debug.LogErrorFormat((string)format, (object[])(object)args);
		if (ModififyLobbyCompleted != null)
		{
			IntPtr invoke_impl = ((Delegate)ModififyLobbyCompleted).invoke_impl;
			IntPtr method_code2 = ((Delegate)ModififyLobbyCompleted).method_code;
			Result result4 = result2;
			goto IL_1b19;
		}
		return;
		IL_193e:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_12ec:
		currentLobby2 = eOSLobbyManager.CurrentLobby;
		if (eOSLobbyManager.CurrentLobby != null)
		{
			obj6 = lobby.LobbyPermissionLevel - currentLobby2.LobbyPermissionLevel;
			bool flag13 = lobby.LobbyPermissionLevel == currentLobby2.LobbyPermissionLevel;
			onLobbyCallback2 = onLobbyCallback;
			handle3 = handle2;
			if (flag13)
			{
				goto IL_166e;
			}
			bool flag36 = (object)outLobbyModificationHandle == null;
			options = (LobbyModificationSetPermissionLevelOptions)lobby.LobbyPermissionLevel;
			if (!flag36)
			{
				Result result8 = outLobbyModificationHandle.SetPermissionLevel(ref options);
				if (result8 != Result.Success)
				{
					// not recovered: Unmanaged memory load: [3CD4F58]
					object obj23 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					// not recovered: Unmanaged memory load: [3CD87B0]
					object obj24 = 0;
					// not recovered: Method not found @1833988
					EOSLobbyManager eOSLobbyManager6 = default;
					bool flag37 = eOSLobbyManager6 == null;
					options = (LobbyModificationSetPermissionLevelOptions)lobby.LobbyPermissionLevel;
					attributeData = (AttributeData?)(object)result8;
					onLobbyCallback = null;
					handle2 = (Handle)(&attributeData);
					eOSLobbyManager = eOSLobbyManager6;
					if (!flag37)
					{
						// not recovered: Method not found @15D4A90
						// not recovered: Method not found @15D4AC4
						// not recovered: Unmanaged memory load: [3CE2C78]
						format = 0;
						args = eOSLobbyManager6;
						result2 = result8;
						goto IL_1a38;
					}
				}
				else
				{
					currentLobby2 = eOSLobbyManager.CurrentLobby;
					bool flag38 = eOSLobbyManager.CurrentLobby == null;
					options = (LobbyModificationSetPermissionLevelOptions)lobby.LobbyPermissionLevel;
					onLobbyCallback = null;
					handle2 = (Handle)(&options);
					options = (LobbyModificationSetPermissionLevelOptions)lobby.LobbyPermissionLevel;
					onLobbyCallback2 = null;
					handle3 = (Handle)(&options);
					if (!flag38)
					{
						goto IL_166e;
					}
				}
			}
		}
		goto IL_12de;
		IL_12de:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_12ec;
		IL_148a:
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj25 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [3CD87B0]
		object obj26 = 0;
		// not recovered: Method not found @1833988
		EOSLobbyManager eOSLobbyManager7 = default;
		bool flag39 = eOSLobbyManager7 == null;
		updateLobbyOptions = (UpdateLobbyOptions)0;
		handle = null;
		lobbyModificationSetInvitesAllowedOptions = (LobbyModificationSetInvitesAllowedOptions)0;
		options = (LobbyModificationSetPermissionLevelOptions)0;
		options2 = (LobbyModificationAddAttributeOptions)0;
		lobbyModificationAddAttributeOptions3 = (LobbyModificationAddAttributeOptions)0;
		lobbyModificationAddAttributeOptions5 = (LobbyModificationAddAttributeOptions)0;
		lobbyModificationAddAttributeOptions7 = (LobbyModificationAddAttributeOptions)0;
		lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
		attributeData = (AttributeData?)(object)result5;
		num = unchecked((nint)null);
		onLobbyCallback = null;
		handle2 = (Handle)(&attributeData);
		eOSLobbyManager = eOSLobbyManager7;
		lobby = lobbyUpdates;
		if (flag39)
		{
			goto IL_12de;
		}
		// not recovered: Method not found @15D4A90
		// not recovered: Method not found @15D4AC4
		// not recovered: Unmanaged memory load: [3CE2CA0]
		object format3 = 0;
		Debug.LogErrorFormat((string)format3, (object[])(object)eOSLobbyManager7);
		if (ModififyLobbyCompleted != null)
		{
			IntPtr invoke_impl = ((Delegate)ModififyLobbyCompleted).invoke_impl;
			IntPtr method_code2 = ((Delegate)ModififyLobbyCompleted).method_code;
			lobbyModificationAddAttributeOptions3 = (LobbyModificationAddAttributeOptions)0;
			lobbyModificationAddAttributeOptions5 = (LobbyModificationAddAttributeOptions)0;
			lobbyModificationAddAttributeOptions7 = (LobbyModificationAddAttributeOptions)0;
			lobbyModificationAddAttributeOptions = (LobbyModificationAddAttributeOptions)0;
			num = unchecked((nint)null);
			Result result4 = result5;
			goto IL_1b19;
		}
		return;
		IL_1b19:
		// not recovered: Indirect call: v654 @ X8_v4 (System.IntPtr) (should have been resolved before IL gen)
	}

	[Token(Token = "0x6000110")]
	[Address(RVA = "0x1BF5F44", Offset = "0x1BF1F44", Length = "0x380")]
	public unsafe void LeaveLobby(OnLobbyCallback LeaveLobbyCompleted)
	{
		Lobby currentLobby = CurrentLobby;
		IndexOutOfRangeException ex = default;
		if (CurrentLobby != null)
		{
			bool flag = string.IsNullOrEmpty(currentLobby.Id);
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj == null)
			{
				EOSManager.EOSSingleton instance = EOSManager.Instance;
				bool flag3 = instance == null;
				object[] array = null;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CD8890]
					object obj2 = 0;
					object obj3 = obj2;
					// not recovered: Unmanaged memory load: [v292 @ X0_v24+98]
					object obj4 = 0;
					// not recovered: Unmanaged memory load: [v66 @ X8_v16+10]
					bool flag4 = (nint)0 == 0;
					array = null;
					if (!flag4)
					{
						// not recovered: Unmanaged memory load: [v66 @ X8_v16+10]
						if (!((ProductUserId)0).IsValid())
						{
							goto IL_03d1;
						}
						UnsubscribeFromRTCEvents();
						Lobby currentLobby2 = CurrentLobby;
						bool flag5 = CurrentLobby == null;
						array = null;
						if (!flag5)
						{
							Utf8String utf8String = currentLobby2.Id;
							LeaveLobbyOptions options = default;
							object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 8));
							// not recovered: Method not found @1833880
							EOSManager.EOSSingleton instance2 = EOSManager.Instance;
							bool flag6 = instance2 == null;
							array = (object[])(object)utf8String;
							if (!flag6)
							{
								object obj6 = obj2;
								// not recovered: Unmanaged memory load: [v333 @ X0_v38+98]
								object obj7 = 0;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CD4F58]
								object obj8 = 0;
								// not recovered: Unknown call target operand: "SzArrayNew"
								object[] array2 = default;
								bool flag7 = array2 == null;
								array = (object[])2;
								if (!flag7)
								{
									bool flag8 = (object)utf8String == null;
									object[] array3 = (object[])2;
									if (!flag8)
									{
										nint num = (nint)array2;
										// not recovered: Unmanaged memory load: [v302 @ X8_v40 (Il2CppClass<System.Object[]>)+40]
										array3 = (object[])0;
										// not recovered: Method not found @1833984
										bool flag9 = ex == null;
										// not recovered: Unmanaged memory load: [v302 @ X8_v40 (Il2CppClass<System.Object[]>)+40]
										array = (object[])0;
										if (flag9)
										{
											goto IL_045a;
										}
									}
									bool flag10 = array2.Length == 0;
									array = array3;
									if (!flag10)
									{
										object obj9 = array2 + 32;
										obj9 = utf8String;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [3CE2448]
										object obj10 = 0;
										nint num2 = (nint)obj10;
										// not recovered: Method not found @1F2BC64
										object obj11 = default;
										bool flag11 = obj11 == null;
										object[] array4 = (object[])3;
										if (!flag11)
										{
											nint num3 = (nint)array2;
											// not recovered: Unmanaged memory load: [v303 @ X8_v39 (Il2CppClass<System.Object[]>)+40]
											array4 = (object[])0;
											// not recovered: Method not found @1833984
											bool flag12 = ex == null;
											// not recovered: Unmanaged memory load: [v303 @ X8_v39 (Il2CppClass<System.Object[]>)+40]
											array = (object[])0;
											if (flag12)
											{
												goto IL_045a;
											}
										}
										object obj12 = array2.Length & 0xFFFFFFFEL;
										bool flag13 = obj12 == null;
										array = array4;
										if (!flag13)
										{
											object obj13 = array2 + 40;
											obj13 = obj11;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [3CE2488]
											object format = 0;
											Debug.LogFormat((string)format, array2);
											EOSManager.EOSSingleton instance3 = EOSManager.Instance;
											bool flag14 = instance3 == null;
											num2 = unchecked((nint)null);
											array = array2;
											if (!flag14)
											{
												LobbyInterface eOSLobbyInterface = instance3.GetEOSLobbyInterface();
												// not recovered: Unmanaged memory load: [3CD8908]
												object obj14 = 0;
												object obj15 = default;
												OnLeaveLobbyCallback completionDelegate = new OnLeaveLobbyCallback(this, (IntPtr)obj15);
												// not recovered: Unmanaged memory load: [3CE2478]
												obj15 = 0;
												bool flag15 = (object)eOSLobbyInterface == null;
												num2 = (nint)obj15;
												array = (object[])(object)this;
												if (!flag15)
												{
													eOSLobbyInterface.LeaveLobby(ref options, LeaveLobbyCompleted, completionDelegate);
													return;
												}
											}
											goto IL_043e;
										}
									}
									goto IL_044c;
								}
							}
						}
					}
				}
				goto IL_043e;
			}
		}
		goto IL_03d1;
		IL_03d1:
		// not recovered: Unmanaged memory load: [3CE2480]
		object message = 0;
		Debug.LogWarning(message);
		if (LeaveLobbyCompleted != null)
		{
			IntPtr method_code = ((Delegate)LeaveLobbyCompleted).method_code;
			IntPtr method = ((Delegate)LeaveLobbyCompleted).method;
			IntPtr invoke_impl = ((Delegate)LeaveLobbyCompleted).invoke_impl;
			// not recovered: Indirect jump: v102 @ X3_v2 (System.IntPtr) (should have been resolved before IL gen)
		}
		return;
		IL_045a:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_044c:
		ex = new IndexOutOfRangeException();
		goto IL_045a;
		IL_043e:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_044c;
	}

	[Token(Token = "0x6000111")]
	[Address(RVA = "0x1C04284", Offset = "0x1C00284", Length = "0x258")]
	public unsafe void SendInvite(ProductUserId targetUserId)
	{
		object message;
		if (targetUserId.IsValid())
		{
			Lobby currentLobby = CurrentLobby;
			if (!string.IsNullOrEmpty(currentLobby.Id))
			{
				Lobby currentLobby2 = CurrentLobby;
				Utf8String utf8String = currentLobby2.Id;
				// not recovered: Method not found @1833880
				EOSManager.EOSSingleton instance = EOSManager.Instance;
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v215 @ X0_v25+98]
				object obj3 = 0;
				SendInviteOptions sendInviteOptions = default;
				object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sendInviteOptions, 8));
				// not recovered: Method not found @1833880
				object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref sendInviteOptions, 16));
				// not recovered: Method not found @1833880
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				LobbyInterface eOSLobbyInterface = instance2.GetEOSLobbyInterface();
				// not recovered: Unmanaged memory load: [3CE2CC0]
				object obj6 = 0;
				object obj7 = default;
				OnSendInviteCallback completionDelegate = new OnSendInviteCallback(this, (IntPtr)obj7);
				// not recovered: Unmanaged memory load: [3CE2CB8]
				obj7 = 0;
				SendInviteOptions options = default;
				eOSLobbyInterface.SendInvite(ref options, null, completionDelegate);
				return;
			}
			// not recovered: Unmanaged memory load: [3CE2CC8]
			message = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE2CD0]
			message = 0;
		}
		Debug.LogWarning(message);
	}

	[Token(Token = "0x6000112")]
	[Address(RVA = "0x1BF5004", Offset = "0x1BF1004", Length = "0x480")]
	public unsafe void SetMemberAttribute(LobbyAttribute memberAttribute)
	{
		Lobby currentLobby = CurrentLobby;
		bool flag = CurrentLobby == null;
		LobbyModificationAddMemberAttributeOptions lobbyModificationAddMemberAttributeOptions = (LobbyModificationAddMemberAttributeOptions)0;
		object obj = memberAttribute;
		object format;
		object[] args;
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			if (string.IsNullOrEmpty(currentLobby.Id))
			{
				// not recovered: Unmanaged memory load: [3CE2418]
				object message = 0;
				Debug.LogError(message);
				return;
			}
			Lobby currentLobby2 = CurrentLobby;
			bool flag2 = CurrentLobby == null;
			lobbyModificationAddMemberAttributeOptions = (LobbyModificationAddMemberAttributeOptions)0;
			obj = null;
			if (!flag2)
			{
				Utf8String utf8String = currentLobby2.Id;
				object obj3 = default;
				object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 8));
				// not recovered: Method not found @1833880
				EOSManager.EOSSingleton instance = EOSManager.Instance;
				bool flag3 = instance == null;
				lobbyModificationAddMemberAttributeOptions = (LobbyModificationAddMemberAttributeOptions)0;
				obj = utf8String;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CD8890]
					object obj4 = 0;
					object obj5 = obj4;
					// not recovered: Unmanaged memory load: [v410 @ X0_v23+98]
					object obj6 = 0;
					// not recovered: Method not found @1833880
					EOSManager.EOSSingleton instance2 = EOSManager.Instance;
					bool flag4 = instance2 == null;
					// not recovered: Unmanaged memory load: [v169 @ X8_v15+10]
					lobbyModificationAddMemberAttributeOptions = (LobbyModificationAddMemberAttributeOptions)0;
					// not recovered: Unmanaged memory load: [v169 @ X8_v15+10]
					obj = 0;
					if (!flag4)
					{
						LobbyInterface eOSLobbyInterface = instance2.GetEOSLobbyInterface();
						bool flag5 = (object)eOSLobbyInterface == null;
						// not recovered: Unmanaged memory load: [v169 @ X8_v15+10]
						lobbyModificationAddMemberAttributeOptions = (LobbyModificationAddMemberAttributeOptions)0;
						obj = null;
						if (!flag5)
						{
							UpdateLobbyModificationOptions options = default;
							AttributeData? attributeData = default;
							if (eOSLobbyInterface.UpdateLobbyModification(ref options, out var outLobbyModificationHandle) != Result.Success)
							{
								// not recovered: Unmanaged memory load: [3CD4F58]
								object obj7 = 0;
								// not recovered: Unknown call target operand: "SzArrayNew"
								// not recovered: Unmanaged memory load: [3CD87B0]
								object obj8 = 0;
								// not recovered: Method not found @1833988
								object[] array = default;
								bool flag6 = array == null;
								object obj9 = 0;
								nint num = (nint)(&outLobbyModificationHandle);
								// not recovered: Unmanaged memory load: [v169 @ X8_v15+10]
								lobbyModificationAddMemberAttributeOptions = (LobbyModificationAddMemberAttributeOptions)0;
								obj = (object)(&attributeData);
								if (!flag6)
								{
									object obj10 = default;
									bool flag7 = obj10 == null;
									object obj11 = (object)(&attributeData);
									if (!flag7)
									{
										nint num2 = (nint)array;
										// not recovered: Unmanaged memory load: [v276 @ X8_v48 (Il2CppClass<System.Object[]>)+40]
										obj11 = 0;
										// not recovered: Method not found @1833984
										bool flag8 = ex == null;
										obj9 = 0;
										num = (nint)(&outLobbyModificationHandle);
										// not recovered: Unmanaged memory load: [v169 @ X8_v15+10]
										lobbyModificationAddMemberAttributeOptions = (LobbyModificationAddMemberAttributeOptions)0;
										// not recovered: Unmanaged memory load: [v276 @ X8_v48 (Il2CppClass<System.Object[]>)+40]
										obj = 0;
										if (flag8)
										{
											goto IL_0703;
										}
									}
									bool flag9 = array.Length == 0;
									obj9 = 0;
									num = (nint)(&outLobbyModificationHandle);
									// not recovered: Unmanaged memory load: [v169 @ X8_v15+10]
									lobbyModificationAddMemberAttributeOptions = (LobbyModificationAddMemberAttributeOptions)0;
									obj = obj11;
									if (flag9)
									{
										goto IL_06f5;
									}
									object obj12 = array + 32;
									obj12 = obj10;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [3CE2410]
									format = 0;
									args = array;
									goto IL_0770;
								}
							}
							else
							{
								bool flag10 = memberAttribute == null;
								object obj9 = 0;
								nint num = (nint)(&outLobbyModificationHandle);
								// not recovered: Unmanaged memory load: [v169 @ X8_v15+10]
								lobbyModificationAddMemberAttributeOptions = (LobbyModificationAddMemberAttributeOptions)0;
								obj = (object)(&options);
								if (!flag10)
								{
									AttributeData asAttribute = memberAttribute.AsAttribute;
									object obj13 = default;
									attributeData = (AttributeData)(&obj13);
									// not recovered: Method not found @3AE3D60
									LobbyModificationAddMemberAttributeOptions lobbyModificationAddMemberAttributeOptions2 = default;
									object obj14 = (nint)(&lobbyModificationAddMemberAttributeOptions2) | (nint)8;
									// not recovered: Method not found @1833880
									// not recovered: Method not found @3AE3D60
									bool flag11 = (object)outLobbyModificationHandle == null;
									LobbyModificationAddMemberAttributeOptions lobbyModificationAddMemberAttributeOptions3 = (LobbyModificationAddMemberAttributeOptions)0;
									LobbyModificationAddMemberAttributeOptions lobbyModificationAddMemberAttributeOptions4 = (LobbyModificationAddMemberAttributeOptions)0;
									obj9 = 0;
									num = 80;
									lobbyModificationAddMemberAttributeOptions = (LobbyModificationAddMemberAttributeOptions)0;
									obj = (object)(&lobbyModificationAddMemberAttributeOptions2);
									if (!flag11)
									{
										LobbyModificationAddMemberAttributeOptions options2 = default;
										if (outLobbyModificationHandle.AddMemberAttribute(ref options2) != Result.Success)
										{
											// not recovered: Unmanaged memory load: [3CD4F58]
											object obj15 = 0;
											// not recovered: Unknown call target operand: "SzArrayNew"
											// not recovered: Unmanaged memory load: [3CD87B0]
											object obj16 = 0;
											// not recovered: Method not found @1833988
											object[] array2 = default;
											bool flag12 = array2 == null;
											lobbyModificationAddMemberAttributeOptions3 = (LobbyModificationAddMemberAttributeOptions)0;
											lobbyModificationAddMemberAttributeOptions4 = (LobbyModificationAddMemberAttributeOptions)0;
											obj9 = 0;
											num = unchecked((nint)null);
											lobbyModificationAddMemberAttributeOptions = (LobbyModificationAddMemberAttributeOptions)0;
											LobbyModificationAddMemberAttributeOptions lobbyModificationAddMemberAttributeOptions5 = default;
											obj = (object)(&lobbyModificationAddMemberAttributeOptions5);
											if (!flag12)
											{
												object obj17 = default;
												bool flag13 = obj17 == null;
												object obj18 = (object)(&lobbyModificationAddMemberAttributeOptions5);
												if (!flag13)
												{
													nint num3 = (nint)array2;
													// not recovered: Unmanaged memory load: [v277 @ X8_v36 (Il2CppClass<System.Object[]>)+40]
													obj18 = 0;
													// not recovered: Method not found @1833984
													bool flag14 = ex == null;
													lobbyModificationAddMemberAttributeOptions3 = (LobbyModificationAddMemberAttributeOptions)0;
													lobbyModificationAddMemberAttributeOptions4 = (LobbyModificationAddMemberAttributeOptions)0;
													obj9 = 0;
													num = unchecked((nint)null);
													lobbyModificationAddMemberAttributeOptions = (LobbyModificationAddMemberAttributeOptions)0;
													// not recovered: Unmanaged memory load: [v277 @ X8_v36 (Il2CppClass<System.Object[]>)+40]
													obj = 0;
													if (flag14)
													{
														goto IL_0703;
													}
												}
												bool flag15 = array2.Length == 0;
												lobbyModificationAddMemberAttributeOptions3 = (LobbyModificationAddMemberAttributeOptions)0;
												lobbyModificationAddMemberAttributeOptions4 = (LobbyModificationAddMemberAttributeOptions)0;
												obj9 = 0;
												num = unchecked((nint)null);
												lobbyModificationAddMemberAttributeOptions = (LobbyModificationAddMemberAttributeOptions)0;
												obj = obj18;
												if (flag15)
												{
													goto IL_06f5;
												}
												object obj19 = array2 + 32;
												obj19 = obj17;
												// not recovered: Method not found @1833880
												// not recovered: Unmanaged memory load: [3CE2408]
												format = 0;
												args = array2;
												goto IL_0770;
											}
										}
										else
										{
											// not recovered: Method not found @1833880
											EOSManager.EOSSingleton instance3 = EOSManager.Instance;
											bool flag16 = instance3 == null;
											lobbyModificationAddMemberAttributeOptions3 = (LobbyModificationAddMemberAttributeOptions)0;
											lobbyModificationAddMemberAttributeOptions4 = (LobbyModificationAddMemberAttributeOptions)0;
											obj9 = 0;
											num = unchecked((nint)null);
											lobbyModificationAddMemberAttributeOptions = (LobbyModificationAddMemberAttributeOptions)0;
											obj = outLobbyModificationHandle;
											if (!flag16)
											{
												LobbyInterface eOSLobbyInterface2 = instance3.GetEOSLobbyInterface();
												// not recovered: Unmanaged memory load: [3CD9940]
												object obj20 = 0;
												object obj21 = default;
												OnUpdateLobbyCallback completionDelegate = new OnUpdateLobbyCallback(this, (IntPtr)obj21);
												// not recovered: Unmanaged memory load: [3CE2400]
												obj21 = 0;
												bool flag17 = (object)eOSLobbyInterface2 == null;
												lobbyModificationAddMemberAttributeOptions3 = (LobbyModificationAddMemberAttributeOptions)0;
												lobbyModificationAddMemberAttributeOptions4 = (LobbyModificationAddMemberAttributeOptions)0;
												obj9 = 0;
												num = (nint)obj21;
												lobbyModificationAddMemberAttributeOptions = (LobbyModificationAddMemberAttributeOptions)0;
												obj = this;
												if (!flag17)
												{
													UpdateLobbyOptions options3 = default;
													eOSLobbyInterface2.UpdateLobby(ref options3, null, completionDelegate);
													return;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_06f5;
		IL_06f5:
		ex = new IndexOutOfRangeException();
		goto IL_0703;
		IL_0703:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_0770:
		Debug.LogErrorFormat((string)format, args);
	}

	[Token(Token = "0x6000113")]
	[Address(RVA = "0x1C044DC", Offset = "0x1C004DC", Length = "0x164")]
	private unsafe void OnSendInviteCompleted(ref SendInviteCallbackInfo data)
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
					// not recovered: Unmanaged memory load: [v119 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
					obj4 = 0;
					// not recovered: Method not found @1833984
					bool flag2 = ex == null;
					// not recovered: Unmanaged memory load: [v119 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
					obj6 = 0;
					if (flag2)
					{
						goto IL_01a3;
					}
				}
				if (array.Length != 0)
				{
					object obj7 = array + 32;
					obj7 = obj3;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE2CE0]
					object format = 0;
					Debug.LogErrorFormat((string)format, array);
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
			goto IL_01a3;
		}
		// not recovered: Unmanaged memory load: [3CE2CD8]
		object message = 0;
		Debug.Log(message);
		return;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000114")]
	[Address(RVA = "0x1C04640", Offset = "0x1C00640", Length = "0x280")]
	private unsafe void OnCreateLobbyCompleted(ref CreateLobbyCallbackInfo createLobbyCallbackInfo)
	{
		if (!createLobbyCallbackInfo.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		object obj = createLobbyCallbackInfo.ClientData__BackingField;
		object obj3;
		if (createLobbyCallbackInfo.ClientData__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CE2CE8]
			object obj2 = 0;
			obj3 = ((obj != obj2) ? null : createLobbyCallbackInfo.ClientData__BackingField);
		}
		else
		{
			obj3 = null;
		}
		Lobby lobby;
		IndexOutOfRangeException ex = default;
		Lobby lobby2;
		if (createLobbyCallbackInfo.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj4 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			bool flag = array == null;
			object obj6 = default;
			lobby = (Lobby)(&obj6);
			if (flag)
			{
				goto IL_037d;
			}
			object obj7 = default;
			bool flag2 = obj7 == null;
			lobby = (Lobby)(&obj6);
			if (!flag2)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v243 @ X8_v36 (Il2CppClass<System.Object[]>)+40]
				lobby = (Lobby)0;
				// not recovered: Method not found @1833984
				bool flag3 = ex == null;
				// not recovered: Unmanaged memory load: [v243 @ X8_v36 (Il2CppClass<System.Object[]>)+40]
				lobby2 = (Lobby)0;
				if (flag3)
				{
					goto IL_03a1;
				}
			}
			if (array.Length != 0)
			{
				object obj8 = array + 32;
				obj8 = obj7;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE2CF0]
				object format = 0;
				Debug.LogFormat((string)format, array);
				if (obj3 != null)
				{
					// not recovered: Indirect call: [v63 @ X22_v3 (System.Object)+18] (should have been resolved before IL gen)
				}
				return;
			}
			goto IL_038b;
		}
		// not recovered: Unmanaged memory load: [3CE2CF8]
		object message = 0;
		Debug.Log(message);
		string value = createLobbyCallbackInfo.LobbyId__BackingField;
		bool flag4 = string.IsNullOrEmpty(value);
		bool flag5 = !flag4;
		object obj9 = !flag5;
		if (obj9 == null)
		{
			Lobby currentLobby = CurrentLobby;
			bool flag6 = CurrentLobby == null;
			lobby = null;
			if (flag6)
			{
				goto IL_037d;
			}
			if (~(currentLobby._BeingCreated ? 1u : 0u) == 0)
			{
				string text = createLobbyCallbackInfo.LobbyId__BackingField;
				object obj10 = CurrentLobby + 16;
				obj10 = text;
				// not recovered: Method not found @1833880
				lobby = CurrentLobby;
				ModifyLobby(CurrentLobby, null);
				Lobby currentLobby2 = CurrentLobby;
				if (CurrentLobby == null)
				{
					goto IL_037d;
				}
				if (~(currentLobby2.RTCRoomEnabled ? 1u : 0u) == 0)
				{
					SubscribeToRTCEvents();
				}
			}
		}
		_Dirty = true;
		if (obj3 != null)
		{
			// not recovered: Indirect call: [v63 @ X22_v3 (System.Object)+18] (should have been resolved before IL gen)
		}
		OnCurrentLobbyChanged(LobbyChangeType.Create);
		return;
		IL_037d:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_038b;
		IL_038b:
		ex = new IndexOutOfRangeException();
		lobby2 = lobby;
		goto IL_03a1;
		IL_03a1:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000115")]
	[Address(RVA = "0x1C048C0", Offset = "0x1C008C0", Length = "0xB0")]
	private void OnCurrentLobbyChanged(LobbyChangeType lobbyChangedEvent)
	{
		Lobby currentLobby = CurrentLobby;
		bool flag = string.IsNullOrEmpty(currentLobby.Id);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			AddLocalUserAttributes();
		}
		Lobby currentLobby2 = CurrentLobby;
		// not recovered: Unmanaged memory load: [3CE2D00]
		object obj2 = 0;
		string lobbyId = ((CurrentLobby == null) ? null : currentLobby2.Id);
		LobbyChangeEventArgs e = new LobbyChangeEventArgs(lobbyId, lobbyChangedEvent);
		nint num = (nint)this;
		// not recovered: Unmanaged memory load: [v70 @ X8_v6 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.EOSLobbyManager>)+170]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v70 @ X8_v6 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.EOSLobbyManager>)+178]
		object obj4 = 0;
		// not recovered: Indirect jump: v59 @ X3_v2 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000116")]
	[Address(RVA = "0x1C04AA8", Offset = "0x1C00AA8", Length = "0x204")]
	private unsafe void OnUpdateLobbyCallBack(ref UpdateLobbyCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		object obj = data.ClientData__BackingField;
		OnLobbyCallback onLobbyCallback;
		if (data.ClientData__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CE2CE8]
			object obj2 = 0;
			onLobbyCallback = (OnLobbyCallback)((obj != obj2) ? null : data.ClientData__BackingField);
		}
		else
		{
			onLobbyCallback = null;
		}
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj3 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj4 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			object obj6;
			object obj7 = default;
			IndexOutOfRangeException ex = default;
			object obj8;
			if (array != null)
			{
				object obj5 = default;
				bool flag = obj5 == null;
				obj6 = (object)(&obj7);
				if (!flag)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v218 @ X8_v28 (Il2CppClass<System.Object[]>)+40]
					obj6 = 0;
					// not recovered: Method not found @1833984
					bool flag2 = ex == null;
					// not recovered: Unmanaged memory load: [v218 @ X8_v28 (Il2CppClass<System.Object[]>)+40]
					obj8 = 0;
					if (flag2)
					{
						goto IL_0255;
					}
				}
				if (array.Length != 0)
				{
					object obj9 = array + 32;
					obj9 = obj5;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE2D18]
					object format = 0;
					Debug.LogErrorFormat((string)format, array);
					if (onLobbyCallback != null)
					{
						// not recovered: Indirect call: v108.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
					}
					return;
				}
			}
			else
			{
				NullReferenceException ex2 = new NullReferenceException();
				obj6 = (object)(&obj7);
			}
			ex = new IndexOutOfRangeException();
			obj8 = obj6;
			goto IL_0255;
		}
		// not recovered: Unmanaged memory load: [3CE2D10]
		object message = 0;
		Debug.Log(message);
		string lobbyId = data.LobbyId__BackingField;
		OnLobbyUpdated(lobbyId, onLobbyCallback);
		return;
		IL_0255:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000117")]
	[Address(RVA = "0x1C04CAC", Offset = "0x1C00CAC", Length = "0x168")]
	private unsafe void OnLobbyUpdated(string lobbyId, OnLobbyCallback LobbyUpdateCompleted)
	{
		string text = default;
		bool flag = string.IsNullOrEmpty(text);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		Lobby currentLobby = CurrentLobby;
		bool flag3 = CurrentLobby == null;
		OnLobbyCallback onLobbyCallback = LobbyUpdateCompleted;
		string text2 = null;
		object obj3 = default;
		object obj4 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		if (!flag3)
		{
			if (!(currentLobby.Id == text))
			{
				return;
			}
			bool flag4 = CurrentLobby == null;
			onLobbyCallback = null;
			text2 = text;
			if (!flag4)
			{
				CurrentLobby.InitFromLobbyHandle(text);
				bool flag5 = LobbyUpdateCompleted == null;
				onLobbyCallback = null;
				if (!flag5)
				{
					onLobbyCallback = (OnLobbyCallback)(nint)((Delegate)LobbyUpdateCompleted).method;
					// not recovered: Indirect call: LobbyUpdateCompleted.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
				}
				bool flag6 = LobbyUpdateCallbacks == null;
				text2 = null;
				if (!flag6)
				{
					List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)LobbyUpdateCallbacks).GetEnumerator();
					List<System.__Canon>.Enumerator enumerator2 = default;
					while (enumerator2.MoveNext())
					{
						object obj2 = 0;
					}
					// not recovered: Method not found @277284C
					obj3 = 0;
					obj4 = 0;
					ex = (NullReferenceException)(&enumerator2);
					text2 = null;
					ex2 = (NullReferenceException)(&enumerator2);
					goto IL_017e;
				}
			}
		}
		ex2 = new NullReferenceException();
		goto IL_01b5;
		IL_017e:
		bool flag7 = obj3 == null;
		object obj5 = !flag7;
		if (obj5 == null)
		{
			return;
		}
		goto IL_01b5;
		IL_01b5:
		// not recovered: Method not found @186C100
		object obj6;
		OutOfMemoryException ex3;
		if ((nint)text2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj3 = 1;
			obj6 = obj4;
		}
		else
		{
			bool flag8 = (nint)text2 != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag8)
			{
				goto IL_0307;
			}
			// not recovered: Method not found @3AE3D70
			object obj7 = default;
			obj6 = obj7;
			// not recovered: Method not found @3AE3D80
			obj4 = obj7;
		}
		// not recovered: Method not found @277284C
		bool flag9 = obj6 == null;
		text2 = null;
		ex2 = ex;
		if (flag9)
		{
			goto IL_017e;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		text2 = null;
		ex3 = ex5;
		goto IL_0307;
		IL_0307:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x6000118")]
	[Address(RVA = "0x1C04E14", Offset = "0x1C00E14", Length = "0xBC")]
	private void OnLobbyUpdateReceived(ref LobbyUpdateReceivedCallbackInfo data)
	{
		// not recovered: Unmanaged memory load: [3CE2D20]
		object message = 0;
		Debug.Log(message);
		string lobbyId = data.LobbyId__BackingField;
		OnLobbyUpdated(lobbyId, null);
	}

	[Token(Token = "0x6000119")]
	[Address(RVA = "0x1C04ED0", Offset = "0x1C00ED0", Length = "0x308")]
	public unsafe void DestroyCurrentLobby(ref OnLobbyCallback DestroyCurrentLobbyCompleted)
	{
		Lobby currentLobby = CurrentLobby;
		OnLobbyCallback onLobbyCallback;
		if (string.IsNullOrEmpty(currentLobby.Id))
		{
			// not recovered: Unmanaged memory load: [3CE2D30]
			object message = 0;
			Debug.LogError(message);
			onLobbyCallback = DestroyCurrentLobbyCompleted;
			if (DestroyCurrentLobbyCompleted != null)
			{
				IntPtr method_code = ((Delegate)onLobbyCallback).method_code;
				IntPtr method = ((Delegate)onLobbyCallback).method;
				object obj = 38;
				goto IL_02f1;
			}
			return;
		}
		UnsubscribeFromRTCEvents();
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		goto IL_0308;
		IL_02f1:
		IntPtr invoke_impl = ((Delegate)onLobbyCallback).invoke_impl;
		// not recovered: Indirect jump: v129 @ X3_v2 (System.IntPtr) (should have been resolved before IL gen)
		goto IL_0308;
		IL_0308:
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v77 @ X0_v15+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v93 @ X8_v13+10]
		if (((ProductUserId)0).IsValid())
		{
			Lobby currentLobby2 = CurrentLobby;
			// not recovered: Unmanaged memory load: [v93 @ X8_v13+10]
			if ((Handle)0 == currentLobby2.LobbyOwner)
			{
				// not recovered: Method not found @1833880
				Lobby currentLobby3 = CurrentLobby;
				Utf8String utf8String = currentLobby3.Id;
				DestroyLobbyOptions options = default;
				object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 8));
				// not recovered: Method not found @1833880
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				LobbyInterface eOSLobbyInterface = instance2.GetEOSLobbyInterface();
				// not recovered: Unmanaged memory load: [3CD98D8]
				object obj6 = 0;
				object obj7 = default;
				OnDestroyLobbyCallback completionDelegate = new OnDestroyLobbyCallback(this, (IntPtr)obj7);
				// not recovered: Unmanaged memory load: [3CE2D28]
				obj7 = 0;
				eOSLobbyInterface.DestroyLobby(ref options, DestroyCurrentLobbyCompleted, completionDelegate);
				CurrentLobby.Clear();
				return;
			}
			// not recovered: Unmanaged memory load: [3CE2D40]
			object message2 = 0;
			Debug.LogError(message2);
			onLobbyCallback = DestroyCurrentLobbyCompleted;
			if (DestroyCurrentLobbyCompleted == null)
			{
				return;
			}
			IntPtr method_code = ((Delegate)onLobbyCallback).method_code;
			IntPtr method = ((Delegate)onLobbyCallback).method;
			object obj = 9000;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE2D38]
			object message3 = 0;
			Debug.LogError(message3);
			onLobbyCallback = DestroyCurrentLobbyCompleted;
			if (DestroyCurrentLobbyCompleted == null)
			{
				return;
			}
			IntPtr method_code = ((Delegate)onLobbyCallback).method_code;
			IntPtr method = ((Delegate)onLobbyCallback).method;
			object obj = 34;
		}
		goto IL_02f1;
	}

	[Token(Token = "0x600011A")]
	[Address(RVA = "0x1C051D8", Offset = "0x1C011D8", Length = "0x200")]
	private unsafe void OnDestroyLobbyCompleted(ref DestroyLobbyCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		object obj = data.ClientData__BackingField;
		object obj3;
		if (data.ClientData__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CE2CE8]
			object obj2 = 0;
			obj3 = ((obj != obj2) ? null : data.ClientData__BackingField);
		}
		else
		{
			obj3 = null;
		}
		object obj6;
		IndexOutOfRangeException ex = default;
		object obj9;
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj4 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			bool flag = array == null;
			object obj7 = default;
			obj6 = (object)(&obj7);
			if (!flag)
			{
				object obj8 = default;
				bool flag2 = obj8 == null;
				obj6 = (object)(&obj7);
				if (!flag2)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v224 @ X8_v27 (Il2CppClass<System.Object[]>)+40]
					obj6 = 0;
					// not recovered: Method not found @1833984
					bool flag3 = ex == null;
					// not recovered: Unmanaged memory load: [v224 @ X8_v27 (Il2CppClass<System.Object[]>)+40]
					obj9 = 0;
					if (flag3)
					{
						goto IL_0326;
					}
				}
				if (array.Length != 0)
				{
					object obj10 = array + 32;
					obj10 = obj8;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE2D48]
					object format = 0;
					Debug.LogErrorFormat((string)format, array);
					if (obj3 != null)
					{
						// not recovered: Indirect call: [v64 @ X22_v3 (System.Object)+18] (should have been resolved before IL gen)
					}
					return;
				}
				goto IL_0310;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE2D50]
			object message = 0;
			Debug.Log(message);
			LobbyJoinRequest activeJoin = ActiveJoin;
			bool flag4 = ActiveJoin == null;
			obj6 = 0;
			if (!flag4)
			{
				bool flag5 = string.IsNullOrEmpty(activeJoin.Id);
				bool flag6 = !flag5;
				object obj11 = !flag6;
				if (obj11 == null)
				{
					bool flag7 = ActiveJoin == null;
					obj6 = 0;
					if (flag7)
					{
						goto IL_0302;
					}
					ActiveJoin.Clear();
				}
				if (obj3 != null)
				{
					// not recovered: Unmanaged memory load: [v64 @ X22_v3 (System.Object)+40]
					object obj12 = 0;
					// not recovered: Unmanaged memory load: [v64 @ X22_v3 (System.Object)+28]
					object obj13 = 0;
					// not recovered: Unmanaged memory load: [v64 @ X22_v3 (System.Object)+18]
					object obj14 = 0;
					// not recovered: Indirect jump: v140 @ X3_v1 (should have been resolved before IL gen)
				}
				return;
			}
		}
		goto IL_0302;
		IL_0326:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_0310:
		ex = new IndexOutOfRangeException();
		obj9 = obj6;
		goto IL_0326;
		IL_0302:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0310;
	}

	[Token(Token = "0x600011B")]
	[Address(RVA = "0x1C053D8", Offset = "0x1C013D8", Length = "0x490")]
	public unsafe void EnablePressToTalk(ProductUserId targetUserId, OnLobbyCallback EnablePressToTalkCompleted)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		bool flag = instance == null;
		UpdateSendingVolumeOptions updateSendingVolumeOptions = (UpdateSendingVolumeOptions)0;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		object obj2 = default;
		object obj = obj2;
		List<System.__Canon>.Enumerator enumerator2 = (List<System.__Canon>.Enumerator)0;
		ProductUserId productUserId2 = default;
		ProductUserId productUserId = productUserId2;
		object obj3 = 66658304;
		OnLobbyCallback onLobbyCallback2 = default;
		List<System.__Canon>.Enumerator enumerator5 = default;
		ProductUserId productUserId4;
		object obj8;
		NullReferenceException ex2;
		NullReferenceException ex5;
		OnLobbyCallback onLobbyCallback;
		ArgumentNullException ex4 = default;
		ProductUserId productUserId5;
		IndexOutOfRangeException ex3 = default;
		if (!flag)
		{
			RTCInterface eOSRTCInterface = instance.GetEOSRTCInterface();
			bool flag2 = (object)eOSRTCInterface == null;
			updateSendingVolumeOptions = (UpdateSendingVolumeOptions)0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			obj = obj2;
			enumerator2 = (List<System.__Canon>.Enumerator)0;
			productUserId = null;
			obj3 = 66658304;
			if (!flag2)
			{
				RTCAudioInterface audioInterface = eOSRTCInterface.GetAudioInterface();
				Lobby currentLobby = CurrentLobby;
				bool flag3 = CurrentLobby == null;
				updateSendingVolumeOptions = (UpdateSendingVolumeOptions)0;
				enumerator = (List<System.__Canon>.Enumerator)0;
				obj = obj2;
				enumerator2 = (List<System.__Canon>.Enumerator)0;
				productUserId = null;
				obj3 = 66658304;
				if (!flag3)
				{
					bool flag4 = currentLobby.Members == null;
					updateSendingVolumeOptions = (UpdateSendingVolumeOptions)0;
					enumerator = (List<System.__Canon>.Enumerator)0;
					obj = obj2;
					enumerator2 = (List<System.__Canon>.Enumerator)0;
					productUserId = null;
					obj3 = 66658304;
					if (!flag4)
					{
						List<System.__Canon>.Enumerator enumerator3 = ((List<System.__Canon>)(object)currentLobby.Members).GetEnumerator();
						// not recovered: Unmanaged memory load: [3CD8890]
						obj3 = 0;
						updateSendingVolumeOptions = (UpdateSendingVolumeOptions)0;
						enumerator = (List<System.__Canon>.Enumerator)0;
						onLobbyCallback = onLobbyCallback2;
						object obj4 = 0;
						object obj5 = 0;
						NullReferenceException ex = (NullReferenceException)(&enumerator2);
						List<System.__Canon>.Enumerator enumerator4 = enumerator5;
						object[] array = default;
						object obj16 = default;
						object obj19 = default;
						List<System.__Canon>.Enumerator enumerator7 = default;
						while (enumerator2.MoveNext())
						{
							if (obj2 == null)
							{
								goto IL_07fb;
							}
							// not recovered: Unmanaged memory load: [v143 @ stack_-D0+10]
							bool flag5 = (Handle)0 != productUserId2;
							bool flag6 = !flag5;
							object obj6 = !flag6;
							onLobbyCallback = null;
							if (obj6 != null)
							{
								continue;
							}
							// not recovered: Unmanaged memory load: [v143 @ stack_-D0+20]
							object obj7 = 0;
							// not recovered: Unmanaged memory load: [v143 @ stack_-D0+20]
							bool flag7 = (nint)0 == 0;
							onLobbyCallback = null;
							obj = 0;
							obj8 = 0;
							enumerator2 = enumerator5;
							ex2 = (NullReferenceException)(&enumerator2);
							if (flag7)
							{
								goto IL_08b4;
							}
							// not recovered: Unmanaged memory load: [v537 @ X8_v26+15]
							ex = (NullReferenceException)((nint)0 ^ (nint)1);
							EOSManager.EOSSingleton instance2 = EOSManager.Instance;
							bool flag8 = instance2 == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							onLobbyCallback = null;
							obj = 0;
							obj8 = 0;
							enumerator2 = enumerator5;
							ex2 = (NullReferenceException)(&enumerator2);
							productUserId = productUserId2;
							if (flag8)
							{
								goto IL_0898;
							}
							object obj9 = obj3;
							// not recovered: Unmanaged memory load: [v967 @ X0_v66+98]
							object obj10 = 0;
							// not recovered: Unmanaged memory load: [v969 @ X8_v30+10]
							productUserId = (ProductUserId)0;
							// not recovered: Method not found @1833880
							Lobby currentLobby2 = CurrentLobby;
							bool flag9 = CurrentLobby == null;
							onLobbyCallback = null;
							obj = 0;
							obj8 = 0;
							enumerator2 = enumerator5;
							ex2 = (NullReferenceException)(&enumerator2);
							if (flag9)
							{
								goto IL_088a;
							}
							bool flag10 = obj5 == null;
							object obj11 = !flag10;
							if (obj11 == null)
							{
								obj5 = 1;
							}
							Utf8String utf8String = currentLobby2.RTCRoomName;
							object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref enumerator, 8));
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [v143 @ stack_-D0+20]
							object obj13 = 0;
							// not recovered: Unmanaged memory load: [v143 @ stack_-D0+20]
							bool flag11 = (nint)0 == 0;
							onLobbyCallback = null;
							obj = 0;
							obj8 = 0;
							enumerator2 = enumerator5;
							ex2 = (NullReferenceException)(&enumerator2);
							productUserId = (ProductUserId)utf8String;
							if (flag11)
							{
								goto IL_086e;
							}
							// not recovered: Unmanaged memory load: [v385 @ X8_v34+15]
							List<System.__Canon>.Enumerator enumerator6 = (((nint)0 != 0) ? ((List<System.__Canon>.Enumerator)0) : ((List<System.__Canon>.Enumerator)1112014848));
							// not recovered: Unmanaged memory load: [3CD4F58]
							ex = (NullReferenceException)0;
							// not recovered: Unknown call target operand: "SzArrayNew"
							// not recovered: Unmanaged memory load: [v143 @ stack_-D0+20]
							object obj14 = 0;
							// not recovered: Unmanaged memory load: [v143 @ stack_-D0+20]
							bool flag12 = (nint)0 == 0;
							updateSendingVolumeOptions = (UpdateSendingVolumeOptions)enumerator;
							onLobbyCallback = null;
							obj = 0;
							obj8 = 0;
							enumerator2 = enumerator5;
							enumerator4 = enumerator;
							ex2 = (NullReferenceException)(&enumerator2);
							productUserId = (ProductUserId)2;
							if (flag12)
							{
								goto IL_087c;
							}
							// not recovered: Unmanaged memory load: [3CDA688]
							ex = (NullReferenceException)0;
							// not recovered: Method not found @1833988
							bool flag13 = array == null;
							updateSendingVolumeOptions = (UpdateSendingVolumeOptions)enumerator;
							// not recovered: Unmanaged memory load: [v432 @ X8_v37+15]
							object obj15 = 0;
							onLobbyCallback = null;
							obj = 0;
							obj8 = 0;
							enumerator2 = enumerator5;
							enumerator4 = enumerator;
							ex2 = (NullReferenceException)(&enumerator2);
							productUserId = (ProductUserId)(&obj15);
							if (flag13)
							{
								goto IL_0860;
							}
							bool flag14 = obj16 == null;
							ProductUserId productUserId3 = (ProductUserId)(&obj15);
							if (!flag14)
							{
								nint num = (nint)array;
								// not recovered: Unmanaged memory load: [v851 @ X8_v52 (Il2CppClass<System.Object[]>)+40]
								productUserId3 = (ProductUserId)0;
								// not recovered: Method not found @1833984
								bool flag15 = ex3 == null;
								updateSendingVolumeOptions = (UpdateSendingVolumeOptions)enumerator;
								// not recovered: Unmanaged memory load: [v432 @ X8_v37+15]
								obj15 = 0;
								onLobbyCallback = null;
								obj = 0;
								obj8 = 0;
								enumerator2 = enumerator5;
								enumerator4 = enumerator;
								ex2 = (NullReferenceException)(&enumerator2);
								// not recovered: Unmanaged memory load: [v851 @ X8_v52 (Il2CppClass<System.Object[]>)+40]
								productUserId4 = (ProductUserId)0;
								if (flag15)
								{
									goto IL_08e6;
								}
							}
							bool flag16 = array.Length == 0;
							updateSendingVolumeOptions = (UpdateSendingVolumeOptions)enumerator;
							// not recovered: Unmanaged memory load: [v432 @ X8_v37+15]
							obj15 = 0;
							onLobbyCallback = null;
							obj = 0;
							obj8 = 0;
							enumerator2 = enumerator5;
							enumerator4 = enumerator;
							ex2 = (NullReferenceException)(&enumerator2);
							productUserId4 = productUserId3;
							if (!flag16)
							{
								object obj17 = array + 32;
								obj17 = obj16;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CE28B8]
								object obj18 = 0;
								// not recovered: Method not found @1833988
								bool flag17 = obj19 == null;
								productUserId4 = (ProductUserId)(&enumerator7);
								if (!flag17)
								{
									nint num2 = (nint)array;
									// not recovered: Unmanaged memory load: [v938 @ X8_v51 (Il2CppClass<System.Object[]>)+40]
									productUserId4 = (ProductUserId)0;
									// not recovered: Method not found @1833984
									bool flag18 = ex4 == null;
									updateSendingVolumeOptions = (UpdateSendingVolumeOptions)enumerator;
									enumerator7 = enumerator6;
									// not recovered: Unmanaged memory load: [v432 @ X8_v37+15]
									obj15 = 0;
									onLobbyCallback = null;
									obj = 0;
									obj8 = 0;
									enumerator2 = enumerator5;
									enumerator4 = enumerator6;
									ex2 = (NullReferenceException)(&enumerator2);
									// not recovered: Unmanaged memory load: [v938 @ X8_v51 (Il2CppClass<System.Object[]>)+40]
									productUserId5 = (ProductUserId)0;
									if (flag18)
									{
										goto IL_0903;
									}
								}
								object obj20 = array.Length & 0xFFFFFFFEL;
								bool flag19 = obj20 == null;
								updateSendingVolumeOptions = (UpdateSendingVolumeOptions)enumerator;
								enumerator7 = enumerator6;
								// not recovered: Unmanaged memory load: [v432 @ X8_v37+15]
								obj15 = 0;
								onLobbyCallback = null;
								obj = 0;
								obj8 = 0;
								enumerator2 = enumerator5;
								enumerator4 = enumerator6;
								ex2 = (NullReferenceException)(&enumerator2);
								if (!flag19)
								{
									object obj21 = array + 40;
									obj21 = obj19;
									// not recovered: Method not found @1833880
									bool flag20 = obj4 == null;
									object obj22 = !flag20;
									if (obj22 == null)
									{
										obj4 = 1;
									}
									// not recovered: Unmanaged memory load: [3CE2D58]
									object format = 0;
									Debug.LogFormat((string)format, array);
									bool flag21 = (object)audioInterface == null;
									updateSendingVolumeOptions = (UpdateSendingVolumeOptions)enumerator;
									enumerator7 = enumerator6;
									// not recovered: Unmanaged memory load: [v432 @ X8_v37+15]
									obj15 = 0;
									onLobbyCallback = null;
									obj = 0;
									obj8 = 0;
									enumerator2 = enumerator5;
									enumerator4 = enumerator6;
									ex2 = (NullReferenceException)(&enumerator2);
									productUserId = (ProductUserId)(object)array;
									if (!flag21)
									{
										audioInterface.UpdateSendingVolume(ref updateSendingVolumeOptions, onLobbyCallback2, null);
										enumerator7 = enumerator6;
										// not recovered: Unmanaged memory load: [v432 @ X8_v37+15]
										obj15 = 0;
										onLobbyCallback = onLobbyCallback2;
										enumerator4 = enumerator6;
										continue;
									}
									goto IL_08a6;
								}
								goto IL_08ca;
							}
							goto IL_08d8;
						}
						// not recovered: Method not found @277284C
						obj = 0;
						obj8 = 0;
						enumerator2 = enumerator5;
						ex2 = (NullReferenceException)(&enumerator2);
						productUserId = null;
						ex5 = (NullReferenceException)(&enumerator2);
						bool flag22 = obj == null;
						object obj23 = !flag22;
						onLobbyCallback2 = onLobbyCallback;
						if (obj23 == null)
						{
							return;
						}
						goto IL_0849;
					}
				}
			}
		}
		goto IL_083b;
		IL_08b4:
		NullReferenceException ex6 = new NullReferenceException();
		productUserId4 = productUserId;
		goto IL_08ca;
		IL_08a6:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_08b4;
		IL_0898:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_08a6;
		IL_0860:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_086e;
		IL_087c:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_088a;
		IL_086e:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_087c;
		IL_088a:
		NullReferenceException ex12 = new NullReferenceException();
		goto IL_0898;
		IL_07fb:
		NullReferenceException ex13 = new NullReferenceException();
		onLobbyCallback2 = onLobbyCallback;
		obj = 0;
		obj8 = 0;
		enumerator2 = enumerator5;
		ex2 = (NullReferenceException)(&enumerator2);
		productUserId = null;
		goto IL_083b;
		IL_083b:
		ex5 = new NullReferenceException();
		goto IL_0849;
		IL_0849:
		// not recovered: Method not found @186C100
		onLobbyCallback = onLobbyCallback2;
		goto IL_0860;
		IL_0903:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex14 = new ArgumentNullException();
		ProductUserId productUserId6 = null;
		ArgumentNullException ex15 = ex14;
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_08e6:
		// not recovered: Method not found @1833D8C
		ex4 = new ArgumentNullException();
		productUserId5 = null;
		goto IL_0903;
		IL_08d8:
		ex3 = new IndexOutOfRangeException();
		goto IL_08e6;
		IL_08ca:
		IndexOutOfRangeException ex16 = new IndexOutOfRangeException();
		goto IL_08d8;
	}

	[Token(Token = "0x600011C")]
	[Address(RVA = "0x1C05868", Offset = "0x1C01868", Length = "0x470")]
	public unsafe void PressToTalk(KeyCode PTTKeyCode, OnLobbyCallback TogglePressToTalkCompleted)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		bool flag = instance == null;
		UpdateSendingVolumeOptions updateSendingVolumeOptions = (UpdateSendingVolumeOptions)0;
		UpdateSendingVolumeOptions updateSendingVolumeOptions2 = (UpdateSendingVolumeOptions)0;
		object obj2 = default;
		object obj = obj2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		KeyCode keyCode = PTTKeyCode;
		OnLobbyCallback onLobbyCallback2 = default;
		List<System.__Canon>.Enumerator enumerator4 = default;
		NullReferenceException ex3;
		OnLobbyCallback onLobbyCallback;
		NullReferenceException ex2 = default;
		object obj10;
		NullReferenceException ex;
		if (!flag)
		{
			RTCInterface eOSRTCInterface = instance.GetEOSRTCInterface();
			bool flag2 = (object)eOSRTCInterface == null;
			updateSendingVolumeOptions = (UpdateSendingVolumeOptions)0;
			updateSendingVolumeOptions2 = (UpdateSendingVolumeOptions)0;
			obj = obj2;
			enumerator = (List<System.__Canon>.Enumerator)0;
			keyCode = KeyCode.None;
			if (!flag2)
			{
				RTCAudioInterface audioInterface = eOSRTCInterface.GetAudioInterface();
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				bool flag3 = instance2 == null;
				updateSendingVolumeOptions = (UpdateSendingVolumeOptions)0;
				updateSendingVolumeOptions2 = (UpdateSendingVolumeOptions)0;
				obj = obj2;
				enumerator = (List<System.__Canon>.Enumerator)0;
				keyCode = KeyCode.None;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CD8890]
					object obj3 = 0;
					object obj4 = obj3;
					Lobby currentLobby = CurrentLobby;
					bool flag4 = CurrentLobby == null;
					updateSendingVolumeOptions = (UpdateSendingVolumeOptions)0;
					updateSendingVolumeOptions2 = (UpdateSendingVolumeOptions)0;
					obj = obj2;
					enumerator = (List<System.__Canon>.Enumerator)0;
					keyCode = KeyCode.None;
					if (!flag4)
					{
						List<System.__Canon> members = (List<System.__Canon>)(object)currentLobby.Members;
						bool flag5 = currentLobby.Members == null;
						updateSendingVolumeOptions = (UpdateSendingVolumeOptions)0;
						updateSendingVolumeOptions2 = (UpdateSendingVolumeOptions)0;
						obj = obj2;
						enumerator = (List<System.__Canon>.Enumerator)0;
						keyCode = KeyCode.None;
						if (!flag5)
						{
							// not recovered: Unmanaged memory load: [v166 @ X0_v46+98]
							object obj5 = 0;
							List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)currentLobby.Members).GetEnumerator();
							updateSendingVolumeOptions = (UpdateSendingVolumeOptions)0;
							updateSendingVolumeOptions2 = (UpdateSendingVolumeOptions)0;
							onLobbyCallback = onLobbyCallback2;
							object obj6 = 0;
							object obj7 = 0;
							List<System.__Canon>.Enumerator enumerator3 = enumerator4;
							members = (List<System.__Canon>)(&enumerator);
							object obj8 = 0;
							object[] array = default;
							object obj19 = default;
							while (enumerator.MoveNext())
							{
								if (obj2 == null)
								{
									goto IL_053a;
								}
								// not recovered: Unmanaged memory load: [v133 @ stack_-D0+10]
								nint num = 0;
								// not recovered: Unmanaged memory load: [v585 @ X8_v21+10]
								bool flag6 = (Handle)num != (Handle)0;
								bool flag7 = !flag6;
								object obj9 = !flag7;
								onLobbyCallback = null;
								if (obj9 != null)
								{
									continue;
								}
								EOSManager.EOSSingleton instance3 = EOSManager.Instance;
								bool flag8 = instance3 == null;
								updateSendingVolumeOptions2 = (UpdateSendingVolumeOptions)0;
								onLobbyCallback = null;
								obj = 0;
								obj10 = 0;
								enumerator = enumerator4;
								ex = (NullReferenceException)(&enumerator);
								// not recovered: Unmanaged memory load: [v585 @ X8_v21+10]
								keyCode = KeyCode.None;
								if (!flag8)
								{
									object obj11 = obj3;
									// not recovered: Unmanaged memory load: [v763 @ X0_v60+98]
									object obj12 = 0;
									// not recovered: Unmanaged memory load: [v765 @ X8_v29+10]
									keyCode = KeyCode.None;
									// not recovered: Method not found @1833880
									Lobby currentLobby2 = CurrentLobby;
									bool flag9 = CurrentLobby == null;
									onLobbyCallback = null;
									obj = 0;
									obj10 = 0;
									enumerator = enumerator4;
									ex = (NullReferenceException)(&enumerator);
									if (!flag9)
									{
										bool flag10 = obj7 == null;
										object obj13 = !flag10;
										if (obj13 == null)
										{
											obj7 = 1;
										}
										Utf8String utf8String = currentLobby2.RTCRoomName;
										object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref updateSendingVolumeOptions2, 8));
										// not recovered: Method not found @1833880
										bool flag11 = obj6 == null;
										object obj15 = !flag11;
										if (obj15 == null)
										{
											obj6 = 1;
										}
										bool key = Input.GetKey(PTTKeyCode);
										bool flag12 = !key;
										object obj16 = !flag12;
										object obj17 = ~obj16;
										enumerator3 = ((obj17 != null) ? ((List<System.__Canon>.Enumerator)0) : ((List<System.__Canon>.Enumerator)1112014848));
										// not recovered: Unmanaged memory load: [3CD4F58]
										members = (List<System.__Canon>)0;
										// not recovered: Unknown call target operand: "SzArrayNew"
										// not recovered: Unmanaged memory load: [3CE28B8]
										object obj18 = 0;
										// not recovered: Method not found @1833988
										bool flag13 = array == null;
										updateSendingVolumeOptions = updateSendingVolumeOptions2;
										List<System.__Canon>.Enumerator enumerator5 = enumerator3;
										onLobbyCallback = null;
										obj = 0;
										obj10 = 0;
										enumerator = enumerator4;
										ex = (NullReferenceException)(&enumerator);
										keyCode = (KeyCode)(int)(&enumerator5);
										if (!flag13)
										{
											bool flag14 = obj19 == null;
											KeyCode keyCode2 = (KeyCode)(int)(&enumerator5);
											if (!flag14)
											{
												nint num2 = (nint)array;
												// not recovered: Unmanaged memory load: [v579 @ X8_v46 (Il2CppClass<System.Object[]>)+40]
												keyCode2 = KeyCode.None;
												// not recovered: Method not found @1833984
												bool flag15 = ex2 == null;
												updateSendingVolumeOptions = updateSendingVolumeOptions2;
												enumerator5 = enumerator3;
												onLobbyCallback = null;
												obj = 0;
												obj10 = 0;
												enumerator = enumerator4;
												ex = (NullReferenceException)(&enumerator);
												// not recovered: Unmanaged memory load: [v579 @ X8_v46 (Il2CppClass<System.Object[]>)+40]
												keyCode = KeyCode.None;
												if (flag15)
												{
													goto IL_05e8;
												}
											}
											bool flag16 = array.Length == 0;
											updateSendingVolumeOptions = updateSendingVolumeOptions2;
											enumerator5 = enumerator3;
											onLobbyCallback = null;
											obj = 0;
											obj10 = 0;
											enumerator = enumerator4;
											ex = (NullReferenceException)(&enumerator);
											keyCode = keyCode2;
											if (flag16)
											{
												goto IL_05a2;
											}
											object obj20 = array + 32;
											obj20 = obj19;
											// not recovered: Method not found @1833880
											bool flag17 = obj8 == null;
											object obj21 = !flag17;
											if (obj21 == null)
											{
												obj8 = 1;
											}
											// not recovered: Unmanaged memory load: [3CE2D68]
											object format = 0;
											Debug.LogFormat((string)format, array);
											bool flag18 = (object)audioInterface == null;
											updateSendingVolumeOptions = updateSendingVolumeOptions2;
											enumerator5 = enumerator3;
											onLobbyCallback = null;
											obj = 0;
											obj10 = 0;
											enumerator = enumerator4;
											ex = (NullReferenceException)(&enumerator);
											keyCode = (KeyCode)array;
											if (!flag18)
											{
												audioInterface.UpdateSendingVolume(ref updateSendingVolumeOptions, onLobbyCallback2, null);
												enumerator5 = enumerator3;
												onLobbyCallback = onLobbyCallback2;
												continue;
											}
											goto IL_05b0;
										}
										goto IL_05be;
									}
									goto IL_05cc;
								}
								goto IL_05da;
							}
							// not recovered: Method not found @277284C
							obj = 0;
							obj10 = 0;
							enumerator = enumerator4;
							ex = (NullReferenceException)(&enumerator);
							keyCode = KeyCode.None;
							ex3 = (NullReferenceException)(&enumerator);
							bool flag19 = obj == null;
							object obj22 = !flag19;
							onLobbyCallback2 = onLobbyCallback;
							if (obj22 == null)
							{
								return;
							}
							goto IL_058b;
						}
					}
				}
			}
		}
		goto IL_057d;
		IL_057d:
		ex3 = new NullReferenceException();
		goto IL_058b;
		IL_058b:
		// not recovered: Method not found @186C100
		onLobbyCallback = onLobbyCallback2;
		goto IL_05a2;
		IL_05e8:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex4 = new ArgumentNullException();
		KeyCode keyCode3 = KeyCode.None;
		ArgumentNullException ex5 = ex4;
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_05da:
		ex2 = new NullReferenceException();
		goto IL_05e8;
		IL_05cc:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_05da;
		IL_05be:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_05cc;
		IL_05b0:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_05be;
		IL_05a2:
		IndexOutOfRangeException ex9 = new IndexOutOfRangeException();
		goto IL_05b0;
		IL_053a:
		NullReferenceException ex10 = new NullReferenceException();
		onLobbyCallback2 = onLobbyCallback;
		obj = 0;
		obj10 = 0;
		enumerator = enumerator4;
		ex = (NullReferenceException)(&enumerator);
		keyCode = KeyCode.None;
		goto IL_057d;
	}

	[Token(Token = "0x600011D")]
	[Address(RVA = "0x1C05CD8", Offset = "0x1C01CD8", Length = "0x15C")]
	public void ToggleMute(ProductUserId targetUserId, OnLobbyCallback ToggleMuteCompleted)
	{
		// not recovered: Unmanaged memory load: [3CE2D70]
		object obj = 0;
		_003C_003Ec__DisplayClass69_0 obj2 = new _003C_003Ec__DisplayClass69_0();
		object obj3 = obj2 + 16;
		obj3 = targetUserId;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		RTCInterface eOSRTCInterface = instance.GetEOSRTCInterface();
		RTCAudioInterface audioInterface = eOSRTCInterface.GetAudioInterface();
		Lobby currentLobby = CurrentLobby;
		bool shouldUserBeMuted;
		if (CurrentLobby != null && currentLobby.Members != null)
		{
			// not recovered: Unmanaged memory load: [3CE2430]
			object obj4 = 0;
			object obj5 = default;
			Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj5);
			// not recovered: Unmanaged memory load: [3CE2D78]
			obj5 = 0;
			System.__Canon _Canon = ((List<System.__Canon>)(object)currentLobby.Members).Find(match);
			if (_Canon != null)
			{
				// not recovered: Unmanaged memory load: [v79 @ X0_v20 (System.__Canon)+20]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v88 @ X8_v12+12]
				bool flag = (nint)0 == 0;
				shouldUserBeMuted = flag;
				goto IL_0172;
			}
		}
		shouldUserBeMuted = false;
		goto IL_0172;
		IL_0172:
		SetMemberMuteStatus(shouldUserBeMuted, (ProductUserId)obj3, ToggleMuteCompleted);
	}

	[Token(Token = "0x600011E")]
	[Address(RVA = "0x1C05E34", Offset = "0x1C01E34", Length = "0x540")]
	public unsafe void SetMemberMuteStatus(bool shouldUserBeMuted, ProductUserId targetProductUserId, OnLobbyCallback MuteMemberCompleted)
	{
		// not recovered: Unmanaged memory load: [3CE2D80]
		object obj = 0;
		_003C_003Ec__DisplayClass70_0 obj2 = new _003C_003Ec__DisplayClass70_0();
		bool flag = obj2 == null;
		UpdateReceivingOptions updateReceivingOptions = (UpdateReceivingOptions)0;
		OnLobbyCallback onLobbyCallback = MuteMemberCompleted;
		ProductUserId productUserId = null;
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			object obj3 = obj2 + 16;
			ProductUserId productUserId2 = default;
			obj3 = productUserId2;
			// not recovered: Method not found @1833880
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			bool flag2 = instance == null;
			updateReceivingOptions = (UpdateReceivingOptions)0;
			onLobbyCallback = MuteMemberCompleted;
			productUserId = productUserId2;
			if (!flag2)
			{
				RTCInterface eOSRTCInterface = instance.GetEOSRTCInterface();
				bool flag3 = (object)eOSRTCInterface == null;
				updateReceivingOptions = (UpdateReceivingOptions)0;
				onLobbyCallback = MuteMemberCompleted;
				productUserId = null;
				if (!flag3)
				{
					RTCAudioInterface audioInterface = eOSRTCInterface.GetAudioInterface();
					Lobby currentLobby = CurrentLobby;
					bool flag4 = CurrentLobby == null;
					updateReceivingOptions = (UpdateReceivingOptions)0;
					onLobbyCallback = MuteMemberCompleted;
					productUserId = null;
					if (!flag4)
					{
						// not recovered: Unmanaged memory load: [3CE2430]
						object obj4 = 0;
						// not recovered: Unmanaged memory load: [3CE2D98]
						object obj5 = 0;
						Predicate<System.__Canon> predicate = new Predicate<System.__Canon>(obj2, (IntPtr)obj5);
						bool flag5 = currentLobby.Members == null;
						updateReceivingOptions = (UpdateReceivingOptions)0;
						onLobbyCallback = null;
						productUserId2 = (ProductUserId)obj5;
						productUserId = (ProductUserId)(object)obj2;
						if (!flag5)
						{
							System.__Canon _Canon = ((List<System.__Canon>)(object)currentLobby.Members).Find(predicate);
							if (_Canon != null)
							{
								// not recovered: Unmanaged memory load: [v171 @ X0_v22 (System.__Canon)+20]
								object obj6 = 0;
								// not recovered: Unmanaged memory load: [v171 @ X0_v22 (System.__Canon)+20]
								bool flag6 = (nint)0 == 0;
								updateReceivingOptions = (UpdateReceivingOptions)0;
								onLobbyCallback = null;
								productUserId2 = null;
								productUserId = (ProductUserId)(object)predicate;
								if (flag6)
								{
									goto IL_07f9;
								}
								// not recovered: Unmanaged memory load: [v199 @ X8_v43+14]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [3CD4F58]
									object obj7 = 0;
									// not recovered: Unknown call target operand: "SzArrayNew"
									// not recovered: Unmanaged memory load: [3CE2448]
									object obj8 = 0;
									productUserId2 = (ProductUserId)obj8;
									// not recovered: Method not found @1F2BC64
									object[] array = default;
									bool flag7 = array == null;
									updateReceivingOptions = (UpdateReceivingOptions)0;
									onLobbyCallback = null;
									productUserId = (ProductUserId)3;
									if (flag7)
									{
										goto IL_07f9;
									}
									object obj9 = default;
									bool flag8 = obj9 == null;
									ProductUserId productUserId3 = (ProductUserId)3;
									if (!flag8)
									{
										nint num = (nint)array;
										// not recovered: Unmanaged memory load: [v312 @ X8_v54 (Il2CppClass<System.Object[]>)+40]
										productUserId3 = (ProductUserId)0;
										// not recovered: Method not found @1833984
										bool flag9 = ex == null;
										updateReceivingOptions = (UpdateReceivingOptions)0;
										onLobbyCallback = null;
										// not recovered: Unmanaged memory load: [v312 @ X8_v54 (Il2CppClass<System.Object[]>)+40]
										productUserId = (ProductUserId)0;
										if (flag9)
										{
											goto IL_0815;
										}
									}
									bool flag10 = array.Length == 0;
									updateReceivingOptions = (UpdateReceivingOptions)0;
									onLobbyCallback = null;
									productUserId = productUserId3;
									if (flag10)
									{
										goto IL_0807;
									}
									object obj10 = array + 32;
									obj10 = obj9;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [3CE2DB8]
									object format = 0;
									Debug.LogWarningFormat((string)format, array);
									if (MuteMemberCompleted == null)
									{
										return;
									}
									IntPtr method_code = ((Delegate)MuteMemberCompleted).method_code;
									IntPtr method = ((Delegate)MuteMemberCompleted).method;
									IntPtr invoke_impl = ((Delegate)MuteMemberCompleted).invoke_impl;
									// not recovered: Indirect jump: v372 @ X3_v8 (System.IntPtr) (should have been resolved before IL gen)
								}
								_ = 1;
							}
							EOSManager.EOSSingleton instance2 = EOSManager.Instance;
							bool flag11 = instance2 == null;
							updateReceivingOptions = (UpdateReceivingOptions)0;
							onLobbyCallback = null;
							productUserId2 = null;
							productUserId = (ProductUserId)(object)predicate;
							if (!flag11)
							{
								object obj11 = 66646016;
								// not recovered: Unmanaged memory load: [3CD8890]
								object obj12 = 0;
								object obj13 = obj12;
								// not recovered: Unmanaged memory load: [v474 @ X0_v27+98]
								object obj14 = 0;
								// not recovered: Unmanaged memory load: [v202 @ X8_v12+10]
								if ((Handle)0 == (Handle)obj3)
								{
									SetLocalMemberMute(shouldUserBeMuted, MuteMemberCompleted);
									return;
								}
								EOSManager.EOSSingleton instance3 = EOSManager.Instance;
								bool flag12 = instance3 == null;
								updateReceivingOptions = (UpdateReceivingOptions)0;
								onLobbyCallback = null;
								productUserId2 = null;
								productUserId = (ProductUserId)obj3;
								if (!flag12)
								{
									// not recovered: Unmanaged memory load: [v209 @ X24_v6+ABA]
									bool flag13 = (nint)0 == 0;
									object obj15 = !flag13;
									if (obj15 == null)
									{
										_ = 1;
									}
									object obj16 = obj12;
									// not recovered: Unmanaged memory load: [v514 @ X0_v34+98]
									object obj17 = 0;
									// not recovered: Unmanaged memory load: [v516 @ X8_v16+10]
									productUserId = (ProductUserId)0;
									// not recovered: Method not found @1833880
									Lobby currentLobby2 = CurrentLobby;
									bool flag14 = CurrentLobby == null;
									updateReceivingOptions = (UpdateReceivingOptions)0;
									onLobbyCallback = null;
									productUserId2 = null;
									if (!flag14)
									{
										Utf8String utf8String = currentLobby2.RTCRoomName;
										UpdateReceivingOptions updateReceivingOptions2 = default;
										object obj18 = (nint)(&updateReceivingOptions2) | (nint)8;
										// not recovered: Method not found @1833880
										object obj19 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref updateReceivingOptions2, 16));
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [3CD4F58]
										object obj20 = 0;
										// not recovered: Unknown call target operand: "SzArrayNew"
										object obj21 = default;
										object obj22;
										if (obj21 == null)
										{
											// not recovered: Unmanaged memory load: [3CE2DA0]
											obj22 = 0;
										}
										else
										{
											// not recovered: Unmanaged memory load: [3CE2DA8]
											obj22 = 0;
										}
										object[] array2 = default;
										bool flag15 = array2 == null;
										object obj23 = obj3;
										updateReceivingOptions = updateReceivingOptions2;
										onLobbyCallback = null;
										productUserId2 = null;
										productUserId = (ProductUserId)2;
										if (!flag15)
										{
											// not recovered: Unmanaged memory load: [3CE2DB0]
											object format2 = 0;
											bool flag16 = obj22 == null;
											ProductUserId productUserId4 = (ProductUserId)2;
											if (!flag16)
											{
												nint num2 = (nint)array2;
												// not recovered: Unmanaged memory load: [v313 @ X8_v37 (Il2CppClass<System.Object[]>)+40]
												productUserId4 = (ProductUserId)0;
												// not recovered: Method not found @1833984
												bool flag17 = ex == null;
												obj23 = obj3;
												updateReceivingOptions = updateReceivingOptions2;
												onLobbyCallback = null;
												productUserId2 = null;
												// not recovered: Unmanaged memory load: [v313 @ X8_v37 (Il2CppClass<System.Object[]>)+40]
												productUserId = (ProductUserId)0;
												if (flag17)
												{
													goto IL_0815;
												}
											}
											bool flag18 = array2.Length == 0;
											obj23 = obj3;
											updateReceivingOptions = updateReceivingOptions2;
											onLobbyCallback = null;
											productUserId2 = null;
											productUserId = productUserId4;
											if (!flag18)
											{
												object obj24 = array2 + 32;
												obj24 = obj22;
												// not recovered: Method not found @1833880
												// not recovered: Unmanaged memory load: [3CE2448]
												object obj25 = 0;
												productUserId2 = (ProductUserId)obj25;
												// not recovered: Method not found @1F2BC64
												object obj26 = default;
												bool flag19 = obj26 == null;
												ProductUserId productUserId5 = (ProductUserId)3;
												if (!flag19)
												{
													nint num3 = (nint)array2;
													// not recovered: Unmanaged memory load: [v314 @ X8_v36 (Il2CppClass<System.Object[]>)+40]
													productUserId5 = (ProductUserId)0;
													// not recovered: Method not found @1833984
													bool flag20 = ex == null;
													obj23 = obj3;
													updateReceivingOptions = updateReceivingOptions2;
													onLobbyCallback = null;
													// not recovered: Unmanaged memory load: [v314 @ X8_v36 (Il2CppClass<System.Object[]>)+40]
													productUserId = (ProductUserId)0;
													if (flag20)
													{
														goto IL_0815;
													}
												}
												object obj27 = array2.Length & 0xFFFFFFFEL;
												bool flag21 = obj27 == null;
												obj23 = obj3;
												updateReceivingOptions = updateReceivingOptions2;
												onLobbyCallback = null;
												productUserId = productUserId5;
												if (!flag21)
												{
													object obj28 = array2 + 40;
													obj28 = obj26;
													// not recovered: Method not found @1833880
													Debug.LogFormat((string)format2, array2);
													// not recovered: Unmanaged memory load: [3CE2D90]
													object obj29 = 0;
													object obj30 = default;
													OnUpdateReceivingCallback completionDelegate = new OnUpdateReceivingCallback(this, (IntPtr)obj30);
													// not recovered: Unmanaged memory load: [3CE2D88]
													obj30 = 0;
													bool flag22 = (object)audioInterface == null;
													obj23 = obj3;
													updateReceivingOptions = updateReceivingOptions2;
													onLobbyCallback = null;
													productUserId2 = (ProductUserId)obj30;
													productUserId = (ProductUserId)(object)this;
													if (!flag22)
													{
														UpdateReceivingOptions options = default;
														audioInterface.UpdateReceiving(ref options, MuteMemberCompleted, completionDelegate);
														return;
													}
													goto IL_07f9;
												}
											}
											goto IL_0807;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_07f9;
		IL_0815:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_07f9:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0807;
		IL_0807:
		ex = new IndexOutOfRangeException();
		goto IL_0815;
	}

	[Token(Token = "0x600011F")]
	[Address(RVA = "0x1C06374", Offset = "0x1C02374", Length = "0x2C0")]
	public unsafe void SetLocalMemberMute(bool shouldSelfBeMuted, OnLobbyCallback MuteLocalMemberCompleted)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		bool flag = instance == null;
		OnLobbyCallback onLobbyCallback = MuteLocalMemberCompleted;
		bool flag2 = shouldSelfBeMuted;
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v220 @ X0_v15+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v222 @ X8_v10+10]
			flag2 = false;
			// not recovered: Method not found @1833880
			Lobby currentLobby = CurrentLobby;
			bool flag3 = CurrentLobby == null;
			onLobbyCallback = MuteLocalMemberCompleted;
			if (!flag3)
			{
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj4 = 0;
				Utf8String utf8String = currentLobby.RTCRoomName;
				UpdateSendingOptions updateSendingOptions = default;
				object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref updateSendingOptions, 8));
				// not recovered: Method not found @1833880
				bool flag4 = !shouldSelfBeMuted;
				object obj6 = !flag4;
				object obj7 = ~obj6;
				object obj8 = ((obj7 != null) ? ((object)1) : ((object)(1 + 1)));
				// not recovered: Unknown call target operand: "SzArrayNew"
				object obj9;
				if ((nint)obj8 == 1)
				{
					// not recovered: Unmanaged memory load: [3CE2DD0]
					obj9 = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CE2DE0]
					obj9 = 0;
				}
				object[] array = default;
				bool flag5 = array == null;
				onLobbyCallback = MuteLocalMemberCompleted;
				UpdateSendingOptions updateSendingOptions2 = updateSendingOptions;
				flag2 = true;
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [3CE2DD8]
					object format = 0;
					bool flag6 = obj9 == null;
					bool flag7 = true;
					if (!flag6)
					{
						nint num = (nint)array;
						// not recovered: Unmanaged memory load: [v253 @ X8_v22 (Il2CppClass<System.Object[]>)+40]
						flag7 = false;
						// not recovered: Method not found @1833984
						bool flag8 = ex == null;
						onLobbyCallback = MuteLocalMemberCompleted;
						updateSendingOptions2 = updateSendingOptions;
						// not recovered: Unmanaged memory load: [v253 @ X8_v22 (Il2CppClass<System.Object[]>)+40]
						flag2 = false;
						if (flag8)
						{
							goto IL_0324;
						}
					}
					bool flag9 = array.Length == 0;
					onLobbyCallback = MuteLocalMemberCompleted;
					updateSendingOptions2 = updateSendingOptions;
					flag2 = flag7;
					if (flag9)
					{
						goto IL_0316;
					}
					object obj10 = array + 32;
					obj10 = obj9;
					// not recovered: Method not found @1833880
					Debug.LogFormat((string)format, array);
					EOSManager.EOSSingleton instance2 = EOSManager.Instance;
					bool flag10 = instance2 == null;
					onLobbyCallback = null;
					updateSendingOptions2 = updateSendingOptions;
					flag2 = (byte)(int)array != 0;
					if (!flag10)
					{
						RTCInterface eOSRTCInterface = instance2.GetEOSRTCInterface();
						bool flag11 = (object)eOSRTCInterface == null;
						onLobbyCallback = null;
						updateSendingOptions2 = updateSendingOptions;
						flag2 = false;
						if (!flag11)
						{
							// not recovered: Unmanaged memory load: [3CE2DC8]
							object obj11 = 0;
							// not recovered: Unmanaged memory load: [3CE2DC0]
							object obj12 = 0;
							RTCAudioInterface audioInterface = eOSRTCInterface.GetAudioInterface();
							OnUpdateSendingCallback completionDelegate = new OnUpdateSendingCallback(this, (IntPtr)obj12);
							bool flag12 = (object)audioInterface == null;
							onLobbyCallback = (OnLobbyCallback)obj12;
							updateSendingOptions2 = updateSendingOptions;
							flag2 = (byte)(int)this != 0;
							if (!flag12)
							{
								UpdateSendingOptions options = default;
								audioInterface.UpdateSending(ref options, MuteLocalMemberCompleted, completionDelegate);
								return;
							}
						}
					}
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0316;
		IL_0324:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_0316:
		ex = new IndexOutOfRangeException();
		goto IL_0324;
	}

	[Token(Token = "0x6000120")]
	[Address(RVA = "0x1C06634", Offset = "0x1C02634", Length = "0x2B8")]
	public unsafe void SetLocalMemberDeafen(bool shouldBeDefeaned, OnLobbyCallback DeafenCompleted)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		bool flag = instance == null;
		OnLobbyCallback onLobbyCallback = DeafenCompleted;
		UpdateReceivingOptions updateReceivingOptions = (UpdateReceivingOptions)0;
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v220 @ X0_v15+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v222 @ X8_v10+10]
			bool flag2 = false;
			// not recovered: Method not found @1833880
			Lobby currentLobby = CurrentLobby;
			bool flag3 = CurrentLobby == null;
			onLobbyCallback = DeafenCompleted;
			updateReceivingOptions = (UpdateReceivingOptions)0;
			if (!flag3)
			{
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj4 = 0;
				Utf8String utf8String = currentLobby.RTCRoomName;
				UpdateReceivingOptions updateReceivingOptions2 = default;
				object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref updateReceivingOptions2, 8));
				// not recovered: Method not found @1833880
				// not recovered: Unknown call target operand: "SzArrayNew"
				object obj6 = default;
				object obj7;
				if (obj6 == null)
				{
					// not recovered: Unmanaged memory load: [3CE2DF8]
					obj7 = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CE2DF0]
					obj7 = 0;
				}
				object[] array = default;
				bool flag4 = array == null;
				onLobbyCallback = DeafenCompleted;
				object obj8 = 0;
				updateReceivingOptions = updateReceivingOptions2;
				flag2 = true;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [3CE2DE8]
					object format = 0;
					bool flag5 = obj7 == null;
					bool flag6 = true;
					if (!flag5)
					{
						nint num = (nint)array;
						// not recovered: Unmanaged memory load: [v253 @ X8_v21 (Il2CppClass<System.Object[]>)+40]
						flag6 = false;
						// not recovered: Method not found @1833984
						bool flag7 = ex == null;
						onLobbyCallback = DeafenCompleted;
						obj8 = 0;
						updateReceivingOptions = updateReceivingOptions2;
						// not recovered: Unmanaged memory load: [v253 @ X8_v21 (Il2CppClass<System.Object[]>)+40]
						flag2 = false;
						if (flag7)
						{
							goto IL_0329;
						}
					}
					bool flag8 = array.Length == 0;
					onLobbyCallback = DeafenCompleted;
					obj8 = 0;
					updateReceivingOptions = updateReceivingOptions2;
					flag2 = flag6;
					if (flag8)
					{
						goto IL_031b;
					}
					object obj9 = array + 32;
					obj9 = obj7;
					// not recovered: Method not found @1833880
					Debug.LogFormat((string)format, array);
					EOSManager.EOSSingleton instance2 = EOSManager.Instance;
					bool flag9 = instance2 == null;
					onLobbyCallback = null;
					obj8 = 0;
					updateReceivingOptions = updateReceivingOptions2;
					flag2 = (byte)(int)array != 0;
					if (!flag9)
					{
						RTCInterface eOSRTCInterface = instance2.GetEOSRTCInterface();
						bool flag10 = (object)eOSRTCInterface == null;
						onLobbyCallback = null;
						obj8 = 0;
						updateReceivingOptions = updateReceivingOptions2;
						flag2 = false;
						if (!flag10)
						{
							// not recovered: Unmanaged memory load: [3CE2D90]
							object obj10 = 0;
							// not recovered: Unmanaged memory load: [3CE2D88]
							object obj11 = 0;
							RTCAudioInterface audioInterface = eOSRTCInterface.GetAudioInterface();
							OnUpdateReceivingCallback completionDelegate = new OnUpdateReceivingCallback(this, (IntPtr)obj11);
							bool flag11 = (object)audioInterface == null;
							onLobbyCallback = (OnLobbyCallback)obj11;
							obj8 = 0;
							updateReceivingOptions = updateReceivingOptions2;
							flag2 = (byte)(int)this != 0;
							if (!flag11)
							{
								UpdateReceivingOptions options = default;
								audioInterface.UpdateReceiving(ref options, DeafenCompleted, completionDelegate);
								return;
							}
						}
					}
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_031b;
		IL_0329:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_031b:
		ex = new IndexOutOfRangeException();
		goto IL_0329;
	}

	[Token(Token = "0x6000121")]
	[Address(RVA = "0x1C068EC", Offset = "0x1C028EC", Length = "0x70C")]
	private unsafe void OnRTCRoomUpdateSendingCompleted(ref UpdateSendingCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		object obj = data.ClientData__BackingField;
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj2 = 0;
		object obj4;
		if (data.ClientData__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CE2CE8]
			object obj3 = 0;
			obj4 = ((obj != obj3) ? null : data.ClientData__BackingField);
		}
		else
		{
			obj4 = null;
		}
		Result result = default;
		object[] array2;
		List<System.__Canon>.Enumerator enumerator = default;
		object format3;
		object[] args;
		Utf8String utf8String3 = default;
		Utf8String utf8String4;
		List<System.__Canon>.Enumerator enumerator3 = default;
		object[] array3;
		nint num4;
		NullReferenceException ex = default;
		object[] array5;
		object obj17;
		List<System.__Canon>.Enumerator enumerator4;
		object obj11;
		Handle handle;
		ref UpdateSendingCallbackInfo reference;
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			bool flag = array == null;
			result = data.ResultCode__BackingField;
			array2 = (object[])(&result);
			array3 = (object[])66658304;
			if (flag)
			{
				goto IL_10c1;
			}
			object[] array4 = default;
			bool flag2 = array4 == null;
			array2 = (object[])(&result);
			if (!flag2)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v446 @ X8_v92 (Il2CppClass<System.Object[]>)+40]
				array2 = (object[])0;
				// not recovered: Method not found @1833984
				bool flag3 = ex == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				result = data.ResultCode__BackingField;
				// not recovered: Unmanaged memory load: [v446 @ X8_v92 (Il2CppClass<System.Object[]>)+40]
				array5 = (object[])0;
				reference = ref data;
				if (flag3)
				{
					goto IL_1115;
				}
			}
			bool flag4 = array.Length == 0;
			result = data.ResultCode__BackingField;
			reference = ref data;
			if (!flag4)
			{
				object obj6 = array + 32;
				obj6 = array4;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE2E08]
				object format = 0;
				Debug.LogErrorFormat((string)format, array);
				bool flag5 = obj4 == null;
				reference = ref data;
				if (!flag5)
				{
					goto IL_022b;
				}
				return;
			}
		}
		else
		{
			// not recovered: Unknown call target operand: "SzArrayNew"
			object[] array6 = default;
			bool flag6 = array6 == null;
			array2 = (object[])2;
			array3 = (object[])66658304;
			if (flag6)
			{
				goto IL_10c1;
			}
			Utf8String utf8String = data.RoomName__BackingField;
			bool flag7 = (object)data.RoomName__BackingField == null;
			array2 = (object[])2;
			if (!flag7)
			{
				nint num2 = (nint)array6;
				// not recovered: Unmanaged memory load: [v378 @ X8_v80 (Il2CppClass<System.Object[]>)+40]
				array2 = (object[])0;
				// not recovered: Method not found @1833984
				bool flag8 = ex == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				// not recovered: Unmanaged memory load: [v378 @ X8_v80 (Il2CppClass<System.Object[]>)+40]
				array5 = (object[])0;
				reference = ref data;
				array3 = array6;
				if (flag8)
				{
					goto IL_1115;
				}
			}
			bool flag9 = array6.Length == 0;
			reference = ref data;
			array3 = array6;
			if (!flag9)
			{
				object obj7 = array6 + 32;
				obj7 = utf8String;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE2E00]
				object obj8 = 0;
				// not recovered: Method not found @1833988
				Utf8String utf8String2 = default;
				bool flag10 = (object)utf8String2 == null;
				array2 = (object[])(&result);
				if (!flag10)
				{
					nint num3 = (nint)array6;
					// not recovered: Unmanaged memory load: [v532 @ X8_v79 (Il2CppClass<System.Object[]>)+40]
					array2 = (object[])0;
					// not recovered: Method not found @1833984
					bool flag11 = ex == null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					utf8String = utf8String2;
					result = (Result)data.AudioStatus__BackingField;
					// not recovered: Unmanaged memory load: [v532 @ X8_v79 (Il2CppClass<System.Object[]>)+40]
					array5 = (object[])0;
					reference = ref data;
					array3 = array6;
					if (flag11)
					{
						goto IL_1115;
					}
				}
				object obj9 = array6.Length & 0xFFFFFFFEL;
				bool flag12 = obj9 == null;
				utf8String = utf8String2;
				result = (Result)data.AudioStatus__BackingField;
				reference = ref data;
				array3 = array6;
				if (!flag12)
				{
					object obj10 = array6 + 40;
					obj10 = utf8String2;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE2E20]
					object format2 = 0;
					Debug.LogFormat((string)format2, array6);
					Lobby currentLobby = CurrentLobby;
					bool flag13 = CurrentLobby == null;
					utf8String = utf8String2;
					num4 = unchecked((nint)null);
					result = (Result)data.AudioStatus__BackingField;
					array2 = array6;
					array3 = array6;
					if (!flag13)
					{
						utf8String = data.RoomName__BackingField;
						string text = data.RoomName__BackingField;
						bool flag14 = currentLobby.RTCRoomName == null;
						num4 = unchecked((nint)null);
						result = (Result)data.AudioStatus__BackingField;
						array2 = null;
						array3 = (object[])(object)currentLobby.RTCRoomName;
						if (!flag14)
						{
							if (currentLobby.RTCRoomName.Equals(text, StringComparison.OrdinalIgnoreCase))
							{
								EOSManager.EOSSingleton instance = EOSManager.Instance;
								bool flag15 = instance == null;
								obj11 = 0;
								num4 = 5;
								result = (Result)data.AudioStatus__BackingField;
								array2 = (object[])(object)text;
								if (!flag15)
								{
									// not recovered: Unmanaged memory load: [3CD8890]
									utf8String = (Utf8String)0;
									nint num5 = (nint)utf8String;
									// not recovered: Unmanaged memory load: [v897 @ X0_v87 (Il2CppClass<Epic.OnlineServices.Utf8String>)+98]
									object obj12 = 0;
									// not recovered: Unmanaged memory load: [v363 @ X8_v49+10]
									if ((Handle)0 != data.LocalUserId__BackingField)
									{
										// not recovered: Unknown call target operand: "SzArrayNew"
										EOSManager.EOSSingleton instance2 = EOSManager.Instance;
										bool flag16 = instance2 == null;
										obj11 = 0;
										num4 = unchecked((nint)null);
										result = (Result)data.AudioStatus__BackingField;
										array2 = (object[])2;
										array3 = (object[])66646016;
										if (!flag16)
										{
											nint num6 = (nint)utf8String;
											// not recovered: Unmanaged memory load: [v953 @ X0_v116 (Il2CppClass<Epic.OnlineServices.Utf8String>)+98]
											object obj13 = 0;
											// not recovered: Unmanaged memory load: [3CE2448]
											utf8String = (Utf8String)0;
											num4 = (nint)utf8String;
											// not recovered: Method not found @1F2BC64
											object[] array7 = default;
											bool flag17 = array7 == null;
											obj11 = 0;
											result = (Result)data.AudioStatus__BackingField;
											array2 = (object[])3;
											array3 = (object[])66646016;
											if (!flag17)
											{
												object[] array8 = default;
												bool flag18 = array8 == null;
												array2 = (object[])3;
												if (!flag18)
												{
													nint num7 = (nint)array7;
													// not recovered: Unmanaged memory load: [v533 @ X8_v76 (Il2CppClass<System.Object[]>)+40]
													array2 = (object[])0;
													// not recovered: Method not found @1833984
													bool flag19 = ex == null;
													enumerator = (List<System.__Canon>.Enumerator)0;
													obj11 = 0;
													result = (Result)data.AudioStatus__BackingField;
													// not recovered: Unmanaged memory load: [v533 @ X8_v76 (Il2CppClass<System.Object[]>)+40]
													array5 = (object[])0;
													reference = ref data;
													if (flag19)
													{
														goto IL_1115;
													}
												}
												bool flag20 = array7.Length == 0;
												obj11 = 0;
												result = (Result)data.AudioStatus__BackingField;
												reference = ref data;
												if (!flag20)
												{
													object obj14 = array7 + 32;
													obj14 = array8;
													// not recovered: Method not found @1833880
													num4 = (nint)utf8String;
													// not recovered: Method not found @1F2BC64
													ref UpdateSendingCallbackInfo reference2 = default;
													bool flag21 = System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2) == null;
													array2 = (object[])3;
													if (!flag21)
													{
														nint num8 = (nint)array7;
														// not recovered: Unmanaged memory load: [v534 @ X8_v75 (Il2CppClass<System.Object[]>)+40]
														array2 = (object[])0;
														// not recovered: Method not found @1833984
														bool flag22 = ex == null;
														enumerator = (List<System.__Canon>.Enumerator)0;
														obj11 = 0;
														result = (Result)data.AudioStatus__BackingField;
														// not recovered: Unmanaged memory load: [v534 @ X8_v75 (Il2CppClass<System.Object[]>)+40]
														array5 = (object[])0;
														reference = ref reference2;
														if (flag22)
														{
															goto IL_1115;
														}
													}
													object obj15 = array7.Length & 0xFFFFFFFEL;
													bool flag23 = obj15 == null;
													obj11 = 0;
													result = (Result)data.AudioStatus__BackingField;
													reference = ref reference2;
													if (!flag23)
													{
														object obj16 = array7 + 40;
														obj16 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2);
														// not recovered: Method not found @1833880
														// not recovered: Unmanaged memory load: [3CE2E18]
														format3 = 0;
														args = array7;
														goto IL_12d9;
													}
												}
												goto IL_10d7;
											}
										}
									}
									else
									{
										Lobby currentLobby2 = CurrentLobby;
										bool flag24 = CurrentLobby == null;
										obj11 = 0;
										num4 = unchecked((nint)null);
										result = (Result)data.AudioStatus__BackingField;
										array2 = (object[])(object)data.LocalUserId__BackingField;
										array3 = (object[])66646016;
										if (!flag24)
										{
											bool flag25 = currentLobby2.Members == null;
											obj11 = 0;
											num4 = unchecked((nint)null);
											result = (Result)data.AudioStatus__BackingField;
											array2 = (object[])(object)data.LocalUserId__BackingField;
											array3 = (object[])66646016;
											if (!flag25)
											{
												List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)currentLobby2.Members).GetEnumerator();
												num4 = unchecked((nint)null);
												while (true)
												{
													bool flag26 = enumerator.MoveNext();
													bool flag27 = !flag26;
													array3 = (object[])66646016;
													if (flag27)
													{
														break;
													}
													bool flag28 = (object)utf8String3 == null;
													utf8String4 = null;
													enumerator = enumerator3;
													obj17 = 0;
													enumerator4 = enumerator3;
													obj11 = 0;
													result = (Result)(int)(&enumerator);
													array2 = null;
													reference = ref data;
													array3 = (object[])66646016;
													if (!flag28)
													{
														handle = data.LocalUserId__BackingField;
														bool flag29 = (Handle)utf8String3.Length__BackingField != data.LocalUserId__BackingField;
														bool flag30 = !flag29;
														object obj18 = !flag30;
														num4 = unchecked((nint)null);
														if (obj18 != null)
														{
															continue;
														}
														goto IL_0d3f;
													}
													goto IL_10f7;
												}
												goto IL_12eb;
											}
										}
									}
								}
							}
							else
							{
								// not recovered: Unknown call target operand: "SzArrayNew"
								Lobby currentLobby3 = CurrentLobby;
								bool flag31 = CurrentLobby == null;
								obj11 = 0;
								num4 = 5;
								result = (Result)data.AudioStatus__BackingField;
								array2 = (object[])2;
								array3 = (object[])(object)currentLobby.RTCRoomName;
								if (!flag31)
								{
									object[] array9 = default;
									bool flag32 = array9 == null;
									obj11 = 0;
									num4 = 5;
									result = (Result)data.AudioStatus__BackingField;
									array2 = (object[])2;
									array3 = (object[])(object)currentLobby.RTCRoomName;
									if (!flag32)
									{
										array3 = (object[])(object)currentLobby3.RTCRoomName;
										bool flag33 = currentLobby3.RTCRoomName == null;
										array2 = (object[])2;
										if (!flag33)
										{
											nint num9 = (nint)array9;
											// not recovered: Unmanaged memory load: [v535 @ X8_v42 (Il2CppClass<System.Object[]>)+40]
											array2 = (object[])0;
											// not recovered: Method not found @1833984
											bool flag34 = ex == null;
											enumerator = (List<System.__Canon>.Enumerator)0;
											obj11 = 0;
											num4 = 5;
											result = (Result)data.AudioStatus__BackingField;
											// not recovered: Unmanaged memory load: [v535 @ X8_v42 (Il2CppClass<System.Object[]>)+40]
											array5 = (object[])0;
											reference = ref data;
											if (flag34)
											{
												goto IL_1115;
											}
										}
										bool flag35 = array9.Length == 0;
										obj11 = 0;
										num4 = 5;
										result = (Result)data.AudioStatus__BackingField;
										reference = ref data;
										if (!flag35)
										{
											object obj19 = array9 + 32;
											obj19 = array3;
											// not recovered: Method not found @1833880
											reference = ref *(UpdateSendingCallbackInfo*)data.RoomName__BackingField;
											bool flag36 = (object)data.RoomName__BackingField == null;
											array2 = array3;
											if (!flag36)
											{
												nint num10 = (nint)array9;
												// not recovered: Unmanaged memory load: [v536 @ X8_v41 (Il2CppClass<System.Object[]>)+40]
												array2 = (object[])0;
												// not recovered: Method not found @1833984
												bool flag37 = ex == null;
												enumerator = (List<System.__Canon>.Enumerator)0;
												obj11 = 0;
												num4 = 5;
												result = (Result)data.AudioStatus__BackingField;
												// not recovered: Unmanaged memory load: [v536 @ X8_v41 (Il2CppClass<System.Object[]>)+40]
												array5 = (object[])0;
												if (flag37)
												{
													goto IL_1115;
												}
											}
											object obj20 = array9.Length & 0xFFFFFFFEL;
											bool flag38 = obj20 == null;
											obj11 = 0;
											num4 = 5;
											result = (Result)data.AudioStatus__BackingField;
											if (!flag38)
											{
												object obj21 = array9 + 40;
												obj21 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference);
												// not recovered: Method not found @1833880
												// not recovered: Unmanaged memory load: [3CE2E10]
												format3 = 0;
												args = array9;
												goto IL_12d9;
											}
										}
										goto IL_10d7;
									}
								}
							}
						}
					}
					goto IL_10c1;
				}
			}
		}
		goto IL_10d7;
		IL_0d3f:
		// not recovered: Unmanaged memory load: [v564 @ stack_-68_v11 (Epic.OnlineServices.Utf8String)+20]
		object obj22 = 0;
		// not recovered: Unmanaged memory load: [v564 @ stack_-68_v11 (Epic.OnlineServices.Utf8String)+20]
		bool flag39 = (nint)0 == 0;
		Utf8String utf8String5 = null;
		enumerator = enumerator3;
		obj17 = 0;
		enumerator4 = enumerator3;
		obj11 = 0;
		num4 = unchecked((nint)null);
		result = (Result)(int)(&enumerator);
		reference = ref data;
		array3 = (object[])66646016;
		if (flag39)
		{
			goto IL_1149;
		}
		object obj23 = data.AudioStatus__BackingField - 2;
		bool flag40 = obj23 == null;
		// not recovered: Unmanaged memory load: [v564 @ stack_-68_v11 (Epic.OnlineServices.Utf8String)+20]
		object obj24 = 0;
		// not recovered: Unmanaged memory load: [v564 @ stack_-68_v11 (Epic.OnlineServices.Utf8String)+20]
		bool flag41 = (nint)0 == 0;
		utf8String5 = null;
		enumerator = enumerator3;
		obj17 = 0;
		enumerator4 = enumerator3;
		obj11 = 0;
		num4 = unchecked((nint)null);
		result = (Result)(int)(&enumerator);
		reference = ref data;
		array3 = (object[])66646016;
		if (flag41)
		{
			goto IL_1157;
		}
		_ = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [3CE2448]
		object obj25 = 0;
		num4 = (nint)obj25;
		// not recovered: Method not found @1F2BC64
		object[] array10 = default;
		bool flag42 = array10 == null;
		utf8String5 = null;
		enumerator = enumerator3;
		obj17 = 0;
		enumerator4 = enumerator3;
		obj11 = 0;
		result = (Result)(int)(&enumerator);
		handle = (Handle)3;
		reference = ref data;
		if (flag42)
		{
			goto IL_1165;
		}
		Utf8String utf8String6 = default;
		bool flag43 = (object)utf8String6 == null;
		Handle handle2 = (Handle)3;
		IndexOutOfRangeException ex2 = default;
		if (!flag43)
		{
			nint num11 = (nint)array10;
			// not recovered: Unmanaged memory load: [v774 @ X8_v64 (Il2CppClass<System.Object[]>)+40]
			handle2 = (Handle)0;
			// not recovered: Method not found @1833984
			bool flag44 = ex2 == null;
			utf8String5 = null;
			enumerator = enumerator3;
			obj17 = 0;
			enumerator4 = enumerator3;
			obj11 = 0;
			result = (Result)(int)(&enumerator);
			// not recovered: Unmanaged memory load: [v774 @ X8_v64 (Il2CppClass<System.Object[]>)+40]
			handle = (Handle)0;
			reference = ref data;
			if (flag44)
			{
				goto IL_1181;
			}
		}
		bool flag45 = array10.Length == 0;
		utf8String5 = null;
		enumerator = enumerator3;
		obj17 = 0;
		enumerator4 = enumerator3;
		obj11 = 0;
		result = (Result)(int)(&enumerator);
		handle = handle2;
		reference = ref data;
		if (flag45)
		{
			goto IL_1173;
		}
		object obj26 = array10 + 32;
		obj26 = utf8String6;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE2E28]
		object format4 = 0;
		Debug.LogFormat((string)format4, array10);
		_Dirty = true;
		num4 = unchecked((nint)null);
		goto IL_12eb;
		IL_10f7:
		ex = new NullReferenceException();
		utf8String3 = utf8String4;
		array5 = array2;
		goto IL_1115;
		IL_12d9:
		Debug.LogErrorFormat((string)format3, args);
		return;
		IL_1149:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_1157;
		IL_1115:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex4 = new ArgumentNullException();
		handle = null;
		goto IL_1132;
		IL_12eb:
		// not recovered: Method not found @277284C
		utf8String5 = null;
		enumerator = enumerator3;
		obj17 = 0;
		enumerator4 = enumerator3;
		obj11 = 0;
		result = (Result)(int)(&enumerator);
		handle = null;
		ex4 = (ArgumentNullException)(&enumerator);
		object obj27 = 9;
		reference = ref data;
		bool flag46 = (object)utf8String5 == null;
		object obj28 = !flag46;
		utf8String3 = utf8String5;
		if (obj28 == null)
		{
			if ((nint)obj27 != 9)
			{
				bool flag47 = obj27 == null;
				object obj29 = !flag47;
				if (obj29 != null)
				{
					return;
				}
			}
			bool flag48 = obj4 == null;
			object obj30 = !flag48;
			if (obj30 == null)
			{
				return;
			}
			goto IL_022b;
		}
		goto IL_1132;
		IL_1157:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_1165;
		IL_10c1:
		NullReferenceException ex6 = new NullReferenceException();
		reference = ref data;
		goto IL_10d7;
		IL_10d7:
		IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
		utf8String4 = utf8String3;
		enumerator = (List<System.__Canon>.Enumerator)0;
		goto IL_10f7;
		IL_1173:
		ex2 = new IndexOutOfRangeException();
		goto IL_1181;
		IL_1132:
		// not recovered: Method not found @186C100
		utf8String5 = utf8String3;
		goto IL_1149;
		IL_022b:
		// not recovered: Indirect call: [v108 @ X23_v3 (System.Object)+18] (should have been resolved before IL gen)
		return;
		IL_1181:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex8 = new ArgumentNullException();
		Handle handle3 = null;
		ArgumentNullException ex9 = ex8;
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_1165:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_1173;
	}

	[Token(Token = "0x6000122")]
	[Address(RVA = "0x1C06FF8", Offset = "0x1C02FF8", Length = "0x884")]
	private unsafe void OnRTCRoomUpdateReceivingCompleted(ref UpdateReceivingCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		object obj = data.ClientData__BackingField;
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj2 = 0;
		Utf8String utf8String;
		Result result;
		if (data.ClientData__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CE2CE8]
			object obj3 = 0;
			result = (Result)obj3;
			object obj4 = ((obj != obj3) ? null : data.ClientData__BackingField);
			utf8String = (Utf8String)obj4;
		}
		else
		{
			utf8String = null;
		}
		List<System.__Canon>.Enumerator enumerator;
		Result result2 = default;
		object[] array2;
		object obj7;
		object[] args;
		string format3;
		string text3 = default;
		List<System.__Canon>.Enumerator enumerator3 = default;
		object obj48 = default;
		IndexOutOfRangeException ex = default;
		object[] array5;
		Handle handle;
		List<System.__Canon>.Enumerator enumerator4;
		object obj19;
		nint num2;
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj5 = 0;
			result = data.ResultCode__BackingField;
			// not recovered: Method not found @1833988
			object[] array = default;
			bool flag = array == null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			result2 = data.ResultCode__BackingField;
			array2 = (object[])(&result2);
			object[] array3 = (object[])66658304;
			if (flag)
			{
				goto IL_123d;
			}
			object[] array4 = default;
			bool flag2 = array4 == null;
			array2 = (object[])(&result2);
			if (!flag2)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v457 @ X8_v114 (Il2CppClass<System.Object[]>)+40]
				array2 = (object[])0;
				// not recovered: Method not found @1833984
				bool flag3 = ex == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				result2 = data.ResultCode__BackingField;
				// not recovered: Unmanaged memory load: [v457 @ X8_v114 (Il2CppClass<System.Object[]>)+40]
				array5 = (object[])0;
				if (flag3)
				{
					goto IL_1261;
				}
			}
			bool flag4 = array.Length == 0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			result2 = result;
			if (!flag4)
			{
				object obj6 = array + 32;
				obj6 = array4;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE2E58]
				object format = 0;
				Debug.LogErrorFormat((string)format, array);
				if ((object)utf8String != null)
				{
					// not recovered: Indirect call: v132.<Bytes>k__BackingField (System.Byte[]) (should have been resolved before IL gen)
				}
				return;
			}
		}
		else
		{
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CE2448]
			obj7 = 0;
			num2 = (nint)obj7;
			// not recovered: Method not found @1F2BC64
			object[] array6 = default;
			bool flag5 = array6 == null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			array2 = (object[])3;
			ref UpdateReceivingCallbackInfo reference = ref data;
			object[] array3 = array6;
			if (flag5)
			{
				goto IL_123d;
			}
			Utf8String utf8String2 = default;
			bool flag6 = (object)utf8String2 == null;
			array2 = (object[])3;
			if (!flag6)
			{
				nint num3 = (nint)array6;
				// not recovered: Unmanaged memory load: [v534 @ X8_v103 (Il2CppClass<System.Object[]>)+40]
				array2 = (object[])0;
				// not recovered: Method not found @1833984
				bool flag7 = ex == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				// not recovered: Unmanaged memory load: [v534 @ X8_v103 (Il2CppClass<System.Object[]>)+40]
				array5 = (object[])0;
				utf8String = utf8String2;
				reference = ref data;
				array3 = array6;
				if (flag7)
				{
					goto IL_1261;
				}
			}
			bool flag8 = array6.Length == 0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			utf8String = utf8String2;
			reference = ref data;
			array3 = array6;
			if (!flag8)
			{
				object obj8 = array6 + 32;
				obj8 = utf8String2;
				// not recovered: Method not found @1833880
				utf8String = data.RoomName__BackingField;
				bool flag9 = (object)data.RoomName__BackingField == null;
				array2 = (object[])(object)utf8String2;
				if (!flag9)
				{
					nint num4 = (nint)array6;
					// not recovered: Unmanaged memory load: [v591 @ X8_v102 (Il2CppClass<System.Object[]>)+40]
					array2 = (object[])0;
					// not recovered: Method not found @1833984
					bool flag10 = ex == null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					// not recovered: Unmanaged memory load: [v591 @ X8_v102 (Il2CppClass<System.Object[]>)+40]
					array5 = (object[])0;
					reference = ref data;
					array3 = array6;
					if (flag10)
					{
						goto IL_1261;
					}
				}
				object obj9 = array6.Length & 0xFFFFFFFEL;
				bool flag11 = obj9 == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				reference = ref data;
				array3 = array6;
				if (!flag11)
				{
					object obj10 = array6 + 40;
					obj10 = utf8String;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CDA688]
					object obj11 = 0;
					Result result3 = (Result)((data.AudioEnabled__BackingField ? 1 : 0) ^ 1);
					// not recovered: Method not found @1833988
					Utf8String utf8String3 = default;
					bool flag12 = (object)utf8String3 == null;
					array2 = (object[])(&result2);
					if (!flag12)
					{
						nint num5 = (nint)array6;
						// not recovered: Unmanaged memory load: [v592 @ X8_v101 (Il2CppClass<System.Object[]>)+40]
						array2 = (object[])0;
						// not recovered: Method not found @1833984
						bool flag13 = ex == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						result2 = result3;
						// not recovered: Unmanaged memory load: [v592 @ X8_v101 (Il2CppClass<System.Object[]>)+40]
						array5 = (object[])0;
						reference = ref data;
						array3 = array6;
						if (flag13)
						{
							goto IL_1261;
						}
					}
					bool flag14 = array6.Length < 2;
					object obj12 = !flag14;
					object obj13 = array6.Length - 2;
					bool flag15 = obj13 == null;
					object obj14 = ~obj12;
					object obj15 = obj14 | flag15;
					enumerator = (List<System.__Canon>.Enumerator)0;
					result2 = result3;
					reference = ref data;
					array3 = array6;
					if (obj15 == null)
					{
						object obj16 = array6 + 48;
						obj16 = utf8String3;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CE2E50]
						object format2 = 0;
						Debug.LogFormat((string)format2, array6);
						Lobby currentLobby = CurrentLobby;
						bool flag16 = CurrentLobby == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						num2 = unchecked((nint)null);
						result2 = result3;
						array2 = array6;
						reference = ref data;
						array3 = array6;
						if (!flag16)
						{
							// not recovered: Unmanaged memory load: [3CD87A0]
							object obj17 = 0;
							object obj18 = obj17;
							// not recovered: Unmanaged memory load: [v871 @ X0_v59+DC]
							result = Result.Success;
							string text = data.RoomName__BackingField;
							bool flag17 = currentLobby.RTCRoomName == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							num2 = unchecked((nint)null);
							result2 = result3;
							array2 = null;
							reference = ref data;
							array3 = (object[])(object)currentLobby.RTCRoomName;
							if (!flag17)
							{
								if (currentLobby.RTCRoomName.Equals(text, StringComparison.OrdinalIgnoreCase))
								{
									EOSManager.EOSSingleton instance = EOSManager.Instance;
									bool flag18 = instance == null;
									enumerator = (List<System.__Canon>.Enumerator)0;
									obj19 = 0;
									num2 = 5;
									result2 = result3;
									array2 = (object[])(object)text;
									if (!flag18)
									{
										object obj20 = 66646016;
										// not recovered: Unmanaged memory load: [3CD8890]
										object obj21 = 0;
										object obj22 = obj21;
										// not recovered: Unmanaged memory load: [v922 @ X0_v87+98]
										object obj23 = 0;
										// not recovered: Unmanaged memory load: [v924 @ X8_v49+10]
										if ((Handle)0 != data.LocalUserId__BackingField)
										{
											// not recovered: Unmanaged memory load: [3CD4F50]
											object obj24 = 0;
											object obj25 = obj24;
											// not recovered: Unmanaged memory load: [v938 @ X19_v22+38]
											object obj26 = 0;
											// not recovered: Unmanaged memory load: [v938 @ X19_v22+38]
											bool flag19 = (nint)0 == 0;
											object obj27 = !flag19;
											if (obj27 == null)
											{
												throw new ArgumentNullException();
											}
											object obj28 = obj26;
											// not recovered: Unmanaged memory load: [v962 @ X0_v147+98]
											object obj29 = 0;
											// not recovered: Unmanaged memory load: [3CE2E40]
											object obj30 = 0;
											args = (object[])obj29;
											format3 = (string)obj30;
											goto IL_1419;
										}
										bool flag20 = data.ParticipantId__BackingField == null;
										Lobby currentLobby2 = CurrentLobby;
										if (flag20)
										{
											bool flag21 = CurrentLobby == null;
											enumerator = (List<System.__Canon>.Enumerator)0;
											obj19 = 0;
											num2 = unchecked((nint)null);
											result2 = result3;
											array2 = null;
											if (!flag21)
											{
												// not recovered: Unmanaged memory load: [3CE2B50]
												object obj31 = 0;
												object obj32 = obj31;
												// not recovered: Unmanaged memory load: [v982 @ X0_v111+DC]
												result = Result.Success;
												// not recovered: Unmanaged memory load: [v982 @ X0_v111+98]
												object obj33 = 0;
												// not recovered: Unmanaged memory load: [v984 @ X8_v63+58]
												Predicate<System.__Canon> predicate = (Predicate<System.__Canon>)0;
												// not recovered: Unmanaged memory load: [v984 @ X8_v63+58]
												bool flag22 = (nint)0 == 0;
												object obj34 = !flag22;
												obj19 = 0;
												num2 = unchecked((nint)null);
												array2 = null;
												if (obj34 == null)
												{
													// not recovered: Unmanaged memory load: [3CE2430]
													object obj35 = 0;
													object obj36 = default;
													Predicate<System.__Canon> predicate2 = new Predicate<System.__Canon>(obj33, (IntPtr)obj36);
													// not recovered: Unmanaged memory load: [3CE2E30]
													obj36 = 0;
													object obj37 = obj31;
													// not recovered: Unmanaged memory load: [v1014 @ X8_v89+98]
													result = Result.Success;
													// not recovered: Unmanaged memory load: [v1014 @ X8_v89+98]
													object obj38 = (nint)0 + (nint)88;
													// not recovered: Method not found @1833880
													obj19 = 0;
													num2 = (nint)obj36;
													array2 = (object[])(object)predicate2;
													predicate = predicate2;
												}
												bool flag23 = currentLobby2.Members == null;
												enumerator = (List<System.__Canon>.Enumerator)0;
												result2 = result3;
												if (!flag23)
												{
													System.__Canon _Canon = ((List<System.__Canon>)(object)currentLobby2.Members).Find(predicate);
													if (_Canon != null)
													{
														// not recovered: Unmanaged memory load: [v419 @ X0_v114 (System.__Canon)+20]
														object obj39 = 0;
														// not recovered: Unmanaged memory load: [v419 @ X0_v114 (System.__Canon)+20]
														bool flag24 = (nint)0 == 0;
														enumerator = (List<System.__Canon>.Enumerator)0;
														num2 = unchecked((nint)null);
														result2 = result3;
														array2 = (object[])(object)predicate;
														if (flag24)
														{
															goto IL_123d;
														}
														_ = 0;
													}
													Lobby currentLobby3 = CurrentLobby;
													bool flag25 = CurrentLobby == null;
													enumerator = (List<System.__Canon>.Enumerator)0;
													num2 = unchecked((nint)null);
													result2 = result3;
													array2 = (object[])(object)predicate;
													if (!flag25)
													{
														result = (Result)((data.AudioEnabled__BackingField ? 1 : 0) ^ 1);
														currentLobby3.IsLocalUserDeafened = (byte)result != 0;
														_Dirty = true;
														EOSManager.EOSSingleton instance2 = EOSManager.Instance;
														bool flag26 = instance2 == null;
														enumerator = (List<System.__Canon>.Enumerator)0;
														num2 = unchecked((nint)null);
														result2 = result3;
														array2 = (object[])(object)predicate;
														if (!flag26)
														{
															// not recovered: Unmanaged memory load: [v94 @ X26_v12+ABA]
															bool flag27 = (nint)0 == 0;
															object obj40 = !flag27;
															if (obj40 == null)
															{
																_ = 1;
															}
															object obj41 = obj21;
															// not recovered: Unmanaged memory load: [v1049 @ X0_v119+98]
															object obj42 = 0;
															num2 = (nint)obj7;
															// not recovered: Method not found @1F2BC64
															bool flag28 = CurrentLobby == null;
															enumerator = (List<System.__Canon>.Enumerator)0;
															result2 = result3;
															array2 = (object[])3;
															if (!flag28)
															{
																// not recovered: Method not found @1833988
																// not recovered: Unmanaged memory load: [3CE2E38]
																object format4 = 0;
																object arg = default;
																object arg2 = default;
																string format5 = string.Format((string)format4, arg, arg2);
																// not recovered: Unmanaged memory load: [3CD4F50]
																object obj43 = 0;
																object obj44 = obj43;
																// not recovered: Unmanaged memory load: [v218 @ X20_v17+38]
																object obj45 = 0;
																// not recovered: Unmanaged memory load: [v218 @ X20_v17+38]
																bool flag29 = (nint)0 == 0;
																object obj46 = !flag29;
																if (obj46 == null)
																{
																	throw new ArgumentNullException();
																}
																object obj47 = obj45;
																// not recovered: Unmanaged memory load: [v1096 @ X0_v128+98]
																object args2 = 0;
																Debug.LogFormat(format5, (object[])args2);
																return;
															}
														}
													}
												}
											}
										}
										else
										{
											bool flag30 = CurrentLobby == null;
											enumerator = (List<System.__Canon>.Enumerator)0;
											obj19 = 0;
											num2 = unchecked((nint)null);
											result2 = result3;
											array2 = null;
											if (!flag30)
											{
												bool flag31 = currentLobby2.Members == null;
												enumerator = (List<System.__Canon>.Enumerator)0;
												obj19 = 0;
												num2 = unchecked((nint)null);
												result2 = result3;
												array2 = null;
												if (!flag31)
												{
													List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)currentLobby2.Members).GetEnumerator();
													num2 = unchecked((nint)null);
													string text2 = default;
													while (true)
													{
														bool flag32 = enumerator.MoveNext();
														bool flag33 = !flag32;
														obj19 = 0;
														result = (Result)(int)(&enumerator);
														if (flag33)
														{
															break;
														}
														bool flag34 = text2 == null;
														text3 = null;
														enumerator = enumerator3;
														obj48 = 0;
														enumerator4 = enumerator3;
														obj19 = 0;
														result2 = (Result)(int)(&enumerator);
														handle = null;
														result = (Result)(int)(&enumerator);
														if (!flag34)
														{
															handle = data.ParticipantId__BackingField;
															bool flag35 = (Handle)text2._stringLength != data.ParticipantId__BackingField;
															bool flag36 = !flag35;
															object obj49 = !flag36;
															num2 = unchecked((nint)null);
															if (obj49 != null)
															{
																continue;
															}
															goto IL_1030;
														}
														goto IL_1286;
													}
													goto IL_14f1;
												}
											}
										}
									}
								}
								else
								{
									// not recovered: Unknown call target operand: "SzArrayNew"
									Lobby currentLobby4 = CurrentLobby;
									bool flag37 = CurrentLobby == null;
									enumerator = (List<System.__Canon>.Enumerator)0;
									obj19 = 0;
									num2 = 5;
									result2 = result3;
									array2 = (object[])2;
									reference = ref data;
									array3 = (object[])(object)currentLobby.RTCRoomName;
									if (!flag37)
									{
										object[] array7 = default;
										bool flag38 = array7 == null;
										enumerator = (List<System.__Canon>.Enumerator)0;
										obj19 = 0;
										num2 = 5;
										result2 = result3;
										array2 = (object[])2;
										reference = ref data;
										array3 = (object[])(object)currentLobby.RTCRoomName;
										if (!flag38)
										{
											array3 = (object[])(object)currentLobby4.RTCRoomName;
											bool flag39 = currentLobby4.RTCRoomName == null;
											array2 = (object[])2;
											if (!flag39)
											{
												nint num6 = (nint)array7;
												// not recovered: Unmanaged memory load: [v593 @ X8_v42 (Il2CppClass<System.Object[]>)+40]
												array2 = (object[])0;
												// not recovered: Method not found @1833984
												bool flag40 = ex == null;
												enumerator = (List<System.__Canon>.Enumerator)0;
												obj19 = 0;
												num2 = 5;
												result2 = result3;
												// not recovered: Unmanaged memory load: [v593 @ X8_v42 (Il2CppClass<System.Object[]>)+40]
												array5 = (object[])0;
												reference = ref data;
												if (flag40)
												{
													goto IL_1261;
												}
											}
											bool flag41 = array7.Length == 0;
											enumerator = (List<System.__Canon>.Enumerator)0;
											obj19 = 0;
											num2 = 5;
											result2 = result3;
											reference = ref data;
											if (!flag41)
											{
												object obj50 = array7 + 32;
												obj50 = array3;
												// not recovered: Method not found @1833880
												reference = ref *(UpdateReceivingCallbackInfo*)data.RoomName__BackingField;
												bool flag42 = (object)data.RoomName__BackingField == null;
												array2 = array3;
												if (!flag42)
												{
													nint num7 = (nint)array7;
													// not recovered: Unmanaged memory load: [v594 @ X8_v41 (Il2CppClass<System.Object[]>)+40]
													array2 = (object[])0;
													// not recovered: Method not found @1833984
													bool flag43 = ex == null;
													enumerator = (List<System.__Canon>.Enumerator)0;
													obj19 = 0;
													num2 = 5;
													result2 = result3;
													// not recovered: Unmanaged memory load: [v594 @ X8_v41 (Il2CppClass<System.Object[]>)+40]
													array5 = (object[])0;
													if (flag43)
													{
														goto IL_1261;
													}
												}
												object obj51 = array7.Length & 0xFFFFFFFEL;
												bool flag44 = obj51 == null;
												enumerator = (List<System.__Canon>.Enumerator)0;
												obj19 = 0;
												num2 = 5;
												result2 = result3;
												if (!flag44)
												{
													object obj52 = array7 + 40;
													obj52 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference);
													// not recovered: Method not found @1833880
													// not recovered: Unmanaged memory load: [3CE2E48]
													object obj53 = 0;
													format3 = (string)obj53;
													args = array7;
													goto IL_1419;
												}
											}
											goto IL_124b;
										}
									}
								}
							}
						}
						goto IL_123d;
					}
				}
			}
		}
		goto IL_124b;
		IL_14f1:
		// not recovered: Method not found @277284C
		text3 = null;
		enumerator = enumerator3;
		obj48 = 0;
		enumerator4 = enumerator3;
		result2 = (Result)(int)(&enumerator);
		array2 = null;
		Result result4 = (Result)(int)(&enumerator);
		goto IL_1211;
		IL_1294:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_12a2;
		IL_124b:
		ex = new IndexOutOfRangeException();
		array5 = array2;
		goto IL_1261;
		IL_12b0:
		NullReferenceException ex3 = new NullReferenceException();
		object obj54;
		NullReferenceException ex4;
		if ((nint)handle == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			text3 = (string)1;
			obj54 = obj48;
		}
		else
		{
			bool flag45 = (nint)handle != 1;
			ex4 = ex3;
			if (flag45)
			{
				goto IL_156f;
			}
			// not recovered: Method not found @3AE3D70
			object obj55 = default;
			obj54 = obj55;
			// not recovered: Method not found @3AE3D80
			obj48 = obj55;
		}
		// not recovered: Method not found @277284C
		bool flag46 = obj54 == null;
		array2 = null;
		result4 = result2;
		if (flag46)
		{
			goto IL_1211;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		handle = null;
		ex4 = (NullReferenceException)(object)ex5;
		goto IL_156f;
		IL_1261:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex6 = new ArgumentNullException();
		text3 = text3;
		handle = null;
		goto IL_1286;
		IL_1419:
		Debug.LogErrorFormat(format3, args);
		return;
		IL_1286:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_1294;
		IL_12a2:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_12b0;
		IL_123d:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_124b;
		IL_1211:
		if (text3 == null)
		{
			return;
		}
		// not recovered: Method not found @186C100
		goto IL_123d;
		IL_156f:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_1030:
		// not recovered: Unmanaged memory load: [v549 @ stack_-88_v9 (System.String)+20]
		object obj56 = 0;
		// not recovered: Unmanaged memory load: [v549 @ stack_-88_v9 (System.String)+20]
		bool flag47 = (nint)0 == 0;
		text3 = null;
		enumerator = enumerator3;
		obj48 = 0;
		enumerator4 = enumerator3;
		obj19 = 0;
		num2 = unchecked((nint)null);
		result2 = (Result)(int)(&enumerator);
		result = (Result)(int)(&enumerator);
		if (flag47)
		{
			goto IL_1294;
		}
		_ = 0;
		// not recovered: Unmanaged memory load: [v549 @ stack_-88_v9 (System.String)+20]
		object obj57 = 0;
		// not recovered: Unmanaged memory load: [v549 @ stack_-88_v9 (System.String)+20]
		bool flag48 = (nint)0 == 0;
		text3 = null;
		enumerator = enumerator3;
		obj48 = 0;
		enumerator4 = enumerator3;
		obj19 = 0;
		num2 = unchecked((nint)null);
		result2 = (Result)(int)(&enumerator);
		result = (Result)(int)(&enumerator);
		if (flag48)
		{
			goto IL_12a2;
		}
		num2 = (nint)obj7;
		result = (Result)((data.AudioEnabled__BackingField ? 1 : 0) ^ 1);
		// not recovered: Method not found @1F2BC64
		// not recovered: Unmanaged memory load: [v549 @ stack_-88_v9 (System.String)+20]
		bool flag49 = (nint)0 == 0;
		text3 = null;
		enumerator = enumerator3;
		obj48 = 0;
		enumerator4 = enumerator3;
		obj19 = 0;
		result2 = (Result)(int)(&enumerator);
		handle = (Handle)3;
		if (flag49)
		{
			goto IL_12b0;
		}
		// not recovered: Method not found @1833988
		// not recovered: Unmanaged memory load: [3CE2E60]
		object format6 = 0;
		object arg3 = default;
		object arg4 = default;
		string format7 = string.Format((string)format6, arg3, arg4);
		ArgumentNullException args3 = new ArgumentNullException();
		Debug.LogFormat(format7, (object[])(object)args3);
		_Dirty = true;
		obj19 = 0;
		num2 = unchecked((nint)null);
		goto IL_14f1;
	}

	[Token(Token = "0x6000123")]
	[Address(RVA = "0x1C0787C", Offset = "0x1C0387C", Length = "0x1DC")]
	public unsafe void UpdateBlockStatusForRTCParticipant(ProductUserId targetUserId, bool status, OnLobbyCallback blockRTCParticipantComplete)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		RTCInterface eOSRTCInterface = instance.GetEOSRTCInterface();
		RTCAudioInterface audioInterface = eOSRTCInterface.GetAudioInterface();
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v172 @ X0_v14+98]
		object obj3 = 0;
		// not recovered: Method not found @1833880
		Lobby currentLobby = CurrentLobby;
		// not recovered: Unmanaged memory load: [3CE2E70]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CE2E68]
		object obj5 = 0;
		Utf8String utf8String = currentLobby.RTCRoomName;
		BlockParticipantOptions blockParticipantOptions = default;
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref blockParticipantOptions, 8));
		// not recovered: Method not found @1833880
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref blockParticipantOptions, 16));
		// not recovered: Method not found @1833880
		OnBlockParticipantCallback completionDelegate = new OnBlockParticipantCallback(this, (IntPtr)obj5);
		BlockParticipantOptions options = default;
		eOSRTCInterface.BlockParticipant(ref options, blockRTCParticipantComplete, completionDelegate);
	}

	[Token(Token = "0x6000124")]
	[Address(RVA = "0x1C07A58", Offset = "0x1C03A58", Length = "0x744")]
	private unsafe void OnRTCBlockParticipantCompleted(ref BlockParticipantCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		object obj = data.ClientData__BackingField;
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj2 = 0;
		object obj4;
		if (data.ClientData__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CE2CE8]
			object obj3 = 0;
			obj4 = ((obj != obj3) ? null : data.ClientData__BackingField);
		}
		else
		{
			obj4 = null;
		}
		Result result = default;
		object[] array2;
		List<System.__Canon>.Enumerator enumerator = default;
		object format3;
		object[] args;
		object[] array9 = default;
		object[] array10;
		List<System.__Canon>.Enumerator enumerator3 = default;
		nint num2;
		NullReferenceException ex = default;
		object[] array5;
		object obj23;
		List<System.__Canon>.Enumerator enumerator4;
		object obj17;
		ref BlockParticipantCallbackInfo reference;
		Handle handle;
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			bool flag = array == null;
			result = data.ResultCode__BackingField;
			array2 = (object[])(&result);
			object[] array3 = (object[])66658304;
			if (flag)
			{
				goto IL_1175;
			}
			object[] array4 = default;
			bool flag2 = array4 == null;
			array2 = (object[])(&result);
			if (!flag2)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v398 @ X8_v94 (Il2CppClass<System.Object[]>)+40]
				array2 = (object[])0;
				// not recovered: Method not found @1833984
				bool flag3 = ex == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				result = data.ResultCode__BackingField;
				// not recovered: Unmanaged memory load: [v398 @ X8_v94 (Il2CppClass<System.Object[]>)+40]
				array5 = (object[])0;
				reference = ref data;
				if (flag3)
				{
					goto IL_11c9;
				}
			}
			bool flag4 = array.Length == 0;
			result = data.ResultCode__BackingField;
			reference = ref data;
			if (!flag4)
			{
				object obj6 = array + 32;
				obj6 = array4;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE2E90]
				object format = 0;
				Debug.LogErrorFormat((string)format, array);
				bool flag5 = obj4 == null;
				reference = ref data;
				if (!flag5)
				{
					goto IL_022b;
				}
				return;
			}
		}
		else
		{
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CE2860]
			object obj7 = 0;
			num2 = (nint)obj7;
			// not recovered: Method not found @1F2BB34
			object[] array6 = default;
			bool flag6 = array6 == null;
			array2 = (object[])3;
			object[] array3 = array6;
			if (flag6)
			{
				goto IL_1175;
			}
			Utf8String utf8String = default;
			bool flag7 = (object)utf8String == null;
			array2 = (object[])3;
			Utf8String utf8String2;
			if (!flag7)
			{
				nint num3 = (nint)array6;
				// not recovered: Unmanaged memory load: [v477 @ X8_v82 (Il2CppClass<System.Object[]>)+40]
				array2 = (object[])0;
				// not recovered: Method not found @1833984
				bool flag8 = ex == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				utf8String2 = utf8String;
				// not recovered: Unmanaged memory load: [v477 @ X8_v82 (Il2CppClass<System.Object[]>)+40]
				array5 = (object[])0;
				reference = ref data;
				array3 = array6;
				if (flag8)
				{
					goto IL_11c9;
				}
			}
			bool flag9 = array6.Length == 0;
			utf8String2 = utf8String;
			reference = ref data;
			array3 = array6;
			if (!flag9)
			{
				object obj8 = array6 + 32;
				obj8 = utf8String;
				// not recovered: Method not found @1833880
				utf8String2 = data.RoomName__BackingField;
				bool flag10 = (object)data.RoomName__BackingField == null;
				array2 = (object[])(object)utf8String;
				if (!flag10)
				{
					nint num4 = (nint)array6;
					// not recovered: Unmanaged memory load: [v579 @ X8_v81 (Il2CppClass<System.Object[]>)+40]
					array2 = (object[])0;
					// not recovered: Method not found @1833984
					bool flag11 = ex == null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					// not recovered: Unmanaged memory load: [v579 @ X8_v81 (Il2CppClass<System.Object[]>)+40]
					array5 = (object[])0;
					reference = ref data;
					array3 = array6;
					if (flag11)
					{
						goto IL_11c9;
					}
				}
				object obj9 = array6.Length & 0xFFFFFFFEL;
				bool flag12 = obj9 == null;
				reference = ref data;
				array3 = array6;
				if (!flag12)
				{
					object obj10 = array6 + 40;
					obj10 = utf8String2;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CDA688]
					object obj11 = 0;
					// not recovered: Method not found @1833988
					Utf8String utf8String3 = default;
					bool flag13 = (object)utf8String3 == null;
					array2 = (object[])(&result);
					if (!flag13)
					{
						nint num5 = (nint)array6;
						// not recovered: Unmanaged memory load: [v580 @ X8_v80 (Il2CppClass<System.Object[]>)+40]
						array2 = (object[])0;
						// not recovered: Method not found @1833984
						bool flag14 = ex == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						utf8String2 = utf8String3;
						result = (data.Blocked__BackingField ? Result.NoConnection : Result.Success);
						// not recovered: Unmanaged memory load: [v580 @ X8_v80 (Il2CppClass<System.Object[]>)+40]
						array5 = (object[])0;
						reference = ref data;
						array3 = array6;
						if (flag14)
						{
							goto IL_11c9;
						}
					}
					bool flag15 = array6.Length < 2;
					object obj12 = !flag15;
					object obj13 = array6.Length - 2;
					bool flag16 = obj13 == null;
					object obj14 = ~obj12;
					object obj15 = obj14 | flag16;
					utf8String2 = utf8String3;
					result = (data.Blocked__BackingField ? Result.NoConnection : Result.Success);
					reference = ref data;
					array3 = array6;
					if (obj15 == null)
					{
						object obj16 = array6 + 48;
						obj16 = utf8String3;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CE2E98]
						object format2 = 0;
						Debug.LogFormat((string)format2, array6);
						Lobby currentLobby = CurrentLobby;
						bool flag17 = CurrentLobby == null;
						utf8String2 = utf8String3;
						num2 = unchecked((nint)null);
						result = (data.Blocked__BackingField ? Result.NoConnection : Result.Success);
						array2 = array6;
						array3 = array6;
						if (!flag17)
						{
							utf8String2 = data.RoomName__BackingField;
							string text = data.RoomName__BackingField;
							bool flag18 = currentLobby.RTCRoomName == null;
							num2 = unchecked((nint)null);
							result = (data.Blocked__BackingField ? Result.NoConnection : Result.Success);
							array2 = null;
							array3 = (object[])(object)currentLobby.RTCRoomName;
							if (!flag18)
							{
								if (currentLobby.RTCRoomName.Equals(text, StringComparison.OrdinalIgnoreCase))
								{
									EOSManager.EOSSingleton instance = EOSManager.Instance;
									bool flag19 = instance == null;
									obj17 = 0;
									num2 = 5;
									result = (data.Blocked__BackingField ? Result.NoConnection : Result.Success);
									array2 = (object[])(object)text;
									if (!flag19)
									{
										// not recovered: Unmanaged memory load: [3CD8890]
										utf8String2 = (Utf8String)0;
										nint num6 = (nint)utf8String2;
										// not recovered: Unmanaged memory load: [v910 @ X0_v91 (Il2CppClass<Epic.OnlineServices.Utf8String>)+98]
										object obj18 = 0;
										// not recovered: Unmanaged memory load: [v382 @ X8_v51+10]
										if ((Handle)0 != data.LocalUserId__BackingField)
										{
											// not recovered: Unknown call target operand: "SzArrayNew"
											EOSManager.EOSSingleton instance2 = EOSManager.Instance;
											bool flag20 = instance2 == null;
											obj17 = 0;
											num2 = unchecked((nint)null);
											result = (data.Blocked__BackingField ? Result.NoConnection : Result.Success);
											array2 = (object[])2;
											array3 = (object[])66646016;
											if (!flag20)
											{
												nint num7 = (nint)utf8String2;
												// not recovered: Unmanaged memory load: [v962 @ X0_v120 (Il2CppClass<Epic.OnlineServices.Utf8String>)+98]
												object obj19 = 0;
												// not recovered: Unmanaged memory load: [3CE2448]
												utf8String2 = (Utf8String)0;
												num2 = (nint)utf8String2;
												// not recovered: Method not found @1F2BC64
												object[] array7 = default;
												bool flag21 = array7 == null;
												obj17 = 0;
												result = (data.Blocked__BackingField ? Result.NoConnection : Result.Success);
												array2 = (object[])3;
												array3 = (object[])66646016;
												if (!flag21)
												{
													object[] array8 = default;
													bool flag22 = array8 == null;
													array2 = (object[])3;
													if (!flag22)
													{
														nint num8 = (nint)array7;
														// not recovered: Unmanaged memory load: [v581 @ X8_v77 (Il2CppClass<System.Object[]>)+40]
														array2 = (object[])0;
														// not recovered: Method not found @1833984
														bool flag23 = ex == null;
														enumerator = (List<System.__Canon>.Enumerator)0;
														obj17 = 0;
														result = (data.Blocked__BackingField ? Result.NoConnection : Result.Success);
														// not recovered: Unmanaged memory load: [v581 @ X8_v77 (Il2CppClass<System.Object[]>)+40]
														array5 = (object[])0;
														reference = ref data;
														if (flag23)
														{
															goto IL_11c9;
														}
													}
													bool flag24 = array7.Length == 0;
													obj17 = 0;
													result = (data.Blocked__BackingField ? Result.NoConnection : Result.Success);
													reference = ref data;
													if (!flag24)
													{
														object obj20 = array7 + 32;
														obj20 = array8;
														// not recovered: Method not found @1833880
														num2 = (nint)utf8String2;
														// not recovered: Method not found @1F2BC64
														ref BlockParticipantCallbackInfo reference2 = default;
														bool flag25 = System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2) == null;
														array2 = (object[])3;
														if (!flag25)
														{
															nint num9 = (nint)array7;
															// not recovered: Unmanaged memory load: [v582 @ X8_v76 (Il2CppClass<System.Object[]>)+40]
															array2 = (object[])0;
															// not recovered: Method not found @1833984
															bool flag26 = ex == null;
															enumerator = (List<System.__Canon>.Enumerator)0;
															obj17 = 0;
															result = (data.Blocked__BackingField ? Result.NoConnection : Result.Success);
															// not recovered: Unmanaged memory load: [v582 @ X8_v76 (Il2CppClass<System.Object[]>)+40]
															array5 = (object[])0;
															reference = ref reference2;
															if (flag26)
															{
																goto IL_11c9;
															}
														}
														object obj21 = array7.Length & 0xFFFFFFFEL;
														bool flag27 = obj21 == null;
														obj17 = 0;
														result = (data.Blocked__BackingField ? Result.NoConnection : Result.Success);
														reference = ref reference2;
														if (!flag27)
														{
															object obj22 = array7 + 40;
															obj22 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2);
															// not recovered: Method not found @1833880
															// not recovered: Unmanaged memory load: [3CE2E88]
															format3 = 0;
															args = array7;
															goto IL_137f;
														}
													}
													goto IL_118b;
												}
											}
										}
										else
										{
											Lobby currentLobby2 = CurrentLobby;
											bool flag28 = CurrentLobby == null;
											obj17 = 0;
											num2 = unchecked((nint)null);
											result = (data.Blocked__BackingField ? Result.NoConnection : Result.Success);
											array2 = (object[])(object)data.LocalUserId__BackingField;
											array3 = (object[])66646016;
											if (!flag28)
											{
												bool flag29 = currentLobby2.Members == null;
												obj17 = 0;
												num2 = unchecked((nint)null);
												result = (data.Blocked__BackingField ? Result.NoConnection : Result.Success);
												array2 = (object[])(object)data.LocalUserId__BackingField;
												array3 = (object[])66646016;
												if (!flag29)
												{
													List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)currentLobby2.Members).GetEnumerator();
													num2 = unchecked((nint)null);
													array3 = (object[])66646016;
													while (enumerator.MoveNext())
													{
														bool flag30 = array9 == null;
														array10 = null;
														enumerator = enumerator3;
														obj23 = 0;
														enumerator4 = enumerator3;
														obj17 = 0;
														result = (Result)(int)(&enumerator);
														array2 = null;
														reference = ref data;
														if (!flag30)
														{
															handle = data.ParticipantId__BackingField;
															// not recovered: Unmanaged memory load: [v606 @ stack_-68_v10 (System.Object[])+10]
															bool flag31 = (Handle)0 != data.ParticipantId__BackingField;
															bool flag32 = !flag31;
															object obj24 = !flag32;
															num2 = unchecked((nint)null);
															if (obj24 != null)
															{
																continue;
															}
															goto IL_0e95;
														}
														goto IL_11ab;
													}
													goto IL_1391;
												}
											}
										}
									}
								}
								else
								{
									// not recovered: Unknown call target operand: "SzArrayNew"
									Lobby currentLobby3 = CurrentLobby;
									bool flag33 = CurrentLobby == null;
									obj17 = 0;
									num2 = 5;
									result = (data.Blocked__BackingField ? Result.NoConnection : Result.Success);
									array2 = (object[])2;
									array3 = (object[])(object)currentLobby.RTCRoomName;
									if (!flag33)
									{
										object[] array11 = default;
										bool flag34 = array11 == null;
										obj17 = 0;
										num2 = 5;
										result = (data.Blocked__BackingField ? Result.NoConnection : Result.Success);
										array2 = (object[])2;
										array3 = (object[])(object)currentLobby.RTCRoomName;
										if (!flag34)
										{
											array3 = (object[])(object)currentLobby3.RTCRoomName;
											bool flag35 = currentLobby3.RTCRoomName == null;
											array2 = (object[])2;
											if (!flag35)
											{
												nint num10 = (nint)array11;
												// not recovered: Unmanaged memory load: [v583 @ X8_v44 (Il2CppClass<System.Object[]>)+40]
												array2 = (object[])0;
												// not recovered: Method not found @1833984
												bool flag36 = ex == null;
												enumerator = (List<System.__Canon>.Enumerator)0;
												obj17 = 0;
												num2 = 5;
												result = (data.Blocked__BackingField ? Result.NoConnection : Result.Success);
												// not recovered: Unmanaged memory load: [v583 @ X8_v44 (Il2CppClass<System.Object[]>)+40]
												array5 = (object[])0;
												reference = ref data;
												if (flag36)
												{
													goto IL_11c9;
												}
											}
											bool flag37 = array11.Length == 0;
											obj17 = 0;
											num2 = 5;
											result = (data.Blocked__BackingField ? Result.NoConnection : Result.Success);
											reference = ref data;
											if (!flag37)
											{
												object obj25 = array11 + 32;
												obj25 = array3;
												// not recovered: Method not found @1833880
												reference = ref *(BlockParticipantCallbackInfo*)data.RoomName__BackingField;
												bool flag38 = (object)data.RoomName__BackingField == null;
												array2 = array3;
												if (!flag38)
												{
													nint num11 = (nint)array11;
													// not recovered: Unmanaged memory load: [v584 @ X8_v43 (Il2CppClass<System.Object[]>)+40]
													array2 = (object[])0;
													// not recovered: Method not found @1833984
													bool flag39 = ex == null;
													enumerator = (List<System.__Canon>.Enumerator)0;
													obj17 = 0;
													num2 = 5;
													result = (data.Blocked__BackingField ? Result.NoConnection : Result.Success);
													// not recovered: Unmanaged memory load: [v584 @ X8_v43 (Il2CppClass<System.Object[]>)+40]
													array5 = (object[])0;
													if (flag39)
													{
														goto IL_11c9;
													}
												}
												object obj26 = array11.Length & 0xFFFFFFFEL;
												bool flag40 = obj26 == null;
												obj17 = 0;
												num2 = 5;
												result = (data.Blocked__BackingField ? Result.NoConnection : Result.Success);
												if (!flag40)
												{
													object obj27 = array11 + 40;
													obj27 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference);
													// not recovered: Method not found @1833880
													// not recovered: Unmanaged memory load: [3CE2E80]
													format3 = 0;
													args = array11;
													goto IL_137f;
												}
											}
											goto IL_118b;
										}
									}
								}
							}
						}
						goto IL_1175;
					}
				}
			}
		}
		goto IL_118b;
		IL_11e6:
		// not recovered: Method not found @186C100
		object[] array12 = array9;
		goto IL_11fd;
		IL_022b:
		// not recovered: Indirect call: [v109 @ X23_v3 (System.Object)+18] (should have been resolved before IL gen)
		return;
		IL_137f:
		Debug.LogErrorFormat((string)format3, args);
		return;
		IL_0e95:
		object obj28 = array9[0];
		bool flag41 = array9[0] == null;
		array12 = null;
		enumerator = enumerator3;
		obj23 = 0;
		enumerator4 = enumerator3;
		obj17 = 0;
		num2 = unchecked((nint)null);
		result = (Result)(int)(&enumerator);
		reference = ref data;
		if (flag41)
		{
			goto IL_11fd;
		}
		_ = data.Blocked__BackingField;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [3CE2448]
		object obj29 = 0;
		num2 = (nint)obj29;
		// not recovered: Method not found @1F2BC64
		object[] array13 = default;
		bool flag42 = array13 == null;
		array12 = null;
		enumerator = enumerator3;
		obj23 = 0;
		enumerator4 = enumerator3;
		obj17 = 0;
		result = (Result)(int)(&enumerator);
		handle = (Handle)3;
		reference = ref data;
		if (flag42)
		{
			goto IL_120b;
		}
		Utf8String utf8String4 = default;
		bool flag43 = (object)utf8String4 == null;
		Handle handle2 = (Handle)3;
		IndexOutOfRangeException ex2 = default;
		if (!flag43)
		{
			nint num12 = (nint)array13;
			// not recovered: Unmanaged memory load: [v777 @ X8_v65 (Il2CppClass<System.Object[]>)+40]
			handle2 = (Handle)0;
			// not recovered: Method not found @1833984
			bool flag44 = ex2 == null;
			array12 = null;
			enumerator = enumerator3;
			obj23 = 0;
			enumerator4 = enumerator3;
			obj17 = 0;
			result = (Result)(int)(&enumerator);
			// not recovered: Unmanaged memory load: [v777 @ X8_v65 (Il2CppClass<System.Object[]>)+40]
			handle = (Handle)0;
			reference = ref data;
			if (flag44)
			{
				goto IL_1227;
			}
		}
		bool flag45 = array13.Length == 0;
		array12 = null;
		enumerator = enumerator3;
		obj23 = 0;
		enumerator4 = enumerator3;
		obj17 = 0;
		result = (Result)(int)(&enumerator);
		handle = handle2;
		reference = ref data;
		if (flag45)
		{
			goto IL_1219;
		}
		object obj30 = array13 + 32;
		obj30 = utf8String4;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CE2E78]
		object format4 = 0;
		Debug.LogFormat((string)format4, array13);
		_Dirty = true;
		num2 = unchecked((nint)null);
		goto IL_1391;
		IL_11fd:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_120b;
		IL_11ab:
		ex = new NullReferenceException();
		array9 = array10;
		array5 = array2;
		goto IL_11c9;
		IL_118b:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		array10 = array9;
		enumerator = (List<System.__Canon>.Enumerator)0;
		goto IL_11ab;
		IL_1219:
		ex2 = new IndexOutOfRangeException();
		goto IL_1227;
		IL_1227:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex5 = new ArgumentNullException();
		Handle handle3 = null;
		ArgumentNullException ex6 = ex5;
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_120b:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_1219;
		IL_1391:
		// not recovered: Method not found @277284C
		array12 = null;
		enumerator = enumerator3;
		obj23 = 0;
		enumerator4 = enumerator3;
		obj17 = 0;
		result = (Result)(int)(&enumerator);
		handle = null;
		ArgumentNullException ex8 = (ArgumentNullException)(&enumerator);
		object obj31 = 9;
		reference = ref data;
		bool flag46 = array12 == null;
		object obj32 = !flag46;
		array9 = array12;
		if (obj32 == null)
		{
			if ((nint)obj31 != 9)
			{
				bool flag47 = obj31 == null;
				object obj33 = !flag47;
				if (obj33 != null)
				{
					return;
				}
			}
			bool flag48 = obj4 == null;
			object obj34 = !flag48;
			if (obj34 == null)
			{
				return;
			}
			goto IL_022b;
		}
		goto IL_11e6;
		IL_1175:
		NullReferenceException ex9 = new NullReferenceException();
		reference = ref data;
		goto IL_118b;
		IL_11c9:
		// not recovered: Method not found @1833D8C
		ex8 = new ArgumentNullException();
		handle = null;
		goto IL_11e6;
	}

	[Token(Token = "0x6000125")]
	[Address(RVA = "0x1BF5CCC", Offset = "0x1BF1CCC", Length = "0x278")]
	public unsafe void KickMember(ProductUserId productUserId, OnLobbyCallback KickMemberCompleted)
	{
		object message;
		if (productUserId.IsValid())
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v72 @ X0_v19+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v84 @ X8_v17+10]
			if (((ProductUserId)0).IsValid())
			{
				KickMemberOptions options = default;
				object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 16));
				// not recovered: Method not found @1833880
				Lobby currentLobby = CurrentLobby;
				Utf8String utf8String = currentLobby.Id;
				// not recovered: Method not found @1833880
				object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 8));
				// not recovered: Method not found @1833880
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				LobbyInterface eOSLobbyInterface = instance2.GetEOSLobbyInterface();
				// not recovered: Unmanaged memory load: [3CD8948]
				object obj6 = 0;
				object obj7 = default;
				OnKickMemberCallback completionDelegate = new OnKickMemberCallback(this, (IntPtr)obj7);
				// not recovered: Unmanaged memory load: [3CE2460]
				obj7 = 0;
				eOSLobbyInterface.KickMember(ref options, KickMemberCompleted, completionDelegate);
				return;
			}
			// not recovered: Unmanaged memory load: [3CE2468]
			message = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE2470]
			message = 0;
		}
		Debug.LogError(message);
		if (KickMemberCompleted != null)
		{
			IntPtr method_code = ((Delegate)KickMemberCompleted).method_code;
			IntPtr method = ((Delegate)KickMemberCompleted).method;
			IntPtr invoke_impl = ((Delegate)KickMemberCompleted).invoke_impl;
			// not recovered: Indirect jump: v122 @ X3_v2 (System.IntPtr) (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x6000126")]
	[Address(RVA = "0x1C0819C", Offset = "0x1C0419C", Length = "0x1D8")]
	private unsafe void OnKickMemberCompleted(ref KickMemberCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		object obj = data.ClientData__BackingField;
		object obj3;
		if (data.ClientData__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CE2CE8]
			object obj2 = 0;
			obj3 = ((obj != obj2) ? null : data.ClientData__BackingField);
		}
		else
		{
			obj3 = null;
		}
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj4 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			object obj7;
			object obj8 = default;
			IndexOutOfRangeException ex = default;
			object obj9;
			if (array != null)
			{
				object obj6 = default;
				bool flag = obj6 == null;
				obj7 = (object)(&obj8);
				if (!flag)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v205 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
					obj7 = 0;
					// not recovered: Method not found @1833984
					bool flag2 = ex == null;
					// not recovered: Unmanaged memory load: [v205 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
					obj9 = 0;
					if (flag2)
					{
						goto IL_0282;
					}
				}
				if (array.Length != 0)
				{
					object obj10 = array + 32;
					obj10 = obj6;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE2EA0]
					object format = 0;
					Debug.LogErrorFormat((string)format, array);
					if (obj3 != null)
					{
						// not recovered: Indirect call: [v65 @ X22_v3 (System.Object)+18] (should have been resolved before IL gen)
					}
					return;
				}
			}
			else
			{
				NullReferenceException ex2 = new NullReferenceException();
				obj7 = (object)(&obj8);
			}
			ex = new IndexOutOfRangeException();
			obj9 = obj7;
			goto IL_0282;
		}
		// not recovered: Unmanaged memory load: [3CE2EA8]
		object message = 0;
		Debug.Log(message);
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v65 @ X22_v3 (System.Object)+40]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v65 @ X22_v3 (System.Object)+28]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [v65 @ X22_v3 (System.Object)+18]
			object obj13 = 0;
			// not recovered: Indirect jump: v139 @ X3_v1 (should have been resolved before IL gen)
		}
		return;
		IL_0282:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000127")]
	[Address(RVA = "0x1C08374", Offset = "0x1C04374", Length = "0x154")]
	private void OnKickedFromLobby(string lobbyId)
	{
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object[] array = default;
		bool flag = array == null;
		object[] array2 = (object[])1;
		IndexOutOfRangeException ex = default;
		object[] array3;
		if (!flag)
		{
			bool flag2 = lobbyId == null;
			array2 = (object[])1;
			if (!flag2)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v83 @ X8_v13 (Il2CppClass<System.Object[]>)+40]
				array2 = (object[])0;
				// not recovered: Method not found @1833984
				bool flag3 = ex == null;
				// not recovered: Unmanaged memory load: [v83 @ X8_v13 (Il2CppClass<System.Object[]>)+40]
				array3 = (object[])0;
				if (flag3)
				{
					goto IL_026e;
				}
			}
			if (array.Length == 0)
			{
				goto IL_0258;
			}
			// not recovered: Unmanaged memory load: [3CE2EB0]
			object format = 0;
			object obj2 = array + 32;
			obj2 = lobbyId;
			// not recovered: Method not found @1833880
			Debug.LogFormat((string)format, array);
			Lobby currentLobby = CurrentLobby;
			bool flag4 = CurrentLobby == null;
			nint num2 = unchecked((nint)null);
			array2 = array;
			if (!flag4)
			{
				bool flag5 = string.IsNullOrEmpty(currentLobby.Id);
				bool flag6 = !flag5;
				object obj3 = !flag6;
				if (obj3 != null)
				{
					return;
				}
				Lobby currentLobby2 = CurrentLobby;
				bool flag7 = CurrentLobby == null;
				num2 = unchecked((nint)null);
				array2 = null;
				if (!flag7)
				{
					bool flag8 = currentLobby2.Id == null;
					num2 = unchecked((nint)null);
					array2 = null;
					if (!flag8)
					{
						if (!currentLobby2.Id.Equals(lobbyId, StringComparison.OrdinalIgnoreCase))
						{
							return;
						}
						bool flag9 = CurrentLobby == null;
						num2 = 5;
						array2 = (object[])(object)lobbyId;
						if (!flag9)
						{
							CurrentLobby.Clear();
							_Dirty = true;
							OnCurrentLobbyChanged(LobbyChangeType.Kicked);
							return;
						}
					}
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0258;
		IL_0258:
		ex = new IndexOutOfRangeException();
		array3 = array2;
		goto IL_026e;
		IL_026e:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000128")]
	[Address(RVA = "0x1C084C8", Offset = "0x1C044C8", Length = "0x274")]
	public unsafe void PromoteMember(ProductUserId productUserId, OnLobbyCallback PromoteMemberCompleted)
	{
		object message;
		if (productUserId.IsValid())
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v75 @ X0_v19+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v87 @ X8_v17+10]
			if (((ProductUserId)0).IsValid())
			{
				PromoteMemberOptions options = default;
				object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 16));
				// not recovered: Method not found @1833880
				object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 8));
				// not recovered: Method not found @1833880
				Lobby currentLobby = CurrentLobby;
				Utf8String utf8String = currentLobby.Id;
				// not recovered: Method not found @1833880
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				LobbyInterface eOSLobbyInterface = instance2.GetEOSLobbyInterface();
				// not recovered: Unmanaged memory load: [3CE2EC0]
				object obj6 = 0;
				object obj7 = default;
				OnPromoteMemberCallback completionDelegate = new OnPromoteMemberCallback(this, (IntPtr)obj7);
				// not recovered: Unmanaged memory load: [3CE2EB8]
				obj7 = 0;
				eOSLobbyInterface.PromoteMember(ref options, PromoteMemberCompleted, completionDelegate);
				return;
			}
			// not recovered: Unmanaged memory load: [3CE2EC8]
			message = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE2ED0]
			message = 0;
		}
		Debug.LogError(message);
		if (PromoteMemberCompleted != null)
		{
			IntPtr method_code = ((Delegate)PromoteMemberCompleted).method_code;
			IntPtr method = ((Delegate)PromoteMemberCompleted).method;
			IntPtr invoke_impl = ((Delegate)PromoteMemberCompleted).invoke_impl;
			// not recovered: Indirect jump: v125 @ X3_v2 (System.IntPtr) (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x6000129")]
	[Address(RVA = "0x1C0873C", Offset = "0x1C0473C", Length = "0x1D8")]
	private unsafe void OnPromoteMemberCompleted(ref PromoteMemberCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		object obj = data.ClientData__BackingField;
		object obj3;
		if (data.ClientData__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CE2CE8]
			object obj2 = 0;
			obj3 = ((obj != obj2) ? null : data.ClientData__BackingField);
		}
		else
		{
			obj3 = null;
		}
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj4 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			object obj7;
			object obj8 = default;
			IndexOutOfRangeException ex = default;
			object obj9;
			if (array != null)
			{
				object obj6 = default;
				bool flag = obj6 == null;
				obj7 = (object)(&obj8);
				if (!flag)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v205 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
					obj7 = 0;
					// not recovered: Method not found @1833984
					bool flag2 = ex == null;
					// not recovered: Unmanaged memory load: [v205 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
					obj9 = 0;
					if (flag2)
					{
						goto IL_0282;
					}
				}
				if (array.Length != 0)
				{
					object obj10 = array + 32;
					obj10 = obj6;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE2ED8]
					object format = 0;
					Debug.LogErrorFormat((string)format, array);
					if (obj3 != null)
					{
						// not recovered: Indirect call: [v65 @ X22_v3 (System.Object)+18] (should have been resolved before IL gen)
					}
					return;
				}
			}
			else
			{
				NullReferenceException ex2 = new NullReferenceException();
				obj7 = (object)(&obj8);
			}
			ex = new IndexOutOfRangeException();
			obj9 = obj7;
			goto IL_0282;
		}
		// not recovered: Unmanaged memory load: [3CE2EE0]
		object message = 0;
		Debug.Log(message);
		if (obj3 != null)
		{
			// not recovered: Unmanaged memory load: [v65 @ X22_v3 (System.Object)+40]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v65 @ X22_v3 (System.Object)+28]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [v65 @ X22_v3 (System.Object)+18]
			object obj13 = 0;
			// not recovered: Indirect jump: v139 @ X3_v1 (should have been resolved before IL gen)
		}
		return;
		IL_0282:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x600012A")]
	[Address(RVA = "0x1C08914", Offset = "0x1C04914", Length = "0x78")]
	private void OnLeaveLobbyRequested(ref LeaveLobbyRequestedCallbackInfo data)
	{
		// not recovered: Unmanaged memory load: [3CE2EE8]
		object message = 0;
		Debug.Log(message);
		LeaveLobby(null);
	}

	[Token(Token = "0x600012B")]
	[Address(RVA = "0x1C0898C", Offset = "0x1C0498C", Length = "0x1D8")]
	private void OnMemberStatusReceived(ref LobbyMemberStatusReceivedCallbackInfo data)
	{
		// not recovered: Unmanaged memory load: [3CE2EF8]
		object message = 0;
		Debug.Log(message);
		if (data.TargetUserId__BackingField.IsValid())
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v203 @ X0_v23+98]
			object obj3 = 0;
			ProductUserId productUserId = data.TargetUserId__BackingField;
			// not recovered: Unmanaged memory load: [v172 @ X8_v17+10]
			if (productUserId == (Handle)0)
			{
				bool flag = data.CurrentStatus__BackingField < LobbyMemberStatus.Closed;
				object obj4 = !flag;
				object obj5 = data.CurrentStatus__BackingField - 5;
				bool flag2 = obj5 == null;
				object obj6 = !flag2;
				object obj7 = obj4 & obj6;
				if (obj7 == null)
				{
					object obj8 = 1 << (int)data.CurrentStatus__BackingField;
					object obj9 = obj8 & 0x2C;
					if (obj9 != null)
					{
						string lobbyId = data.LobbyId__BackingField;
						OnKickedFromLobby(lobbyId);
						return;
					}
				}
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE2EF0]
			object message2 = 0;
			Debug.Log(message2);
		}
		string lobbyId2 = data.LobbyId__BackingField;
		OnLobbyUpdated(lobbyId2, null);
	}

	[Token(Token = "0x600012C")]
	[Address(RVA = "0x1C08B64", Offset = "0x1C04B64", Length = "0x1D0")]
	private unsafe void OnMemberUpdateReceived(ref LobbyMemberUpdateReceivedCallbackInfo data)
	{
		// not recovered: Unmanaged memory load: [3CE2F00]
		object message = 0;
		Debug.Log(message);
		string text = data.LobbyId__BackingField;
		OnLobbyUpdated(text, null);
		object obj = default;
		object obj2 = default;
		NullReferenceException ex = default;
		OnLobbyCallback onLobbyCallback;
		NullReferenceException ex2;
		string text2;
		if (MemberUpdateCallbacks != null)
		{
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)MemberUpdateCallbacks).GetEnumerator();
			onLobbyCallback = null;
			List<System.__Canon>.Enumerator enumerator2 = default;
			while (enumerator2.MoveNext())
			{
				EOSLobbyManager eOSLobbyManager = null;
			}
			// not recovered: Method not found @277284C
			obj = 0;
			obj2 = 0;
			ex = (NullReferenceException)(&enumerator2);
			text2 = null;
			ex2 = (NullReferenceException)(&enumerator2);
			goto IL_00de;
		}
		ex2 = new NullReferenceException();
		onLobbyCallback = null;
		text2 = text;
		goto IL_0122;
		IL_00de:
		bool flag = obj == null;
		object obj3 = !flag;
		if (obj3 == null)
		{
			return;
		}
		goto IL_0122;
		IL_0265:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0122:
		// not recovered: Method not found @186C100
		object obj4;
		OutOfMemoryException ex3;
		if ((nint)text2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
			obj4 = obj2;
		}
		else
		{
			bool flag2 = (nint)text2 != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag2)
			{
				goto IL_0265;
			}
			// not recovered: Method not found @3AE3D70
			object obj5 = default;
			obj4 = obj5;
			// not recovered: Method not found @3AE3D80
			obj2 = obj5;
		}
		// not recovered: Method not found @277284C
		bool flag3 = obj4 == null;
		text2 = null;
		ex2 = ex;
		if (flag3)
		{
			goto IL_00de;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		text2 = null;
		ex3 = ex5;
		goto IL_0265;
	}

	[Token(Token = "0x600012D")]
	[Address(RVA = "0x1BF4A74", Offset = "0x1BF0A74", Length = "0xB4")]
	public void AddNotifyMemberUpdateReceived(OnMemberUpdateCallback Callback)
	{
		List<System.__Canon> memberUpdateCallbacks = (List<System.__Canon>)(object)MemberUpdateCallbacks;
		if (MemberUpdateCallbacks != null)
		{
			System.__Canon[] items = memberUpdateCallbacks._items;
			int version = memberUpdateCallbacks._version + 1;
			memberUpdateCallbacks._version = version;
			if (memberUpdateCallbacks._items != null)
			{
				bool flag = memberUpdateCallbacks._size < items.Length;
				object obj = !flag;
				if (obj == null)
				{
					int size = memberUpdateCallbacks._size + 1;
					memberUpdateCallbacks._size = size;
					bool flag2 = memberUpdateCallbacks._size < items.Length;
					object obj2 = !flag2;
					if (obj2 == null)
					{
						object obj3 = memberUpdateCallbacks._items + memberUpdateCallbacks._size;
						object obj4 = obj3 + 32;
						obj4 = Callback;
						// not recovered: Method not found @1833880
						return;
					}
					goto IL_0129;
				}
				((List<System.__Canon>)(object)MemberUpdateCallbacks).AddWithResize((System.__Canon)(object)Callback);
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0129;
		IL_0129:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600012E")]
	[Address(RVA = "0x1C08D34", Offset = "0x1C04D34", Length = "0x58")]
	public void RemoveNotifyMemberUpdate(OnMemberUpdateCallback Callback)
	{
		bool flag = ((List<System.__Canon>)(object)MemberUpdateCallbacks).Remove((System.__Canon)(object)Callback);
	}

	[Token(Token = "0x600012F")]
	[Address(RVA = "0x1BF49C0", Offset = "0x1BF09C0", Length = "0xB4")]
	public void AddNotifyLobbyUpdate(Action Callback)
	{
		List<System.__Canon> lobbyUpdateCallbacks = (List<System.__Canon>)(object)LobbyUpdateCallbacks;
		if (LobbyUpdateCallbacks != null)
		{
			System.__Canon[] items = lobbyUpdateCallbacks._items;
			int version = lobbyUpdateCallbacks._version + 1;
			lobbyUpdateCallbacks._version = version;
			if (lobbyUpdateCallbacks._items != null)
			{
				bool flag = lobbyUpdateCallbacks._size < items.Length;
				object obj = !flag;
				if (obj == null)
				{
					int size = lobbyUpdateCallbacks._size + 1;
					lobbyUpdateCallbacks._size = size;
					bool flag2 = lobbyUpdateCallbacks._size < items.Length;
					object obj2 = !flag2;
					if (obj2 == null)
					{
						object obj3 = lobbyUpdateCallbacks._items + lobbyUpdateCallbacks._size;
						object obj4 = obj3 + 32;
						obj4 = Callback;
						// not recovered: Method not found @1833880
						return;
					}
					goto IL_0129;
				}
				((List<System.__Canon>)(object)LobbyUpdateCallbacks).AddWithResize((System.__Canon)(object)Callback);
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0129;
		IL_0129:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000130")]
	[Address(RVA = "0x1C08D8C", Offset = "0x1C04D8C", Length = "0x58")]
	public void RemoveNotifyLobbyUpdate(Action Callback)
	{
		bool flag = ((List<System.__Canon>)(object)LobbyUpdateCallbacks).Remove((System.__Canon)(object)Callback);
	}

	[Token(Token = "0x6000131")]
	[Address(RVA = "0x1C08DE4", Offset = "0x1C04DE4", Length = "0x498")]
	public unsafe void SearchByLobbyId(string lobbyId, OnLobbySearchCallback SearchCompleted)
	{
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object[] array = default;
		bool flag = array == null;
		OnLobbySearchCallback onLobbySearchCallback = SearchCompleted;
		object obj2 = 1;
		IndexOutOfRangeException ex = default;
		object obj3;
		if (!flag)
		{
			bool flag2 = lobbyId == null;
			obj2 = 1;
			if (!flag2)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v144 @ X8_v48 (Il2CppClass<System.Object[]>)+40]
				obj2 = 0;
				// not recovered: Method not found @1833984
				bool flag3 = ex == null;
				onLobbySearchCallback = SearchCompleted;
				// not recovered: Unmanaged memory load: [v144 @ X8_v48 (Il2CppClass<System.Object[]>)+40]
				obj3 = 0;
				if (flag3)
				{
					goto IL_0764;
				}
			}
			bool flag4 = array.Length == 0;
			onLobbySearchCallback = SearchCompleted;
			if (flag4)
			{
				goto IL_074e;
			}
			// not recovered: Unmanaged memory load: [3CE2F38]
			object format = 0;
			object obj4 = array + 32;
			obj4 = lobbyId;
			// not recovered: Method not found @1833880
			Debug.LogFormat((string)format, array);
			if (string.IsNullOrEmpty(lobbyId))
			{
				// not recovered: Unmanaged memory load: [3CE2F20]
				object message = 0;
				Debug.LogWarning(message);
				if (SearchCompleted != null)
				{
					IntPtr method_code = ((Delegate)SearchCompleted).method_code;
					IntPtr method = ((Delegate)SearchCompleted).method;
					object obj5 = 10;
					goto IL_07b2;
				}
				return;
			}
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			bool flag5 = instance == null;
			onLobbySearchCallback = null;
			obj2 = null;
			if (!flag5)
			{
				goto IL_07c9;
			}
		}
		goto IL_0740;
		IL_074e:
		ex = new IndexOutOfRangeException();
		obj3 = obj2;
		goto IL_0764;
		IL_07c9:
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj6 = 0;
		object obj7 = obj6;
		// not recovered: Unmanaged memory load: [v106 @ X0_v28+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v130 @ X8_v17+10]
		bool flag6 = (nint)0 == 0;
		onLobbySearchCallback = null;
		obj2 = null;
		if (!flag6)
		{
			// not recovered: Unmanaged memory load: [v130 @ X8_v17+10]
			if (!((ProductUserId)0).IsValid())
			{
				// not recovered: Unmanaged memory load: [3CE2F28]
				object message2 = 0;
				Debug.LogError(message2);
				if (SearchCompleted != null)
				{
					IntPtr method_code = ((Delegate)SearchCompleted).method_code;
					IntPtr method = ((Delegate)SearchCompleted).method;
					object obj5 = 34;
					goto IL_07b2;
				}
				return;
			}
			EOSManager.EOSSingleton instance2 = EOSManager.Instance;
			bool flag7 = instance2 == null;
			onLobbySearchCallback = null;
			obj2 = null;
			if (!flag7)
			{
				LobbyInterface eOSLobbyInterface = instance2.GetEOSLobbyInterface();
				bool flag8 = (object)eOSLobbyInterface == null;
				onLobbySearchCallback = null;
				obj2 = null;
				if (!flag8)
				{
					CreateLobbySearchOptions options = default;
					Result result = eOSLobbyInterface.CreateLobbySearch(ref options, out var outLobbySearchHandle);
					object obj10 = default;
					if (result != Result.Success)
					{
						// not recovered: Unknown call target operand: "SzArrayNew"
						// not recovered: Unmanaged memory load: [3CD87B0]
						object obj9 = 0;
						// not recovered: Method not found @1833988
						object[] array2 = default;
						bool flag9 = array2 == null;
						nint num2 = unchecked((nint)null);
						onLobbySearchCallback = (OnLobbySearchCallback)(&outLobbySearchHandle);
						obj2 = (object)(&obj10);
						if (!flag9)
						{
							object obj11 = default;
							bool flag10 = obj11 == null;
							obj2 = (object)(&obj10);
							if (!flag10)
							{
								nint num3 = (nint)array2;
								// not recovered: Unmanaged memory load: [v217 @ X8_v44 (Il2CppClass<System.Object[]>)+40]
								obj2 = 0;
								// not recovered: Method not found @1833984
								bool flag11 = ex == null;
								num2 = unchecked((nint)null);
								onLobbySearchCallback = (OnLobbySearchCallback)(&outLobbySearchHandle);
								// not recovered: Unmanaged memory load: [v217 @ X8_v44 (Il2CppClass<System.Object[]>)+40]
								obj3 = 0;
								if (flag11)
								{
									goto IL_0764;
								}
							}
							bool flag12 = array2.Length == 0;
							num2 = unchecked((nint)null);
							onLobbySearchCallback = (OnLobbySearchCallback)(&outLobbySearchHandle);
							if (flag12)
							{
								goto IL_074e;
							}
							object obj12 = array2 + 32;
							obj12 = obj11;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [3CE2F40]
							object format2 = 0;
							Debug.LogErrorFormat((string)format2, array2);
							if (SearchCompleted != null)
							{
								IntPtr invoke_impl = ((Delegate)SearchCompleted).invoke_impl;
								IntPtr method_code2 = ((Delegate)SearchCompleted).method_code;
								Result result2 = result;
								goto IL_07e6;
							}
							return;
						}
					}
					else
					{
						object obj13 = this + 48;
						obj13 = outLobbySearchHandle;
						// not recovered: Method not found @1833880
						Utf8String utf8String = lobbyId;
						// not recovered: Method not found @1833880
						bool flag13 = (object)outLobbySearchHandle == null;
						nint num2 = unchecked((nint)null);
						onLobbySearchCallback = (OnLobbySearchCallback)(&outLobbySearchHandle);
						obj2 = utf8String;
						if (!flag13)
						{
							LobbySearchSetLobbyIdOptions options2 = default;
							Result result3 = outLobbySearchHandle.SetLobbyId(ref options2);
							if (result3 != Result.Success)
							{
								// not recovered: Unknown call target operand: "SzArrayNew"
								// not recovered: Unmanaged memory load: [3CD87B0]
								object obj14 = 0;
								// not recovered: Method not found @1833988
								object[] array3 = default;
								bool flag14 = array3 == null;
								num2 = unchecked((nint)null);
								onLobbySearchCallback = null;
								obj2 = (object)(&obj10);
								if (!flag14)
								{
									object obj15 = default;
									bool flag15 = obj15 == null;
									obj2 = (object)(&obj10);
									if (!flag15)
									{
										nint num4 = (nint)array3;
										// not recovered: Unmanaged memory load: [v218 @ X8_v36 (Il2CppClass<System.Object[]>)+40]
										obj2 = 0;
										// not recovered: Method not found @1833984
										bool flag16 = ex == null;
										num2 = unchecked((nint)null);
										onLobbySearchCallback = null;
										// not recovered: Unmanaged memory load: [v218 @ X8_v36 (Il2CppClass<System.Object[]>)+40]
										obj3 = 0;
										if (flag16)
										{
											goto IL_0764;
										}
									}
									bool flag17 = array3.Length == 0;
									num2 = unchecked((nint)null);
									onLobbySearchCallback = null;
									if (flag17)
									{
										goto IL_074e;
									}
									object obj16 = array3 + 32;
									obj16 = obj15;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [3CE2F30]
									object format3 = 0;
									Debug.LogErrorFormat((string)format3, array3);
									if (SearchCompleted != null)
									{
										IntPtr invoke_impl = ((Delegate)SearchCompleted).invoke_impl;
										IntPtr method_code2 = ((Delegate)SearchCompleted).method_code;
										Result result2 = result3;
										goto IL_07e6;
									}
									return;
								}
							}
							else
							{
								object obj17 = this + 128;
								obj17 = SearchCompleted;
								// not recovered: Method not found @1833880
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CD9970]
								object obj18 = 0;
								object obj19 = default;
								LobbySearchOnFindCallback completionDelegate = new LobbySearchOnFindCallback(this, (IntPtr)obj19);
								// not recovered: Unmanaged memory load: [3CE2F18]
								obj19 = 0;
								bool flag18 = (object)outLobbySearchHandle == null;
								num2 = unchecked((nint)null);
								onLobbySearchCallback = (OnLobbySearchCallback)obj19;
								obj2 = this;
								if (!flag18)
								{
									LobbySearchFindOptions options3 = default;
									outLobbySearchHandle.Find(ref options3, null, completionDelegate);
									return;
								}
							}
						}
					}
				}
			}
		}
		goto IL_0740;
		IL_07b2:
		IntPtr invoke_impl2 = ((Delegate)SearchCompleted).invoke_impl;
		// not recovered: Indirect jump: v259 @ X3_v4 (System.IntPtr) (should have been resolved before IL gen)
		goto IL_07c9;
		IL_0764:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_07e6:
		// not recovered: Indirect call: v361 @ X8_v21 (System.IntPtr) (should have been resolved before IL gen)
		return;
		IL_0740:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_074e;
	}

	[Token(Token = "0x6000132")]
	[Address(RVA = "0x1C0927C", Offset = "0x1C0527C", Length = "0x5A4")]
	public unsafe void SearchByAttribute(string attributeKey, string attributeValue, OnLobbySearchCallback SearchCompleted)
	{
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object[] array = default;
		bool flag = array == null;
		LobbySearchSetParameterOptions lobbySearchSetParameterOptions = (LobbySearchSetParameterOptions)0;
		OnLobbySearchCallback onLobbySearchCallback = SearchCompleted;
		string text2 = default;
		string text = text2;
		object obj2 = 1;
		IndexOutOfRangeException ex = default;
		object obj3;
		if (!flag)
		{
			bool flag2 = attributeKey == null;
			obj2 = 1;
			if (!flag2)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v212 @ X8_v50 (Il2CppClass<System.Object[]>)+40]
				obj2 = 0;
				// not recovered: Method not found @1833984
				bool flag3 = ex == null;
				lobbySearchSetParameterOptions = (LobbySearchSetParameterOptions)0;
				onLobbySearchCallback = SearchCompleted;
				// not recovered: Unmanaged memory load: [v212 @ X8_v50 (Il2CppClass<System.Object[]>)+40]
				obj3 = 0;
				if (flag3)
				{
					goto IL_09e6;
				}
			}
			bool flag4 = array.Length == 0;
			lobbySearchSetParameterOptions = (LobbySearchSetParameterOptions)0;
			onLobbySearchCallback = SearchCompleted;
			text = text2;
			if (flag4)
			{
				goto IL_09c8;
			}
			// not recovered: Unmanaged memory load: [3CE2F58]
			object format = 0;
			object obj4 = array + 32;
			obj4 = attributeKey;
			// not recovered: Method not found @1833880
			Debug.LogFormat((string)format, array);
			if (string.IsNullOrEmpty(attributeKey))
			{
				// not recovered: Unmanaged memory load: [3CE2F50]
				object message = 0;
				Debug.LogError(message);
				if (SearchCompleted != null)
				{
					IntPtr method_code = ((Delegate)SearchCompleted).method_code;
					IntPtr method = ((Delegate)SearchCompleted).method;
					object obj5 = 10;
					goto IL_0a45;
				}
				return;
			}
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			bool flag5 = instance == null;
			lobbySearchSetParameterOptions = (LobbySearchSetParameterOptions)0;
			onLobbySearchCallback = SearchCompleted;
			text = null;
			obj2 = null;
			if (!flag5)
			{
				goto IL_0a5c;
			}
		}
		goto IL_09ba;
		IL_09c8:
		ex = new IndexOutOfRangeException();
		text2 = text;
		obj3 = obj2;
		goto IL_09e6;
		IL_0a5c:
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj6 = 0;
		object obj7 = obj6;
		// not recovered: Unmanaged memory load: [v166 @ X0_v28+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v197 @ X8_v17+10]
		bool flag6 = (nint)0 == 0;
		lobbySearchSetParameterOptions = (LobbySearchSetParameterOptions)0;
		onLobbySearchCallback = SearchCompleted;
		text = null;
		obj2 = null;
		if (!flag6)
		{
			// not recovered: Unmanaged memory load: [v197 @ X8_v17+10]
			if (!((ProductUserId)0).IsValid())
			{
				// not recovered: Unmanaged memory load: [3CE2F48]
				object message2 = 0;
				Debug.LogError(message2);
				if (SearchCompleted != null)
				{
					IntPtr method_code = ((Delegate)SearchCompleted).method_code;
					IntPtr method = ((Delegate)SearchCompleted).method;
					object obj5 = 34;
					goto IL_0a45;
				}
				return;
			}
			EOSManager.EOSSingleton instance2 = EOSManager.Instance;
			bool flag7 = instance2 == null;
			lobbySearchSetParameterOptions = (LobbySearchSetParameterOptions)0;
			onLobbySearchCallback = SearchCompleted;
			text = null;
			obj2 = null;
			if (!flag7)
			{
				LobbyInterface eOSLobbyInterface = instance2.GetEOSLobbyInterface();
				bool flag8 = (object)eOSLobbyInterface == null;
				lobbySearchSetParameterOptions = (LobbySearchSetParameterOptions)0;
				onLobbySearchCallback = SearchCompleted;
				text = null;
				obj2 = null;
				if (!flag8)
				{
					CreateLobbySearchOptions options = default;
					Result result = eOSLobbyInterface.CreateLobbySearch(ref options, out var outLobbySearchHandle);
					AttributeData? attributeData = default;
					if (result != Result.Success)
					{
						// not recovered: Unknown call target operand: "SzArrayNew"
						// not recovered: Unmanaged memory load: [3CD87B0]
						object obj9 = 0;
						// not recovered: Method not found @1833988
						object[] array2 = default;
						bool flag9 = array2 == null;
						lobbySearchSetParameterOptions = (LobbySearchSetParameterOptions)0;
						onLobbySearchCallback = null;
						text = (string)(&outLobbySearchHandle);
						obj2 = (object)(&attributeData);
						if (!flag9)
						{
							object obj10 = default;
							bool flag10 = obj10 == null;
							obj2 = (object)(&attributeData);
							if (!flag10)
							{
								nint num2 = (nint)array2;
								// not recovered: Unmanaged memory load: [v313 @ X8_v46 (Il2CppClass<System.Object[]>)+40]
								obj2 = 0;
								// not recovered: Method not found @1833984
								bool flag11 = ex == null;
								lobbySearchSetParameterOptions = (LobbySearchSetParameterOptions)0;
								onLobbySearchCallback = null;
								text2 = (string)(&outLobbySearchHandle);
								// not recovered: Unmanaged memory load: [v313 @ X8_v46 (Il2CppClass<System.Object[]>)+40]
								obj3 = 0;
								if (flag11)
								{
									goto IL_09e6;
								}
							}
							bool flag12 = array2.Length == 0;
							lobbySearchSetParameterOptions = (LobbySearchSetParameterOptions)0;
							onLobbySearchCallback = null;
							text = (string)(&outLobbySearchHandle);
							if (flag12)
							{
								goto IL_09c8;
							}
							object obj11 = array2 + 32;
							obj11 = obj10;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [3CE2F68]
							object format2 = 0;
							Debug.LogErrorFormat((string)format2, array2);
							if (SearchCompleted != null)
							{
								IntPtr invoke_impl = ((Delegate)SearchCompleted).invoke_impl;
								IntPtr method_code2 = ((Delegate)SearchCompleted).method_code;
								LobbySearchSetParameterOptions lobbySearchSetParameterOptions2 = (LobbySearchSetParameterOptions)0;
								Result result2 = result;
								goto IL_0a79;
							}
							return;
						}
					}
					else
					{
						object obj13 = default;
						object obj12 = (object)(&obj13);
						object obj14 = this + 48;
						obj14 = outLobbySearchHandle;
						// not recovered: Method not found @1833880
						_ = 0;
						_ = 0;
						_ = 0;
						bool flag13 = attributeKey == null;
						lobbySearchSetParameterOptions = (LobbySearchSetParameterOptions)0;
						onLobbySearchCallback = null;
						text = (string)(&outLobbySearchHandle);
						obj2 = outLobbySearchHandle;
						if (!flag13)
						{
							string text3 = attributeKey.Trim();
							Utf8String utf8String = text3;
							// not recovered: Method not found @1833880
							object obj16 = default;
							object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj16, 48));
							_ = 0;
							_ = 0;
							_ = 0;
							// not recovered: Method not found @1833880
							bool flag14 = text2 == null;
							lobbySearchSetParameterOptions = (LobbySearchSetParameterOptions)0;
							onLobbySearchCallback = null;
							text = (string)(&outLobbySearchHandle);
							obj2 = null;
							if (!flag14)
							{
								object obj17 = (nint)(&obj16) | (nint)8;
								string text4 = text2.Trim();
								AttributeDataValue attributeDataValue = text4;
								object obj18 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj16, 48));
								obj17 = obj12;
								// not recovered: Unmanaged memory load: [v150 @ X24_v10+10]
								_ = 0;
								// not recovered: Unmanaged memory load: [v150 @ X24_v10+20]
								_ = 0;
								// not recovered: Method not found @1833880
								object obj19 = default;
								attributeData = (AttributeData)(&obj19);
								// not recovered: Method not found @3AE3D60
								LobbySearchSetParameterOptions options2 = default;
								object obj20 = (nint)(&options2) | (nint)8;
								// not recovered: Method not found @1833880
								bool flag15 = (object)outLobbySearchHandle == null;
								LobbySearchSetParameterOptions lobbySearchSetParameterOptions3 = (LobbySearchSetParameterOptions)0;
								LobbySearchSetParameterOptions lobbySearchSetParameterOptions4 = (LobbySearchSetParameterOptions)0;
								lobbySearchSetParameterOptions = (LobbySearchSetParameterOptions)0;
								onLobbySearchCallback = null;
								text = (string)72;
								obj2 = null;
								if (!flag15)
								{
									Result result3 = outLobbySearchHandle.SetParameter(ref options2);
									if (result3 != Result.Success)
									{
										// not recovered: Unknown call target operand: "SzArrayNew"
										// not recovered: Unmanaged memory load: [3CD87B0]
										object obj21 = 0;
										// not recovered: Method not found @1833988
										object[] array3 = default;
										bool flag16 = array3 == null;
										lobbySearchSetParameterOptions3 = (LobbySearchSetParameterOptions)0;
										lobbySearchSetParameterOptions4 = (LobbySearchSetParameterOptions)0;
										lobbySearchSetParameterOptions = (LobbySearchSetParameterOptions)0;
										onLobbySearchCallback = null;
										text = null;
										LobbySearchSetParameterOptions lobbySearchSetParameterOptions5 = default;
										obj2 = (object)(&lobbySearchSetParameterOptions5);
										if (!flag16)
										{
											object obj22 = default;
											bool flag17 = obj22 == null;
											obj2 = (object)(&lobbySearchSetParameterOptions5);
											if (!flag17)
											{
												nint num3 = (nint)array3;
												// not recovered: Unmanaged memory load: [v314 @ X8_v38 (Il2CppClass<System.Object[]>)+40]
												obj2 = 0;
												// not recovered: Method not found @1833984
												bool flag18 = ex == null;
												lobbySearchSetParameterOptions3 = (LobbySearchSetParameterOptions)0;
												lobbySearchSetParameterOptions4 = (LobbySearchSetParameterOptions)0;
												lobbySearchSetParameterOptions = (LobbySearchSetParameterOptions)0;
												onLobbySearchCallback = null;
												text2 = null;
												// not recovered: Unmanaged memory load: [v314 @ X8_v38 (Il2CppClass<System.Object[]>)+40]
												obj3 = 0;
												if (flag18)
												{
													goto IL_09e6;
												}
											}
											bool flag19 = array3.Length == 0;
											lobbySearchSetParameterOptions3 = (LobbySearchSetParameterOptions)0;
											lobbySearchSetParameterOptions4 = (LobbySearchSetParameterOptions)0;
											lobbySearchSetParameterOptions = (LobbySearchSetParameterOptions)0;
											onLobbySearchCallback = null;
											text = null;
											if (flag19)
											{
												goto IL_09c8;
											}
											object obj23 = array3 + 32;
											obj23 = obj22;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [3CE2F60]
											object format3 = 0;
											Debug.LogErrorFormat((string)format3, array3);
											if (SearchCompleted != null)
											{
												IntPtr invoke_impl = ((Delegate)SearchCompleted).invoke_impl;
												IntPtr method_code2 = ((Delegate)SearchCompleted).method_code;
												lobbySearchSetParameterOptions3 = (LobbySearchSetParameterOptions)0;
												lobbySearchSetParameterOptions4 = (LobbySearchSetParameterOptions)0;
												LobbySearchSetParameterOptions lobbySearchSetParameterOptions2 = (LobbySearchSetParameterOptions)0;
												Result result2 = result3;
												goto IL_0a79;
											}
											return;
										}
									}
									else
									{
										object obj24 = this + 128;
										obj24 = SearchCompleted;
										// not recovered: Method not found @1833880
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [3CD9970]
										object obj25 = 0;
										object obj26 = default;
										LobbySearchOnFindCallback completionDelegate = new LobbySearchOnFindCallback(this, (IntPtr)obj26);
										// not recovered: Unmanaged memory load: [3CE2F18]
										obj26 = 0;
										bool flag20 = (object)outLobbySearchHandle == null;
										lobbySearchSetParameterOptions3 = (LobbySearchSetParameterOptions)0;
										lobbySearchSetParameterOptions4 = (LobbySearchSetParameterOptions)0;
										lobbySearchSetParameterOptions = (LobbySearchSetParameterOptions)0;
										onLobbySearchCallback = null;
										text = (string)obj26;
										obj2 = this;
										if (!flag20)
										{
											LobbySearchFindOptions options3 = default;
											outLobbySearchHandle.Find(ref options3, null, completionDelegate);
											return;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_09ba;
		IL_0a45:
		IntPtr invoke_impl2 = ((Delegate)SearchCompleted).invoke_impl;
		// not recovered: Indirect jump: v384 @ X3_v4 (System.IntPtr) (should have been resolved before IL gen)
		goto IL_0a5c;
		IL_09e6:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_0a79:
		// not recovered: Indirect call: v507 @ X8_v21 (System.IntPtr) (should have been resolved before IL gen)
		return;
		IL_09ba:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_09c8;
	}

	[Token(Token = "0x6000133")]
	[Address(RVA = "0x1C09820", Offset = "0x1C05820", Length = "0x490")]
	private unsafe void OnLobbySearchCompleted(ref LobbySearchFindCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		LobbySearchCopySearchResultByIndexOptions options = default;
		object[] array2;
		IndexOutOfRangeException ex = default;
		OnLobbySearchCallback lobbySearchCallback;
		if (data.ResultCode__BackingField != Result.Success)
		{
			if (data.ResultCode__BackingField == Result.NotFound)
			{
				// not recovered: Unmanaged memory load: [3CE2F78]
				object message = 0;
				Debug.Log(message);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				// not recovered: Unmanaged memory load: [3CD87B0]
				object obj2 = 0;
				// not recovered: Method not found @1833988
				object[] array = default;
				bool flag = array == null;
				array2 = (object[])(&options);
				if (flag)
				{
					goto IL_0811;
				}
				object obj3 = default;
				bool flag2 = obj3 == null;
				object[] array3 = (object[])(&options);
				if (!flag2)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v472 @ X8_v45 (Il2CppClass<System.Object[]>)+40]
					array3 = (object[])0;
					// not recovered: Method not found @1833984
					bool flag3 = ex == null;
					// not recovered: Unmanaged memory load: [v472 @ X8_v45 (Il2CppClass<System.Object[]>)+40]
					array2 = (object[])0;
					if (flag3)
					{
						goto IL_082d;
					}
				}
				bool flag4 = array.Length == 0;
				array2 = array3;
				if (flag4)
				{
					goto IL_081f;
				}
				object obj4 = array + 32;
				obj4 = obj3;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE2FB8]
				object format = 0;
				Debug.LogErrorFormat((string)format, array);
			}
			lobbySearchCallback = LobbySearchCallback;
			if (LobbySearchCallback != null)
			{
				Result result = data.ResultCode__BackingField;
				goto IL_08d0;
			}
			return;
		}
		// not recovered: Unmanaged memory load: [3CE2FA0]
		object message2 = 0;
		Debug.Log(message2);
		bool flag5 = (object)CurrentSearch == null;
		array2 = null;
		int num3 = default;
		if (!flag5)
		{
			LobbySearchGetSearchResultCountOptions options2 = default;
			uint searchResultCount = CurrentSearch.GetSearchResultCount(ref options2);
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj5 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CDC968]
			object obj6 = 0;
			// not recovered: Method not found @1833988
			object[] array4 = default;
			bool flag6 = array4 == null;
			nint num2 = unchecked((nint)null);
			array2 = (object[])(&num3);
			if (!flag6)
			{
				object[] array5 = default;
				bool flag7 = array5 == null;
				object[] array6 = (object[])(&num3);
				if (!flag7)
				{
					nint num4 = (nint)array4;
					// not recovered: Unmanaged memory load: [v489 @ X8_v31 (Il2CppClass<System.Object[]>)+40]
					array6 = (object[])0;
					// not recovered: Method not found @1833984
					bool flag8 = ex == null;
					num2 = unchecked((nint)null);
					// not recovered: Unmanaged memory load: [v489 @ X8_v31 (Il2CppClass<System.Object[]>)+40]
					array2 = (object[])0;
					if (flag8)
					{
						goto IL_082d;
					}
				}
				bool flag9 = array4.Length == 0;
				num2 = unchecked((nint)null);
				array2 = array6;
				if (flag9)
				{
					goto IL_081f;
				}
				object obj7 = array4 + 32;
				obj7 = array5;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE2F80]
				object format2 = 0;
				Debug.LogFormat((string)format2, array4);
				bool flag10 = SearchResults == null;
				num2 = unchecked((nint)null);
				array2 = array4;
				if (!flag10)
				{
					// not recovered: Method not found @26BF84C
					bool flag11 = searchResultCount == 0;
					num2 = unchecked((nint)null);
					array2 = null;
					if (flag11)
					{
						goto IL_05f5;
					}
					// not recovered: Unmanaged memory load: [3CE2A90]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [3CE2FB0]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [3CE2FA8]
					object obj10 = 0;
					// not recovered: Unmanaged memory load: [3CE2F70]
					object obj11 = 0;
					// not recovered: Unmanaged memory load: [3CE2F90]
					object format3 = 0;
					object obj13 = default;
					object obj12 = obj13;
					LobbySearchCopySearchResultByIndexOptions lobbySearchCopySearchResultByIndexOptions = (LobbySearchCopySearchResultByIndexOptions)0;
					nint num5 = unchecked((nint)null);
					object[] array7 = null;
					object[] array8 = default;
					while (true)
					{
						Lobby lobby = new Lobby();
						bool flag12 = (object)CurrentSearch == null;
						obj13 = obj12;
						num2 = num5;
						array2 = array7;
						if (flag12)
						{
							break;
						}
						Result result2 = CurrentSearch.CopySearchResultByIndex(ref options, out var outLobbyDetailsHandle);
						bool flag13 = result2 == Result.Success;
						object obj14 = !flag13;
						obj13 = 0;
						num2 = (nint)(&outLobbyDetailsHandle);
						array2 = (object[])(&options);
						if (obj14 == null)
						{
							bool flag14 = outLobbyDetailsHandle != null;
							bool flag15 = !flag14;
							obj13 = 0;
							num2 = unchecked((nint)null);
							array2 = null;
							if (!flag15)
							{
								bool flag16 = lobby == null;
								obj13 = 0;
								num2 = unchecked((nint)null);
								array2 = null;
								if (flag16)
								{
									break;
								}
								lobby.InitFromLobbyDetails(outLobbyDetailsHandle);
								object message3;
								if (string.IsNullOrEmpty(lobby.Id))
								{
									message3 = obj9;
									num2 = unchecked((nint)null);
								}
								else
								{
									if (!(outLobbyDetailsHandle == null))
									{
										bool flag17 = SearchResults == null;
										obj13 = 0;
										num2 = unchecked((nint)null);
										array2 = null;
										if (flag17)
										{
											break;
										}
										obj13 = obj11;
										((Dictionary<System.__Canon, System.__Canon>)(object)SearchResults).Add((System.__Canon)(object)lobby, (System.__Canon)(object)outLobbyDetailsHandle);
										// not recovered: Unknown call target operand: "SzArrayNew"
										bool flag18 = array8 == null;
										num2 = (nint)outLobbyDetailsHandle;
										array2 = (object[])1;
										if (flag18)
										{
											break;
										}
										bool flag19 = lobby.Id == null;
										object[] array9 = (object[])1;
										if (!flag19)
										{
											nint num6 = (nint)array8;
											// not recovered: Unmanaged memory load: [v490 @ X8_v30 (Il2CppClass<System.Object[]>)+40]
											array9 = (object[])0;
											// not recovered: Method not found @1833984
											bool flag20 = ex == null;
											num2 = (nint)outLobbyDetailsHandle;
											// not recovered: Unmanaged memory load: [v490 @ X8_v30 (Il2CppClass<System.Object[]>)+40]
											array2 = (object[])0;
											if (flag20)
											{
												goto IL_082d;
											}
										}
										bool flag21 = array8.Length == 0;
										num2 = (nint)outLobbyDetailsHandle;
										array2 = array9;
										if (!flag21)
										{
											object obj15 = array8 + 32;
											obj15 = lobby.Id;
											// not recovered: Method not found @1833880
											Debug.LogFormat((string)format3, array8);
											num2 = unchecked((nint)null);
											array2 = array8;
											goto IL_05b0;
										}
										goto IL_081f;
									}
									message3 = obj10;
									num2 = unchecked((nint)null);
								}
								Debug.LogWarning(message3);
								obj13 = 0;
								array2 = null;
							}
						}
						goto IL_05b0;
						IL_05b0:
						lobbySearchCopySearchResultByIndexOptions = (LobbySearchCopySearchResultByIndexOptions)(lobbySearchCopySearchResultByIndexOptions + 1);
						bool flag22 = (object)searchResultCount != (object)lobbySearchCopySearchResultByIndexOptions;
						obj12 = obj13;
						num5 = num2;
						array7 = array2;
						if (flag22)
						{
							continue;
						}
						goto IL_05f5;
					}
				}
			}
		}
		goto IL_0811;
		IL_08d0:
		// not recovered: Indirect call: v178.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
		return;
		IL_081f:
		ex = new IndexOutOfRangeException();
		goto IL_082d;
		IL_082d:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_0811:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_081f;
		IL_05f5:
		if (SearchResults == null)
		{
			goto IL_0811;
		}
		// not recovered: Method not found @26BEC84
		string text = num3.ToString();
		// not recovered: Unmanaged memory load: [3CE2F88]
		object obj16 = 0;
		string message4 = (string)obj16 + text;
		Debug.Log(message4);
		lobbySearchCallback = LobbySearchCallback;
		if (LobbySearchCallback != null)
		{
			Result result = Result.Success;
			goto IL_08d0;
		}
	}

	[Token(Token = "0x6000134")]
	[Address(RVA = "0x1C09CB0", Offset = "0x1C05CB0", Length = "0xC")]
	private void OnLobbyJoinFailed(string lobbyId)
	{
		_Dirty = true;
		PopLobbyInvite();
	}

	[Token(Token = "0x6000135")]
	[Address(RVA = "0x1C09D94", Offset = "0x1C05D94", Length = "0x33C")]
	private unsafe void OnLobbyInvite(string inviteId, ProductUserId senderUserId)
	{
		// not recovered: Unmanaged memory load: [3CE2FC8]
		object obj = 0;
		LobbyInvite lobbyInvite = new LobbyInvite();
		Utf8String utf8String = inviteId;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		bool flag = instance == null;
		ProductUserId productUserId = senderUserId;
		Utf8String utf8String2 = utf8String;
		IndexOutOfRangeException ex = default;
		if (!flag)
		{
			LobbyInterface eOSLobbyInterface = instance.GetEOSLobbyInterface();
			bool flag2 = (object)eOSLobbyInterface == null;
			productUserId = senderUserId;
			utf8String2 = null;
			if (!flag2)
			{
				CopyLobbyDetailsHandleByInviteIdOptions options = default;
				if (eOSLobbyInterface.CopyLobbyDetailsHandleByInviteId(ref options, out var outLobbyDetailsHandle) != Result.Success)
				{
					// not recovered: Unmanaged memory load: [3CD4F58]
					object obj2 = 0;
					// not recovered: Unmanaged memory load: [3CD87B0]
					object obj3 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					// not recovered: Method not found @1833988
					object[] array = default;
					bool flag3 = array == null;
					nint num = unchecked((nint)null);
					productUserId = (ProductUserId)(&outLobbyDetailsHandle);
					object obj4 = default;
					utf8String2 = (Utf8String)(&obj4);
					if (!flag3)
					{
						object obj5 = default;
						bool flag4 = obj5 == null;
						Utf8String utf8String3 = (Utf8String)(&obj4);
						if (!flag4)
						{
							nint num2 = (nint)array;
							// not recovered: Unmanaged memory load: [v196 @ X8_v27 (Il2CppClass<System.Object[]>)+40]
							utf8String3 = (Utf8String)0;
							// not recovered: Method not found @1833984
							bool flag5 = ex == null;
							num = unchecked((nint)null);
							productUserId = (ProductUserId)(&outLobbyDetailsHandle);
							// not recovered: Unmanaged memory load: [v196 @ X8_v27 (Il2CppClass<System.Object[]>)+40]
							utf8String2 = (Utf8String)0;
							if (flag5)
							{
								goto IL_052b;
							}
						}
						bool flag6 = array.Length == 0;
						num = unchecked((nint)null);
						productUserId = (ProductUserId)(&outLobbyDetailsHandle);
						utf8String2 = utf8String3;
						if (!flag6)
						{
							// not recovered: Unmanaged memory load: [3CE2FE8]
							object format = 0;
							object obj6 = array + 32;
							obj6 = obj5;
							// not recovered: Method not found @1833880
							Debug.LogErrorFormat((string)format, array);
							return;
						}
						goto IL_051d;
					}
				}
				else
				{
					if (outLobbyDetailsHandle == null)
					{
						// not recovered: Unmanaged memory load: [3CE2FF0]
						object message = 0;
						Debug.LogError(message);
						return;
					}
					bool flag7 = lobbyInvite == null;
					nint num = unchecked((nint)null);
					productUserId = null;
					utf8String2 = null;
					if (!flag7)
					{
						bool flag8 = lobbyInvite.Lobby == null;
						num = unchecked((nint)null);
						productUserId = null;
						utf8String2 = null;
						if (!flag8)
						{
							lobbyInvite.Lobby.InitFromLobbyDetails(outLobbyDetailsHandle);
							object obj7 = lobbyInvite + 24;
							obj7 = outLobbyDetailsHandle;
							// not recovered: Method not found @1833880
							object obj8 = lobbyInvite + 56;
							obj8 = inviteId;
							// not recovered: Method not found @1833880
							object obj9 = lobbyInvite + 32;
							obj9 = senderUserId;
							// not recovered: Method not found @1833880
							object obj10 = this + 40;
							object obj11 = obj10;
							bool flag9 = obj10 == null;
							ProductUserId productUserId2 = null;
							if (!flag9)
							{
								// not recovered: Unmanaged memory load: [v146 @ X8_v9+20]
								bool flag10 = senderUserId == (Handle)0;
								bool flag11 = !flag10;
								productUserId2 = null;
								if (flag11)
								{
									bool flag12 = Invites == null;
									num = unchecked((nint)null);
									productUserId = null;
									// not recovered: Unmanaged memory load: [v146 @ X8_v9+20]
									utf8String2 = (Utf8String)0;
									if (!flag12)
									{
										// not recovered: Unmanaged memory load: [3CE2FD8]
										object obj12 = 0;
										num = (nint)obj12;
										bool flag13 = ((Dictionary<System.__Canon, System.__Canon>)(object)Invites).TryGetValue((System.__Canon)(object)senderUserId, out System.__Canon value);
										if (value != null)
										{
											bool flag14 = Invites == null;
											productUserId = (ProductUserId)(&value);
											utf8String2 = (Utf8String)senderUserId;
											if (!flag14)
											{
												((Dictionary<System.__Canon, System.__Canon>)(object)Invites)[(System.__Canon)(object)senderUserId] = (System.__Canon)(object)lobbyInvite;
												goto IL_04ff;
											}
										}
										else
										{
											bool flag15 = Invites == null;
											productUserId = (ProductUserId)(&value);
											utf8String2 = (Utf8String)senderUserId;
											if (!flag15)
											{
												((Dictionary<System.__Canon, System.__Canon>)(object)Invites).Add((System.__Canon)(object)senderUserId, (System.__Canon)(object)lobbyInvite);
												goto IL_04ff;
											}
										}
									}
									goto IL_050f;
								}
							}
							obj10 = lobbyInvite;
							// not recovered: Method not found @1833880
							goto IL_04ff;
						}
					}
				}
			}
		}
		goto IL_050f;
		IL_04ff:
		_Dirty = true;
		return;
		IL_052b:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_051d:
		ex = new IndexOutOfRangeException();
		goto IL_052b;
		IL_050f:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_051d;
	}

	[Token(Token = "0x6000136")]
	[Address(RVA = "0x1C0A0D0", Offset = "0x1C060D0", Length = "0x21C")]
	private unsafe void OnJoinLobbyAccepted(ref JoinLobbyAcceptedCallbackInfo data)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		IndexOutOfRangeException ex = default;
		if (instance != null)
		{
			LobbyInterface eOSLobbyInterface = instance.GetEOSLobbyInterface();
			bool flag = (object)eOSLobbyInterface == null;
			ref JoinLobbyAcceptedCallbackInfo reference = ref *(JoinLobbyAcceptedCallbackInfo*)null;
			if (!flag)
			{
				CopyLobbyDetailsHandleByUiEventIdOptions options = default;
				if (eOSLobbyInterface.CopyLobbyDetailsHandleByUiEventId(ref options, out var outLobbyDetailsHandle) != Result.Success)
				{
					// not recovered: Unmanaged memory load: [3CD4F58]
					object obj = 0;
					// not recovered: Unmanaged memory load: [3CD87B0]
					object obj2 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					// not recovered: Method not found @1833988
					object[] array = default;
					bool flag2 = array == null;
					object obj3 = 0;
					nint num = (nint)(&outLobbyDetailsHandle);
					object obj4 = default;
					reference = ref *(JoinLobbyAcceptedCallbackInfo*)(&obj4);
					if (!flag2)
					{
						object obj5 = default;
						bool flag3 = obj5 == null;
						ref JoinLobbyAcceptedCallbackInfo reference2 = ref *(JoinLobbyAcceptedCallbackInfo*)(&obj4);
						if (!flag3)
						{
							nint num2 = (nint)array;
							// not recovered: Unmanaged memory load: [v137 @ X8_v18 (Il2CppClass<System.Object[]>)+40]
							reference2 = ref *(JoinLobbyAcceptedCallbackInfo*)null;
							// not recovered: Method not found @1833984
							bool flag4 = ex == null;
							obj3 = 0;
							num = (nint)(&outLobbyDetailsHandle);
							// not recovered: Unmanaged memory load: [v137 @ X8_v18 (Il2CppClass<System.Object[]>)+40]
							reference = ref *(JoinLobbyAcceptedCallbackInfo*)null;
							if (flag4)
							{
								goto IL_02ef;
							}
						}
						bool flag5 = array.Length == 0;
						obj3 = 0;
						num = (nint)(&outLobbyDetailsHandle);
						reference = ref reference2;
						if (!flag5)
						{
							// not recovered: Unmanaged memory load: [3CE2FF8]
							object format = 0;
							object obj6 = array + 32;
							obj6 = obj5;
							// not recovered: Method not found @1833880
							Debug.LogErrorFormat((string)format, array);
							return;
						}
						goto IL_02e1;
					}
				}
				else
				{
					if (outLobbyDetailsHandle == null)
					{
						// not recovered: Unmanaged memory load: [3CE3000]
						object message = 0;
						Debug.LogError(message);
						return;
					}
					// not recovered: Unmanaged memory load: [3CE2A90]
					object obj7 = 0;
					Lobby lobby = new Lobby();
					bool flag6 = lobby == null;
					object obj3 = 0;
					nint num = unchecked((nint)null);
					reference = ref *(JoinLobbyAcceptedCallbackInfo*)null;
					if (!flag6)
					{
						lobby.InitFromLobbyDetails(outLobbyDetailsHandle);
						JoinLobby(lobby.Id, outLobbyDetailsHandle, presenceEnabled: true, null);
						PopLobbyInvite();
						return;
					}
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_02e1;
		IL_02ef:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_02e1:
		ex = new IndexOutOfRangeException();
		goto IL_02ef;
	}

	[Token(Token = "0x6000137")]
	[Address(RVA = "0x1C0A614", Offset = "0x1C06614", Length = "0x214")]
	private unsafe void OnLobbyInviteReceived(ref LobbyInviteReceivedCallbackInfo data)
	{
		CopyLobbyDetailsHandleByInviteIdOptions copyLobbyDetailsHandleByInviteIdOptions = (CopyLobbyDetailsHandleByInviteIdOptions)data.InviteId__BackingField;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		IndexOutOfRangeException ex = default;
		if (instance != null)
		{
			LobbyInterface eOSLobbyInterface = instance.GetEOSLobbyInterface();
			bool flag = (object)eOSLobbyInterface == null;
			copyLobbyDetailsHandleByInviteIdOptions = (CopyLobbyDetailsHandleByInviteIdOptions)0;
			if (!flag)
			{
				CopyLobbyDetailsHandleByInviteIdOptions options = default;
				if (eOSLobbyInterface.CopyLobbyDetailsHandleByInviteId(ref options, out var outLobbyDetailsHandle) == Result.Success)
				{
					if (outLobbyDetailsHandle == null)
					{
						// not recovered: Unmanaged memory load: [3CE2FF0]
						object message = 0;
						Debug.LogError(message);
					}
					else
					{
						string inviteId = data.InviteId__BackingField;
						OnLobbyInvite(inviteId, data.TargetUserId__BackingField);
					}
					return;
				}
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj = 0;
				// not recovered: Unmanaged memory load: [3CD87B0]
				object obj2 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				// not recovered: Method not found @1833988
				object[] array = default;
				bool flag2 = array == null;
				object obj3 = 0;
				nint num = (nint)(&outLobbyDetailsHandle);
				object obj4 = default;
				copyLobbyDetailsHandleByInviteIdOptions = (CopyLobbyDetailsHandleByInviteIdOptions)(&obj4);
				if (!flag2)
				{
					object obj5 = default;
					bool flag3 = obj5 == null;
					CopyLobbyDetailsHandleByInviteIdOptions copyLobbyDetailsHandleByInviteIdOptions2 = (CopyLobbyDetailsHandleByInviteIdOptions)(&obj4);
					if (!flag3)
					{
						nint num2 = (nint)array;
						// not recovered: Unmanaged memory load: [v136 @ X8_v19 (Il2CppClass<System.Object[]>)+40]
						copyLobbyDetailsHandleByInviteIdOptions2 = (CopyLobbyDetailsHandleByInviteIdOptions)0;
						// not recovered: Method not found @1833984
						bool flag4 = ex == null;
						obj3 = 0;
						num = (nint)(&outLobbyDetailsHandle);
						// not recovered: Unmanaged memory load: [v136 @ X8_v19 (Il2CppClass<System.Object[]>)+40]
						copyLobbyDetailsHandleByInviteIdOptions = (CopyLobbyDetailsHandleByInviteIdOptions)0;
						if (flag4)
						{
							goto IL_029d;
						}
					}
					bool flag5 = array.Length == 0;
					obj3 = 0;
					num = (nint)(&outLobbyDetailsHandle);
					copyLobbyDetailsHandleByInviteIdOptions = copyLobbyDetailsHandleByInviteIdOptions2;
					if (!flag5)
					{
						// not recovered: Unmanaged memory load: [3CE2FE8]
						object format = 0;
						object obj6 = array + 32;
						obj6 = obj5;
						// not recovered: Method not found @1833880
						Debug.LogErrorFormat((string)format, array);
						return;
					}
					goto IL_028f;
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_028f;
		IL_028f:
		ex = new IndexOutOfRangeException();
		goto IL_029d;
		IL_029d:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000138")]
	[Address(RVA = "0x1C0A828", Offset = "0x1C06828", Length = "0x220")]
	private unsafe void OnLobbyInviteAccepted(ref LobbyInviteAcceptedCallbackInfo data)
	{
		Handle handle = (Handle)(object)data.InviteId__BackingField;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		IndexOutOfRangeException ex = default;
		if (instance != null)
		{
			LobbyInterface eOSLobbyInterface = instance.GetEOSLobbyInterface();
			bool flag = (object)eOSLobbyInterface == null;
			handle = null;
			if (!flag)
			{
				CopyLobbyDetailsHandleByInviteIdOptions options = default;
				if (eOSLobbyInterface.CopyLobbyDetailsHandleByInviteId(ref options, out var outLobbyDetailsHandle) != Result.Success)
				{
					// not recovered: Unmanaged memory load: [3CD4F58]
					object obj = 0;
					// not recovered: Unmanaged memory load: [3CD87B0]
					object obj2 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					// not recovered: Method not found @1833988
					object[] array = default;
					bool flag2 = array == null;
					object obj3 = 0;
					nint num = (nint)(&outLobbyDetailsHandle);
					object obj4 = default;
					handle = (Handle)(&obj4);
					if (!flag2)
					{
						object obj5 = default;
						bool flag3 = obj5 == null;
						Handle handle2 = (Handle)(&obj4);
						if (!flag3)
						{
							nint num2 = (nint)array;
							// not recovered: Unmanaged memory load: [v144 @ X8_v18 (Il2CppClass<System.Object[]>)+40]
							handle2 = (Handle)0;
							// not recovered: Method not found @1833984
							bool flag4 = ex == null;
							obj3 = 0;
							num = (nint)(&outLobbyDetailsHandle);
							// not recovered: Unmanaged memory load: [v144 @ X8_v18 (Il2CppClass<System.Object[]>)+40]
							handle = (Handle)0;
							if (flag4)
							{
								goto IL_02e4;
							}
						}
						bool flag5 = array.Length == 0;
						obj3 = 0;
						num = (nint)(&outLobbyDetailsHandle);
						handle = handle2;
						if (!flag5)
						{
							// not recovered: Unmanaged memory load: [3CE3030]
							object format = 0;
							object obj6 = array + 32;
							obj6 = obj5;
							// not recovered: Method not found @1833880
							Debug.LogErrorFormat((string)format, array);
							return;
						}
						goto IL_02d6;
					}
				}
				else
				{
					if (outLobbyDetailsHandle == null)
					{
						// not recovered: Unmanaged memory load: [3CE3038]
						object message = 0;
						Debug.LogError(message);
						return;
					}
					// not recovered: Unmanaged memory load: [3CE2A90]
					object obj7 = 0;
					Lobby lobby = new Lobby();
					bool flag6 = lobby == null;
					object obj3 = 0;
					nint num = unchecked((nint)null);
					handle = null;
					if (!flag6)
					{
						lobby.InitFromLobbyDetails(outLobbyDetailsHandle);
						JoinLobby(lobby.Id, outLobbyDetailsHandle, presenceEnabled: true, null);
						return;
					}
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_02d6;
		IL_02e4:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_02d6:
		ex = new IndexOutOfRangeException();
		goto IL_02e4;
	}

	[Token(Token = "0x6000139")]
	[Address(RVA = "0x1C09CBC", Offset = "0x1C05CBC", Length = "0xD8")]
	private void PopLobbyInvite()
	{
		// not recovered: Method not found @26BEC84
		object obj = default;
		if ((nint)obj >= 1)
		{
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = ((Dictionary<System.__Canon, System.__Canon>)(object)Invites).GetEnumerator();
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = default;
			bool flag = enumerator2.MoveNext();
			object obj2 = this + 40;
			object obj3 = default;
			obj2 = obj3;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v92 @ X19_v5-8]
			System.__Canon key = default;
			bool flag2 = ((Dictionary<System.__Canon, System.__Canon>)0).Remove(key);
		}
		else
		{
			object obj4 = this + 40;
			obj4 = 0;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600013A")]
	[Address(RVA = "0x1C0AA48", Offset = "0x1C06A48", Length = "0xB8")]
	private void HackWorkaroundRTCInitIssues()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		RTCInterface eOSRTCInterface = instance.GetEOSRTCInterface();
		RTCAudioInterface audioInterface = eOSRTCInterface.GetAudioInterface();
		GetAudioInputDevicesCountOptions options = default;
		uint audioInputDevicesCount = audioInterface.GetAudioInputDevicesCount(ref options);
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		RTCInterface eOSRTCInterface2 = instance2.GetEOSRTCInterface();
		RTCAudioInterface audioInterface2 = eOSRTCInterface2.GetAudioInterface();
		GetAudioOutputDevicesCountOptions options2 = default;
		uint audioOutputDevicesCount = audioInterface2.GetAudioOutputDevicesCount(ref options2);
	}

	[Token(Token = "0x600013B")]
	[Address(RVA = "0x1C04970", Offset = "0x1C00970", Length = "0x138")]
	private void AddLocalUserAttributes()
	{
		EOSUserInfoManager userInfoManager = UserInfoManager;
		// not recovered: Unmanaged memory load: [v37 @ X8_v3 (PlayEveryWare.EpicOnlineServices.Samples.EOSUserInfoManager)+20]
		string text = (Utf8String)0;
		if (!string.IsNullOrEmpty(text))
		{
			// not recovered: Unmanaged memory load: [3CE2D08]
			object message = 0;
			Debug.Log(message);
			// not recovered: Unmanaged memory load: [3CE23E8]
			object obj = 0;
			LobbyAttribute lobbyAttribute = new LobbyAttribute();
			// not recovered: Unmanaged memory load: [3CE2AA0]
			object obj2 = 0;
			object obj3 = lobbyAttribute + 24;
			obj3 = obj2;
			// not recovered: Method not found @1833880
			object obj4 = lobbyAttribute + 72;
			obj4 = text;
			// not recovered: Method not found @1833880
			lobbyAttribute.ValueType = AttributeType.String;
			SetMemberAttribute(lobbyAttribute);
		}
	}

	[Token(Token = "0x600013C")]
	[Address(RVA = "0x1C0A2EC", Offset = "0x1C062EC", Length = "0x328")]
	public unsafe void JoinLobby(string lobbyId, LobbyDetails lobbyDetails, bool presenceEnabled, OnLobbyCallback JoinLobbyCompleted)
	{
		HackWorkaroundRTCInitIssues();
		object message;
		if (string.IsNullOrEmpty(lobbyId))
		{
			// not recovered: Unmanaged memory load: [3CE3018]
			object obj = 0;
			message = obj;
		}
		else
		{
			if (!(lobbyDetails == null))
			{
				Lobby currentLobby = CurrentLobby;
				if (string.IsNullOrEmpty(currentLobby.Id))
				{
					// not recovered: Method not found @1833880
					EOSManager.EOSSingleton instance = EOSManager.Instance;
					// not recovered: Unmanaged memory load: [3CD8890]
					object obj2 = 0;
					object obj3 = obj2;
					goto IL_02c5;
				}
				Lobby currentLobby2 = CurrentLobby;
				if (string.Equals(currentLobby2.Id, lobbyId, StringComparison.OrdinalIgnoreCase))
				{
					// not recovered: Unmanaged memory load: [3CE3028]
					object message2 = 0;
					Debug.LogError(message2);
					return;
				}
				LeaveLobby(null);
				// not recovered: Unmanaged memory load: [3CE3010]
				object message3 = 0;
				Debug.LogError(message3);
				if (JoinLobbyCompleted == null)
				{
					return;
				}
				IntPtr method_code = ((Delegate)JoinLobbyCompleted).method_code;
				IntPtr method = ((Delegate)JoinLobbyCompleted).method;
				object obj4 = 38;
				goto IL_02ae;
			}
			// not recovered: Unmanaged memory load: [3CE3020]
			object obj5 = 0;
			message = obj5;
		}
		Debug.LogError(message);
		if (JoinLobbyCompleted != null)
		{
			IntPtr method_code = ((Delegate)JoinLobbyCompleted).method_code;
			IntPtr method = ((Delegate)JoinLobbyCompleted).method;
			object obj4 = 10;
			goto IL_02ae;
		}
		return;
		IL_02ae:
		IntPtr invoke_impl = ((Delegate)JoinLobbyCompleted).invoke_impl;
		// not recovered: Indirect jump: v217 @ X3_v2 (System.IntPtr) (should have been resolved before IL gen)
		goto IL_02c5;
		IL_02c5:
		// not recovered: Unmanaged memory load: [v304 @ X0_v34+98]
		object obj6 = 0;
		JoinLobbyOptions options = default;
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 8));
		// not recovered: Method not found @1833880
		object obj8 = this + 168;
		if (obj8 != null)
		{
			/*Error: End of method reached without returning.*/;
		}
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		LobbyInterface eOSLobbyInterface = instance2.GetEOSLobbyInterface();
		// not recovered: Unmanaged memory load: [3CDB3A0]
		object obj9 = 0;
		object obj10 = default;
		OnJoinLobbyCallback completionDelegate = new OnJoinLobbyCallback(this, (IntPtr)obj10);
		// not recovered: Unmanaged memory load: [3CE3008]
		obj10 = 0;
		eOSLobbyInterface.JoinLobby(ref options, JoinLobbyCompleted, completionDelegate);
	}

	[Token(Token = "0x600013D")]
	[Address(RVA = "0x1C0AB00", Offset = "0x1C06B00", Length = "0x30C")]
	private unsafe void OnJoinLobbyCompleted(ref JoinLobbyCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		object obj = data.ClientData__BackingField;
		object obj3;
		if (data.ClientData__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CE2CE8]
			object obj2 = 0;
			obj3 = ((obj != obj2) ? null : data.ClientData__BackingField);
		}
		else
		{
			obj3 = null;
		}
		string text;
		IndexOutOfRangeException ex = default;
		string text2;
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj4 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			bool flag = array == null;
			object obj6 = default;
			text = (string)(&obj6);
			if (!flag)
			{
				object obj7 = default;
				bool flag2 = obj7 == null;
				text = (string)(&obj6);
				if (!flag2)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v248 @ X8_v43 (Il2CppClass<System.Object[]>)+40]
					text = (string)0;
					// not recovered: Method not found @1833984
					bool flag3 = ex == null;
					// not recovered: Unmanaged memory load: [v248 @ X8_v43 (Il2CppClass<System.Object[]>)+40]
					text2 = (string)0;
					if (flag3)
					{
						goto IL_042d;
					}
				}
				if (array.Length != 0)
				{
					object obj8 = array + 32;
					obj8 = obj7;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE3048]
					object format = 0;
					Debug.LogErrorFormat((string)format, array);
					string text3 = data.LobbyId__BackingField;
					_Dirty = true;
					PopLobbyInvite();
					if (obj3 != null)
					{
						// not recovered: Indirect call: [v67 @ X23_v3 (System.Object)+18] (should have been resolved before IL gen)
					}
					return;
				}
				goto IL_0417;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE3040]
			object message = 0;
			Debug.Log(message);
			Lobby currentLobby = CurrentLobby;
			bool flag4 = CurrentLobby == null;
			text = null;
			if (!flag4)
			{
				bool flag5 = string.IsNullOrEmpty(currentLobby.Id);
				Lobby currentLobby2 = CurrentLobby;
				Utf8String utf8String;
				if (flag5)
				{
					utf8String = data.LobbyId__BackingField;
				}
				else
				{
					bool flag6 = CurrentLobby == null;
					text = null;
					if (flag6)
					{
						goto IL_0409;
					}
					string b = data.LobbyId__BackingField;
					bool flag7 = string.Equals(currentLobby2.Id, b);
					bool flag8 = !flag7;
					object obj9 = !flag8;
					if (obj9 == null)
					{
						LeaveLobby(null);
					}
					currentLobby2 = CurrentLobby;
					utf8String = data.LobbyId__BackingField;
					nint num2 = unchecked((nint)null);
				}
				string text4 = utf8String;
				bool flag9 = currentLobby2 == null;
				text = null;
				if (!flag9)
				{
					currentLobby2.InitFromLobbyHandle(text4);
					Lobby currentLobby3 = CurrentLobby;
					bool flag10 = CurrentLobby == null;
					text = text4;
					if (!flag10)
					{
						if (~(currentLobby3.RTCRoomEnabled ? 1u : 0u) == 0)
						{
							SubscribeToRTCEvents();
						}
						_Dirty = true;
						PopLobbyInvite();
						if (obj3 != null)
						{
							// not recovered: Unmanaged memory load: [v67 @ X23_v3 (System.Object)+28]
							nint num2 = 0;
							// not recovered: Indirect call: [v67 @ X23_v3 (System.Object)+18] (should have been resolved before IL gen)
						}
						OnCurrentLobbyChanged(LobbyChangeType.Join);
						return;
					}
				}
			}
		}
		goto IL_0409;
		IL_0417:
		ex = new IndexOutOfRangeException();
		text2 = text;
		goto IL_042d;
		IL_0409:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0417;
		IL_042d:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x600013E")]
	[Address(RVA = "0x1C0AE0C", Offset = "0x1C06E0C", Length = "0x234")]
	private unsafe void OnLeaveLobbyCompleted(ref LeaveLobbyCallbackInfo data)
	{
		if (!data.ResultCode__BackingField.IsOperationComplete())
		{
			return;
		}
		object obj = data.ClientData__BackingField;
		object obj3;
		if (data.ClientData__BackingField != null)
		{
			// not recovered: Unmanaged memory load: [3CE2CE8]
			object obj2 = 0;
			obj3 = ((obj != obj2) ? null : data.ClientData__BackingField);
		}
		else
		{
			obj3 = null;
		}
		object obj6;
		IndexOutOfRangeException ex = default;
		object obj9;
		if (data.ResultCode__BackingField != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj4 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			bool flag = array == null;
			object obj7 = default;
			obj6 = (object)(&obj7);
			if (!flag)
			{
				object obj8 = default;
				bool flag2 = obj8 == null;
				obj6 = (object)(&obj7);
				if (!flag2)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v236 @ X8_v31 (Il2CppClass<System.Object[]>)+40]
					obj6 = 0;
					// not recovered: Method not found @1833984
					bool flag3 = ex == null;
					// not recovered: Unmanaged memory load: [v236 @ X8_v31 (Il2CppClass<System.Object[]>)+40]
					obj9 = 0;
					if (flag3)
					{
						goto IL_02b8;
					}
				}
				if (array.Length != 0)
				{
					object obj10 = array + 32;
					obj10 = obj8;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE3058]
					object format = 0;
					Debug.LogFormat((string)format, array);
					if (obj3 != null)
					{
						// not recovered: Indirect call: [v63 @ X22_v3 (System.Object)+18] (should have been resolved before IL gen)
					}
					return;
				}
				goto IL_02a2;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE3050]
			object obj11 = 0;
			Utf8String utf8String = (string)obj11;
			Utf8String message = utf8String + data.LobbyId__BackingField;
			Debug.Log(message);
			bool flag4 = CurrentLobby == null;
			obj6 = 0;
			if (!flag4)
			{
				CurrentLobby.Clear();
				if (obj3 != null)
				{
					// not recovered: Indirect call: [v63 @ X22_v3 (System.Object)+18] (should have been resolved before IL gen)
				}
				OnCurrentLobbyChanged(LobbyChangeType.Leave);
				return;
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_02a2;
		IL_02a2:
		ex = new IndexOutOfRangeException();
		obj9 = obj6;
		goto IL_02b8;
		IL_02b8:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x600013F")]
	[Address(RVA = "0x1C0B040", Offset = "0x1C07040", Length = "0x200")]
	public unsafe void DeclineLobbyInvite()
	{
		if (CurrentInvite != null && CurrentInvite.IsValid())
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v143 @ X0_v13+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v150 @ X8_v11+10]
			if (((ProductUserId)0).IsValid())
			{
				LobbyInvite currentInvite = CurrentInvite;
				Utf8String utf8String = currentInvite.InviteId;
				// not recovered: Method not found @1833880
				RejectInviteOptions options = default;
				object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 8));
				// not recovered: Method not found @1833880
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				LobbyInterface eOSLobbyInterface = instance2.GetEOSLobbyInterface();
				// not recovered: Unmanaged memory load: [3CE3068]
				object obj5 = 0;
				object obj6 = default;
				OnRejectInviteCallback completionDelegate = new OnRejectInviteCallback(this, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CE3060]
				obj6 = 0;
				eOSLobbyInterface.RejectInvite(ref options, null, completionDelegate);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CE3070]
				object message = 0;
				Debug.LogError(message);
			}
		}
	}

	[Token(Token = "0x6000140")]
	[Address(RVA = "0x1C0B240", Offset = "0x1C07240", Length = "0x17C")]
	private unsafe void OnDeclineInviteCompleted(ref RejectInviteCallbackInfo data)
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
					// not recovered: Unmanaged memory load: [v126 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
					obj4 = 0;
					// not recovered: Method not found @1833984
					bool flag2 = ex == null;
					// not recovered: Unmanaged memory load: [v126 @ X8_v23 (Il2CppClass<System.Object[]>)+40]
					obj6 = 0;
					if (flag2)
					{
						goto IL_01ae;
					}
				}
				if (array.Length != 0)
				{
					object obj7 = array + 32;
					obj7 = obj3;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE3080]
					object format = 0;
					Debug.LogErrorFormat((string)format, array);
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
			goto IL_01ae;
		}
		// not recovered: Unmanaged memory load: [3CE3078]
		object message = 0;
		Debug.Log(message);
		PopLobbyInvite();
		return;
		IL_01ae:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000141")]
	[Address(RVA = "0x1C0B3BC", Offset = "0x1C073BC", Length = "0x10C")]
	public void AcceptCurrentLobbyInvite(bool enablePresence, OnLobbyCallback AcceptLobbyInviteCompleted)
	{
		while (CurrentInvite == null || !CurrentInvite.IsValid())
		{
			// not recovered: Unmanaged memory load: [3CE3088]
			object message = 0;
			Debug.LogError(message);
			IntPtr method_code = ((Delegate)AcceptLobbyInviteCompleted).method_code;
			IntPtr method = ((Delegate)AcceptLobbyInviteCompleted).method;
			IntPtr invoke_impl = ((Delegate)AcceptLobbyInviteCompleted).invoke_impl;
			// not recovered: Indirect jump: v79 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CE3090]
		object message2 = 0;
		Debug.Log(message2);
		LobbyInvite currentInvite = CurrentInvite;
		Lobby lobby = currentInvite.Lobby;
		JoinLobby(lobby.Id, currentInvite.LobbyInfo, enablePresence, AcceptLobbyInviteCompleted);
	}

	[Token(Token = "0x6000142")]
	[Address(RVA = "0x1C0B4C8", Offset = "0x1C074C8", Length = "0x108")]
	public void AcceptLobbyInvite(LobbyInvite lobbyInvite, bool enablePresence, OnLobbyCallback AcceptLobbyInviteCompleted)
	{
		while (lobbyInvite == null || !lobbyInvite.IsValid())
		{
			// not recovered: Unmanaged memory load: [3CE3098]
			object message = 0;
			Debug.LogError(message);
			IntPtr method_code = ((Delegate)AcceptLobbyInviteCompleted).method_code;
			IntPtr method = ((Delegate)AcceptLobbyInviteCompleted).method;
			IntPtr invoke_impl = ((Delegate)AcceptLobbyInviteCompleted).invoke_impl;
			// not recovered: Indirect jump: v82 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CE30A0]
		object message2 = 0;
		Debug.Log(message2);
		Lobby lobby = lobbyInvite.Lobby;
		JoinLobby(lobby.Id, lobbyInvite.LobbyInfo, enablePresence, AcceptLobbyInviteCompleted);
	}
}
