using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.Presence;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000098")]
public class UICustomInvitesMenu : SampleMenuWithFriends
{
	[Header("Custom Invites UI")]
	[Token(Token = "0x400029B")]
	[FieldOffset(Offset = "0x38")]
	public UIConsoleInputField PayloadInputField;

	[Token(Token = "0x400029C")]
	[FieldOffset(Offset = "0x40")]
	public Transform PendingInvitesParent;

	[Token(Token = "0x400029D")]
	[FieldOffset(Offset = "0x48")]
	public UICustomInviteEntry PendingInviteEntryPrefab;

	[Token(Token = "0x400029E")]
	[FieldOffset(Offset = "0x50")]
	public Text InviteLogText;

	[Tooltip("If true, EOS_CustomInvites_DisableRequestToJoin is called whenever this sample menu is shown.")]
	[Token(Token = "0x400029F")]
	[FieldOffset(Offset = "0x58")]
	public bool DisableRequestToJoinOnShow;

	[Token(Token = "0x40002A0")]
	[FieldOffset(Offset = "0x60")]
	private EOSCustomInvitesManager CustomInvitesManager;

	[Token(Token = "0x40002A1")]
	[FieldOffset(Offset = "0x68")]
	private EOSFriendsManager FriendsManager;

	[Token(Token = "0x40002A2")]
	[FieldOffset(Offset = "0x70")]
	private List<UICustomInviteEntry> PendingInviteEntries;

	[Token(Token = "0x40002A3")]
	[FieldOffset(Offset = "0x78")]
	private bool PayloadSet;

	[Token(Token = "0x60003B6")]
	[Address(RVA = "0x1C36634", Offset = "0x1C32634", Length = "0x1C4")]
	protected override void Awake()
	{
		base.Awake();
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE4568]
		object obj = 0;
		// not recovered: Method not found @207FFB0
		object obj2 = this + 104;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CE4560]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CE4558]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE4578]
		object obj6 = 0;
		// not recovered: Method not found @207FFB0
		object obj7 = this + 96;
		object obj8 = default;
		obj7 = obj8;
		// not recovered: Method not found @1833880
		Action<System.__Canon> callback = new Action<System.__Canon>(this, (IntPtr)obj6);
		// not recovered: Unmanaged memory load: [3CE4570]
		object obj9 = 0;
		((EOSCustomInvitesManager)obj7).AddNotifyCustomInviteReceived((Action<CustomInviteData>)callback);
		Action<System.__Canon> callback2 = new Action<System.__Canon>(this, (IntPtr)obj9);
		// not recovered: Unmanaged memory load: [3CE4580]
		object obj10 = 0;
		CustomInvitesManager.AddNotifyCustomInviteAccepted((Action<CustomInviteData>)callback2);
		Action<System.__Canon> callback3 = new Action<System.__Canon>(this, (IntPtr)obj10);
		CustomInvitesManager.AddNotifyCustomInviteRejected((Action<CustomInviteData>)callback3);
	}

	[Token(Token = "0x60003B7")]
	[Address(RVA = "0x1C367F8", Offset = "0x1C327F8", Length = "0x1A0")]
	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (CustomInvitesManager != null)
		{
			// not recovered: Unmanaged memory load: [3CE4558]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE4578]
			object obj2 = 0;
			Action<System.__Canon> callback = new Action<System.__Canon>(this, (IntPtr)obj2);
			CustomInvitesManager.RemoveNotifyCustomInviteReceived((Action<CustomInviteData>)callback);
			if (CustomInvitesManager != null)
			{
				object obj3 = default;
				Action<System.__Canon> callback2 = new Action<System.__Canon>(this, (IntPtr)obj3);
				// not recovered: Unmanaged memory load: [3CE4570]
				obj3 = 0;
				CustomInvitesManager.RemoveNotifyCustomInviteAccepted((Action<CustomInviteData>)callback2);
				if (CustomInvitesManager != null)
				{
					object obj4 = default;
					Action<System.__Canon> callback3 = new Action<System.__Canon>(this, (IntPtr)obj4);
					// not recovered: Unmanaged memory load: [3CE4580]
					obj4 = 0;
					CustomInvitesManager.RemoveNotifyCustomInviteRejected((Action<CustomInviteData>)callback3);
				}
			}
		}
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		instance.RemoveManager<T>();
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		instance2.RemoveManager<T>();
	}

	[Token(Token = "0x60003B8")]
	[Address(RVA = "0x1C36998", Offset = "0x1C32998", Length = "0xCC")]
	protected override void HideInternal()
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v65 @ X0_v9+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v67 @ X8_v7+10]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v67 @ X8_v7+10]
			if (((ProductUserId)0).IsValid() && CustomInvitesManager != null)
			{
				CustomInvitesManager.ClearPayload();
			}
		}
	}

	[Token(Token = "0x60003B9")]
	[Address(RVA = "0x1C36A64", Offset = "0x1C32A64", Length = "0x3A4")]
	protected unsafe override void ShowInternal()
	{
		UIConsoleInputField payloadInputField = PayloadInputField;
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v145 @ X8_v7+98]
		object text = 0;
		payloadInputField.InputField.text = (string)text;
		CustomInvitesManager.ClearPayload();
		bool flag = (byte)(~(DisableRequestToJoinOnShow ? 1u : 0u)) != 0;
		object obj3 = 0;
		if (!flag)
		{
			Result result = CustomInvitesManager.DisableRequestToJoin();
			bool flag2 = result == Result.Success;
			obj3 = 0;
			if (!flag2)
			{
				Text inviteLogText = InviteLogText;
				nint num = (nint)inviteLogText;
				// not recovered: Indirect call: [v219 @ X8_v38 (Il2CppClass<UnityEngine.UI.Text>)+5D0] (should have been resolved before IL gen)
				// not recovered: Unmanaged memory load: [3CD87B0]
				object obj4 = 0;
				// not recovered: Method not found @1833988
				// not recovered: Unmanaged memory load: [3CE45B0]
				object format = 0;
				object arg = default;
				string text2 = string.Format((string)format, arg);
				string text4 = default;
				string text3 = text4 + text2;
				nint num2 = (nint)inviteLogText;
				// not recovered: Unmanaged memory load: [v206 @ X8_v44 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
				obj3 = 0;
				// not recovered: Indirect call: [v206 @ X8_v44 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
			}
		}
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		PresenceInterface eOSPresenceInterface = instance.GetEOSPresenceInterface();
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		// not recovered: Unmanaged memory load: [3CD8890]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v257 @ X0_v16+98]
		object obj7 = 0;
		// not recovered: Method not found @1833880
		CreatePresenceModificationOptions options = default;
		Result result2 = eOSPresenceInterface.CreatePresenceModification(ref options, out var outPresenceModificationHandle);
		bool flag3 = result2 == Result.Success;
		object obj8 = !flag3;
		if (obj8 == null)
		{
			PresenceModificationSetStatusOptions options2 = default;
			Result result3 = outPresenceModificationHandle.SetStatus(ref options2);
			// not recovered: Unmanaged memory load: [3CE45A8]
			object obj9 = 0;
			Utf8String utf8String = (string)obj9;
			// not recovered: Method not found @1833880
			PresenceModificationSetJoinInfoOptions options3 = default;
			Result result4 = outPresenceModificationHandle.SetJoinInfo(ref options3);
			EOSManager.EOSSingleton instance3 = EOSManager.Instance;
			object obj10 = obj5;
			// not recovered: Unmanaged memory load: [v300 @ X0_v36+98]
			object obj11 = 0;
			// not recovered: Method not found @1833880
			SetPresenceOptions options4 = default;
			object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options4, 8));
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CE45A0]
			object obj13 = 0;
			object obj14 = obj13;
			// not recovered: Unmanaged memory load: [v316 @ X0_v42+98]
			object obj15 = 0;
			// not recovered: Unmanaged memory load: [v318 @ X8_v30+8]
			SetPresenceCompleteCallback completionDelegate = (SetPresenceCompleteCallback)0;
			// not recovered: Unmanaged memory load: [v318 @ X8_v30+8]
			bool flag4 = (nint)0 == 0;
			object obj16 = !flag4;
			if (obj16 == null)
			{
				// not recovered: Unmanaged memory load: [3CE1878]
				object obj17 = 0;
				object obj18 = default;
				SetPresenceCompleteCallback setPresenceCompleteCallback = new SetPresenceCompleteCallback(obj15, (IntPtr)obj18);
				// not recovered: Unmanaged memory load: [3CE4598]
				obj18 = 0;
				object obj19 = obj13;
				// not recovered: Unmanaged memory load: [v342 @ X8_v34+98]
				object obj20 = 0;
				// not recovered: Unmanaged memory load: [v342 @ X8_v34+98]
				object obj21 = (nint)0 + (nint)8;
				// not recovered: Method not found @1833880
				completionDelegate = setPresenceCompleteCallback;
			}
			eOSPresenceInterface.SetPresence(ref options4, null, completionDelegate);
			outPresenceModificationHandle.Release();
		}
	}

	[Token(Token = "0x60003BA")]
	[Address(RVA = "0x1C36E08", Offset = "0x1C32E08", Length = "0x80")]
	private string GetSenderName(CustomInviteData InviteData)
	{
		if (InviteData != null && FriendsManager != null)
		{
			EpicAccountId accountMapping = FriendsManager.GetAccountMapping(InviteData.Sender);
			if (FriendsManager != null)
			{
				string displayName = FriendsManager.GetDisplayName(accountMapping);
				if (string.IsNullOrEmpty(displayName))
				{
					ProductUserId sender = InviteData.Sender;
					if ((object)InviteData.Sender == null)
					{
						goto IL_00fb;
					}
					nint num = (nint)sender;
					// not recovered: Indirect jump: [v50 @ X8_v3 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
				}
				return displayName;
			}
		}
		goto IL_00fb;
		IL_00fb:
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x60003BB")]
	[Address(RVA = "0x1C36E88", Offset = "0x1C32E88", Length = "0x1D8")]
	private void OnInviteReceived(CustomInviteData InviteData)
	{
		// not recovered: Unmanaged memory load: [3CE45D8]
		object obj = 0;
		// not recovered: Method not found @1F3AE00
		string senderName = GetSenderName(InviteData);
		UICustomInviteEntry uICustomInviteEntry = default;
		if ((object)uICustomInviteEntry != null)
		{
			// not recovered: Unmanaged memory load: [3CE45B8]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [3CE45C0]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE45C8]
			object obj4 = 0;
			uICustomInviteEntry.SetInviteData(InviteData, senderName);
			Action<System.__Canon> action = new Action<System.__Canon>(CustomInvitesManager, (IntPtr)obj3);
			Action<System.__Canon> action2 = new Action<System.__Canon>(CustomInvitesManager, (IntPtr)obj4);
			object obj5 = uICustomInviteEntry + 48;
			obj5 = action;
			// not recovered: Method not found @1833880
			object obj6 = uICustomInviteEntry + 56;
			obj6 = action2;
			// not recovered: Method not found @1833880
			List<System.__Canon> pendingInviteEntries = (List<System.__Canon>)(object)PendingInviteEntries;
			if (PendingInviteEntries != null)
			{
				System.__Canon[] items = pendingInviteEntries._items;
				int version = pendingInviteEntries._version + 1;
				pendingInviteEntries._version = version;
				if (pendingInviteEntries._items != null)
				{
					bool flag = pendingInviteEntries._size < items.Length;
					object obj7 = !flag;
					if (obj7 == null)
					{
						int size = pendingInviteEntries._size + 1;
						pendingInviteEntries._size = size;
						bool flag2 = pendingInviteEntries._size < items.Length;
						object obj8 = !flag2;
						if (obj8 == null)
						{
							object obj9 = pendingInviteEntries._items + pendingInviteEntries._size;
							object obj10 = obj9 + 32;
							obj10 = uICustomInviteEntry;
							// not recovered: Method not found @1833880
							return;
						}
						goto IL_0244;
					}
					((List<System.__Canon>)(object)PendingInviteEntries).AddWithResize((System.__Canon)(object)uICustomInviteEntry);
					return;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0244;
		IL_0244:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60003BC")]
	[Address(RVA = "0x1C37060", Offset = "0x1C33060", Length = "0x160")]
	private void RemoveInviteEntry(CustomInviteData InviteData)
	{
		// not recovered: Unmanaged memory load: [3CE45E0]
		object obj = 0;
		object obj2 = new object();
		// not recovered: Unmanaged memory load: [3CE45F0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE45F8]
		object obj4 = 0;
		object obj5 = obj2 + 16;
		obj5 = InviteData;
		// not recovered: Method not found @1833880
		Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj4);
		System.__Canon _Canon = ((List<System.__Canon>)(object)PendingInviteEntries).Find(match);
		if ((UnityEngine.Object)(object)_Canon != null)
		{
			bool flag = ((List<System.__Canon>)(object)PendingInviteEntries).Remove(_Canon);
			GameObject obj6 = ((Component)(object)_Canon).gameObject;
			UnityEngine.Object.Destroy(obj6);
		}
	}

	[Token(Token = "0x60003BD")]
	[Address(RVA = "0x1C371C8", Offset = "0x1C331C8", Length = "0xC4")]
	private void OnInviteAccepted(CustomInviteData InviteData)
	{
		string senderName = GetSenderName(InviteData);
		Text inviteLogText = InviteLogText;
		nint num = (nint)inviteLogText;
		// not recovered: Unmanaged memory load: [3CE4600]
		object format = 0;
		// not recovered: Indirect call: [v46 @ X8_v3 (Il2CppClass<UnityEngine.UI.Text>)+5D0] (should have been resolved before IL gen)
		string text = string.Format((string)format, senderName);
		string text3 = default;
		string text2 = text3 + text;
		nint num2 = (nint)inviteLogText;
		// not recovered: Indirect call: [v65 @ X8_v5 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		RemoveInviteEntry(InviteData);
	}

	[Token(Token = "0x60003BE")]
	[Address(RVA = "0x1C3728C", Offset = "0x1C3328C", Length = "0xC4")]
	private void OnInviteRejected(CustomInviteData InviteData)
	{
		string senderName = GetSenderName(InviteData);
		Text inviteLogText = InviteLogText;
		nint num = (nint)inviteLogText;
		// not recovered: Unmanaged memory load: [3CE4608]
		object format = 0;
		// not recovered: Indirect call: [v46 @ X8_v3 (Il2CppClass<UnityEngine.UI.Text>)+5D0] (should have been resolved before IL gen)
		string text = string.Format((string)format, senderName);
		string text3 = default;
		string text2 = text3 + text;
		nint num2 = (nint)inviteLogText;
		// not recovered: Indirect call: [v65 @ X8_v5 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		RemoveInviteEntry(InviteData);
	}

	[Token(Token = "0x60003BF")]
	[Address(RVA = "0x1C37350", Offset = "0x1C33350", Length = "0xDC")]
	public void SetPayloadOnClick()
	{
		UIConsoleInputField payloadInputField = PayloadInputField;
		InputField inputField = payloadInputField.InputField;
		string text = inputField.m_Text.Trim();
		bool payloadSet;
		if (string.IsNullOrEmpty(text))
		{
			CustomInvitesManager.ClearPayload();
			payloadSet = false;
		}
		else
		{
			Utf8String payload = text;
			CustomInvitesManager.SetPayload(payload);
			payloadSet = true;
		}
		nint num = (nint)this;
		PayloadSet = payloadSet;
		// not recovered: Unmanaged memory load: [v65 @ X9_v1 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.UICustomInvitesMenu>)+218]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v65 @ X9_v1 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.UICustomInvitesMenu>)+210]
		object obj2 = 0;
		// not recovered: Indirect jump: v63 @ X3_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x60003C0")]
	[Address(RVA = "0x1C3742C", Offset = "0x1C3342C", Length = "0x100")]
	public void DisableRequestToJoinOnClick()
	{
		Result result = CustomInvitesManager.DisableRequestToJoin();
		Text inviteLogText = InviteLogText;
		nint num = (nint)inviteLogText;
		// not recovered: Indirect call: [v55 @ X8_v3 (Il2CppClass<UnityEngine.UI.Text>)+5D0] (should have been resolved before IL gen)
		string text2;
		if (result != Result.Success)
		{
			// not recovered: Unmanaged memory load: [3CD87B0]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE45B0]
			object format = 0;
			// not recovered: Method not found @1833988
			object arg = default;
			string text = string.Format((string)format, arg);
			text2 = text;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE4610]
			object obj2 = 0;
			text2 = (string)obj2;
		}
		string text4 = default;
		string text3 = text4 + text2;
		nint num2 = (nint)inviteLogText;
		// not recovered: Indirect call: [v83 @ X8_v5 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
	}

	[Token(Token = "0x60003C1")]
	[Address(RVA = "0x1C3752C", Offset = "0x1C3352C", Length = "0x5C")]
	public override FriendInteractionState GetFriendInteractionState(FriendData friendData)
	{
		FriendInteractionState result;
		if (~(PayloadSet ? 1u : 0u) == 0)
		{
			if (friendData == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (FriendInteractionState)ex;
			}
			bool flag = friendData.IsFriend();
			bool flag2 = !flag;
			result = FriendInteractionState.Disabled;
			if (!flag2)
			{
				bool flag3 = friendData.IsOnline();
				bool flag4 = !flag3;
				object obj = !flag4;
				object obj2 = ~obj;
				result = ((obj2 != null) ? FriendInteractionState.Disabled : FriendInteractionState.Enabled);
			}
		}
		else
		{
			result = FriendInteractionState.Disabled;
		}
		return result;
	}

	[Token(Token = "0x60003C2")]
	[Address(RVA = "0x1C37588", Offset = "0x1C33588", Length = "0x40")]
	public override string GetFriendInteractButtonText()
	{
		// not recovered: Unmanaged memory load: [3CE4618]
		return (string)0;
	}

	[Token(Token = "0x60003C3")]
	[Address(RVA = "0x1C375C8", Offset = "0x1C335C8", Length = "0x158")]
	public override void OnFriendInteractButtonClicked(FriendData friendData)
	{
		bool cachedFriends = FriendsManager.GetCachedFriends(out var Friends);
		object message;
		if (((Dictionary<System.__Canon, System.__Canon>)(object)Friends).TryGetValue((System.__Canon)(object)friendData.UserId, out System.__Canon _))
		{
			// not recovered: Unmanaged memory load: [v52 @ stack_-30_v3 (System.__Canon)+20]
			bool flag = (Handle)0 == null;
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj == null)
			{
				// not recovered: Unmanaged memory load: [v52 @ stack_-30_v3 (System.__Canon)+20]
				if (((ProductUserId)0).IsValid())
				{
					EOSCustomInvitesManager customInvitesManager = CustomInvitesManager;
					// not recovered: Unmanaged memory load: [v52 @ stack_-30_v3 (System.__Canon)+20]
					customInvitesManager.SendInvite((ProductUserId)0);
					return;
				}
			}
			// not recovered: Unmanaged memory load: [3CE4628]
			message = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE4620]
			message = 0;
		}
		Debug.LogError(message);
	}

	[Token(Token = "0x60003C4")]
	[Address(RVA = "0x1C37720", Offset = "0x1C33720", Length = "0xA0")]
	public UICustomInvitesMenu()
	{
		// not recovered: Unmanaged memory load: [3CE4630]
		object obj = 0;
		DisableRequestToJoinOnShow = true;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj2 = this + 112;
		obj2 = list;
		// not recovered: Method not found @1833880
		base.IsDirty__BackingField = true;
		((MonoBehaviour)this)._002Ector();
		((SampleMenu)this).RequiresAuthentication__BackingField = true;
	}
}
