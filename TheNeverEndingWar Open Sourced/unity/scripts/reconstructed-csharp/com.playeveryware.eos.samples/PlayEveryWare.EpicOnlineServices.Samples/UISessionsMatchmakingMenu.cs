using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.Logging;
using Epic.OnlineServices.Sessions;
using Unity.IL2CPP.Metadata;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000B3")]
public class UISessionsMatchmakingMenu : SampleMenuWithFriends
{
	[Token(Token = "0x20000B4")]
	protected enum OwnSessionInvitationAbilityState
	{
		[Token(Token = "0x400038B")]
		NoSessionToInviteTo,
		[Token(Token = "0x400038C")]
		InvalidSessionToInviteTo,
		[Token(Token = "0x400038D")]
		ValidSessionToInviteTo
	}

	[CompilerGenerated]
	[Token(Token = "0x4000377")]
	[FieldOffset(Offset = "0x38")]
	private OwnSessionInvitationAbilityState OwnInvitationState__BackingField;

	[Header("Sessions/Matchmaking UI - Create Options")]
	[Token(Token = "0x4000378")]
	[FieldOffset(Offset = "0x40")]
	public Text SessionNameVal;

	[Token(Token = "0x4000379")]
	[FieldOffset(Offset = "0x48")]
	public Dropdown MaxPlayersVal;

	[Token(Token = "0x400037A")]
	[FieldOffset(Offset = "0x50")]
	public Dropdown LevelVal;

	[Token(Token = "0x400037B")]
	[FieldOffset(Offset = "0x58")]
	public Dropdown PermissionVal;

	[Token(Token = "0x400037C")]
	[FieldOffset(Offset = "0x60")]
	public Toggle PresenceVal;

	[Token(Token = "0x400037D")]
	[FieldOffset(Offset = "0x68")]
	public Toggle JoinInProgressVal;

	[Token(Token = "0x400037E")]
	[FieldOffset(Offset = "0x70")]
	public Toggle InvitesAllowedVal;

	[Token(Token = "0x400037F")]
	[FieldOffset(Offset = "0x78")]
	public Toggle SanctionsVal;

	[Header("Sessions/Matchmaking UI - Session Members")]
	[Token(Token = "0x4000380")]
	[FieldOffset(Offset = "0x80")]
	public GameObject UISessionEntryPrefab;

	[Token(Token = "0x4000381")]
	[FieldOffset(Offset = "0x88")]
	public GameObject SessionContentParent;

	[Token(Token = "0x4000382")]
	[FieldOffset(Offset = "0x90")]
	public Text CurrentSessionsHeader;

	[Header("Sessions/Matchmaking UI - Search")]
	[Token(Token = "0x4000383")]
	[FieldOffset(Offset = "0x98")]
	public UIConsoleInputField SearchByLevelBox;

	[Token(Token = "0x4000384")]
	[FieldOffset(Offset = "0xA0")]
	private bool ShowSearchResults;

	[Header("Sessions/Matchmaking UI - Invite PopUp")]
	[Token(Token = "0x4000385")]
	[FieldOffset(Offset = "0xA8")]
	public GameObject UIInvitePanel;

	[Token(Token = "0x4000386")]
	[FieldOffset(Offset = "0xB0")]
	public Text InviteFromVal;

	[Token(Token = "0x4000387")]
	[FieldOffset(Offset = "0xB8")]
	public Toggle InvitePresence;

	[Token(Token = "0x4000388")]
	[FieldOffset(Offset = "0xC0")]
	private int previousFrameSessionCount;

	[Token(Token = "0x4000389")]
	[FieldOffset(Offset = "0xC4")]
	private int previousFrameResultCount;

	[Token(Token = "0x1700002F")]
	protected OwnSessionInvitationAbilityState OwnInvitationState
	{
		[CompilerGenerated]
		[Token(Token = "0x60004A8")]
		[Address(RVA = "0x1C48AC8", Offset = "0x1C44AC8", Length = "0x8")]
		get
		{
			return OwnInvitationState__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60004A9")]
		[Address(RVA = "0x1C48AD0", Offset = "0x1C44AD0", Length = "0x8")]
		set
		{
			OwnInvitationState__BackingField = value;
		}
	}

	[Token(Token = "0x17000030")]
	private EOSSessionsManager GetEOSSessionsManager
	{
		[Token(Token = "0x60004AB")]
		[Address(RVA = "0x1C48AE4", Offset = "0x1C44AE4", Length = "0x74")]
		get
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			if (instance != null)
			{
				// not recovered: Unmanaged memory load: [3CE4ED8]
				object obj = 0;
				// not recovered: Method not found @207FFB0
				EOSSessionsManager result = default;
				return result;
			}
			return (EOSSessionsManager)(object)new NullReferenceException();
		}
	}

	[Token(Token = "0x60004AA")]
	[Address(RVA = "0x1C48AD8", Offset = "0x1C44AD8", Length = "0xC")]
	public UISessionsMatchmakingMenu()
		: base(startsHidden: false)
	{
	}

	[Token(Token = "0x60004AC")]
	[Address(RVA = "0x1C48B58", Offset = "0x1C44B58", Length = "0xE0")]
	protected override void OnEnable()
	{
		base.OnEnable();
		UIInvitePanel.SetActive(value: false);
		Text inviteFromVal = InviteFromVal;
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CE4EE0]
		object obj3 = 0;
		nint num = (nint)inviteFromVal;
		// not recovered: Unmanaged memory load: [v89 @ X8_v6+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CE4EE8]
		object obj5 = 0;
		// not recovered: Indirect call: [v46 @ X9_v2 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		UISessionsMatchmakingMenu uISessionsMatchmakingMenu = default;
		EOSSessionsManager getEOSSessionsManager = uISessionsMatchmakingMenu.GetEOSSessionsManager;
		Action<System.__Canon, System.__Canon> action = new Action<System.__Canon, System.__Canon>(this, (IntPtr)obj5);
		object obj6 = getEOSSessionsManager + 160;
		obj6 = action;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60004AD")]
	[Address(RVA = "0x1C48C38", Offset = "0x1C44C38", Length = "0x88")]
	protected override void OnDestroy()
	{
		base.OnDestroy();
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		instance.RemoveManager<T>();
	}

	[Token(Token = "0x60004AE")]
	[Address(RVA = "0x1C48CC0", Offset = "0x1C44CC0", Length = "0xE24")]
	protected unsafe override void Update()
	{
		bool flag = (object)this == null;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		IntPtr intPtr = default;
		bool flag2 = (byte)(nint)intPtr != 0;
		EOSSessionsManager getEOSSessionsManager;
		bool flag4;
		SessionDetails sessionDetails;
		if (!flag)
		{
			base.Update();
			getEOSSessionsManager = GetEOSSessionsManager;
			bool flag3 = getEOSSessionsManager == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			flag2 = false;
			if (!flag3)
			{
				flag4 = getEOSSessionsManager.Update();
				if (getEOSSessionsManager.CurrentInvite != null)
				{
					bool flag5 = (object)UIInvitePanel == null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					flag2 = false;
					if (!flag5)
					{
						UIInvitePanel.SetActive(value: true);
						Text inviteFromVal = InviteFromVal;
						bool flag6 = (object)InviteFromVal == null;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						sessionDetails = null;
						flag2 = true;
						if (!flag6)
						{
							nint num = (nint)inviteFromVal;
							// not recovered: Indirect call: [v775 @ X8_v134 (Il2CppClass<UnityEngine.UI.Text>)+5D0] (should have been resolved before IL gen)
							string value = default;
							bool flag7 = string.IsNullOrEmpty(value);
							bool flag8 = !flag7;
							sessionDetails = null;
							flag2 = false;
							if (flag8)
							{
								goto IL_1bc9;
							}
							Session currentInvite = getEOSSessionsManager.CurrentInvite;
							bool flag9 = getEOSSessionsManager.CurrentInvite == null;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							sessionDetails = null;
							flag2 = false;
							if (!flag9)
							{
								// not recovered: Unmanaged memory load: [3CE4F08]
								object obj = 0;
								object obj2 = obj;
								// not recovered: Unmanaged memory load: [v1052 @ X0_v219+98]
								object obj3 = 0;
								// not recovered: Unmanaged memory load: [v1054 @ X8_v136+8]
								Predicate<System.__Canon> predicate = (Predicate<System.__Canon>)0;
								// not recovered: Unmanaged memory load: [v1054 @ X8_v136+8]
								bool flag10 = (nint)0 == 0;
								object obj4 = !flag10;
								nint num2 = 0;
								flag2 = false;
								if (obj4 == null)
								{
									// not recovered: Unmanaged memory load: [3CE37C0]
									object obj5 = 0;
									object obj6 = default;
									Predicate<System.__Canon> predicate2 = new Predicate<System.__Canon>(obj3, (IntPtr)obj6);
									// not recovered: Unmanaged memory load: [3CE4F00]
									obj6 = 0;
									num2 = (nint)obj6;
									object obj7 = obj;
									// not recovered: Unmanaged memory load: [v1293 @ X8_v141+98]
									object obj8 = 0;
									// not recovered: Unmanaged memory load: [v1293 @ X8_v141+98]
									object obj9 = (nint)0 + (nint)8;
									// not recovered: Method not found @1833880
									predicate = predicate2;
									UISessionsMatchmakingMenu uISessionsMatchmakingMenu = null;
									flag2 = (byte)(int)predicate2 != 0;
								}
								bool flag11 = currentInvite.Attributes == null;
								enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								sessionDetails = (SessionDetails)num2;
								if (!flag11)
								{
									System.__Canon _Canon = ((List<System.__Canon>)(object)currentInvite.Attributes).Find(predicate);
									bool flag12 = _Canon == null;
									sessionDetails = null;
									flag2 = (byte)(int)predicate != 0;
									if (!flag12)
									{
										Text inviteFromVal2 = InviteFromVal;
										bool flag13 = (object)InviteFromVal == null;
										enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
										sessionDetails = null;
										flag2 = (byte)(int)predicate != 0;
										if (flag13)
										{
											goto IL_172c;
										}
										nint num3 = (nint)inviteFromVal2;
										// not recovered: Unmanaged memory load: [v259 @ X0_v222 (System.__Canon)+48]
										flag2 = false;
										// not recovered: Unmanaged memory load: [v855 @ X9_v101 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
										sessionDetails = (SessionDetails)0;
										// not recovered: Indirect call: [v855 @ X9_v101 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
									}
									goto IL_1bc9;
								}
							}
						}
					}
				}
				else
				{
					bool flag14 = (object)UIInvitePanel == null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					flag2 = false;
					if (!flag14)
					{
						UIInvitePanel.SetActive(value: false);
						Text inviteFromVal3 = InviteFromVal;
						bool flag15 = (object)InviteFromVal == null;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						sessionDetails = null;
						flag2 = false;
						if (!flag15)
						{
							// not recovered: Unmanaged memory load: [3CE0FF0]
							object obj10 = 0;
							nint num4 = (nint)inviteFromVal3;
							object obj11 = obj10;
							// not recovered: Unmanaged memory load: [v780 @ X9_v97 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
							sessionDetails = (SessionDetails)0;
							// not recovered: Unmanaged memory load: [v781 @ X8_v131+98]
							object obj12 = 0;
							flag2 = (byte)(int)obj12 != 0;
							// not recovered: Indirect call: [v780 @ X9_v97 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
							goto IL_1bc9;
						}
					}
				}
			}
		}
		goto IL_172c;
		IL_2356:
		object obj13 = default;
		Session session = (Session)(&obj13);
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj14 = 0;
		flag2 = (byte)(int)obj14 != 0;
		// not recovered: Method not found @1833984
		object obj16 = default;
		object obj15 = (object)(&obj16);
		object obj17 = default;
		obj15 = obj17;
		if (obj17 == null)
		{
			goto IL_2116;
		}
		object obj18 = obj17;
		// not recovered: Unmanaged memory load: [v2414 @ X8_v61+126]
		object obj19 = 0;
		// not recovered: Unmanaged memory load: [v2414 @ X8_v61+126]
		if ((nint)0 == 0)
		{
			goto IL_146f;
		}
		// not recovered: Unmanaged memory load: [v2414 @ X8_v61+90]
		object obj20 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v2536 @ X10_v41-8]
			if (0 == (nint)obj14)
			{
				break;
			}
			obj19--;
			obj20 += 16;
			if ((nint)obj19 != 1)
			{
				continue;
			}
			goto IL_146f;
		}
		object obj21 = obj18 + obj20;
		object obj22 = obj21 + 304;
		goto IL_2150;
		IL_17a4:
		NullReferenceException ex = new NullReferenceException();
		goto IL_17b2;
		IL_17b2:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_17c0;
		IL_17ea:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_17f8;
		IL_1806:
		NullReferenceException ex4 = new NullReferenceException();
		object obj23 = default;
		Session session2;
		NullReferenceException ex5;
		if ((flag2 ? 1 : 0) == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj23 = 1;
		}
		else
		{
			if (!flag2)
			{
				// not recovered: Method not found @15D4910
				ex5 = ex4;
				goto IL_1b84;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj24 = default;
			session2 = (Session)obj24;
		}
		goto IL_189c;
		IL_173a:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_1748;
		IL_16d3:
		InvalidCastException ex7 = new InvalidCastException();
		enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		obj23 = 0;
		Session session3 = null;
		object obj25 = (object)(&obj16);
		Session session4 = (Session)(&obj13);
		goto IL_1708;
		IL_1708:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_1716;
		IL_146f:
		// not recovered: Method not found @186D9C8
		sessionDetails = null;
		goto IL_2150;
		IL_2150:
		// not recovered: Unmanaged memory load: [v2608 @ X0_v112+8]
		flag2 = false;
		// not recovered: Indirect call: [v2608 @ X0_v112] (should have been resolved before IL gen)
		goto IL_2116;
		IL_1987:
		object obj27 = default;
		object obj26 = obj27;
		goto IL_1af4;
		IL_2116:
		enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		session4 = (Session)(&obj13);
		goto IL_1b59;
		IL_17dc:
		InvalidCastException ex9 = new InvalidCastException();
		goto IL_17ea;
		IL_1b08:
		object obj29;
		object obj30;
		object obj28 = obj29 + obj30;
		object obj31 = obj28 + 304;
		goto IL_22e3;
		IL_1796:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_17a4;
		IL_1bc9:
		Session session5 = default;
		Session session8;
		if (~(ShowSearchResults ? 1u : 0u) == 0)
		{
			previousFrameSessionCount = 0;
			bool flag16 = getEOSSessionsManager.CurrentSearch == null;
			object obj32 = !flag16;
			if (obj32 == null)
			{
				// not recovered: Unmanaged memory load: [3CE4F18]
				object message = 0;
				Debug.LogError(message);
				ShowSearchResults = false;
				flag2 = false;
			}
			Text currentSessionsHeader = CurrentSessionsHeader;
			bool flag17 = (object)CurrentSessionsHeader == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			if (!flag17)
			{
				// not recovered: Unmanaged memory load: [3CE4F10]
				object obj33 = 0;
				nint num5 = (nint)currentSessionsHeader;
				flag2 = (byte)(int)obj33 != 0;
				// not recovered: Unmanaged memory load: [v227 @ X9_v76 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
				sessionDetails = (SessionDetails)0;
				// not recovered: Indirect call: [v227 @ X9_v76 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
				SessionSearch currentSearch = getEOSSessionsManager.CurrentSearch;
				bool flag18 = getEOSSessionsManager.CurrentSearch == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				if (!flag18)
				{
					bool flag19 = currentSearch.SearchResults == null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					if (!flag19)
					{
						// not recovered: Method not found @26BEC84
						// not recovered: Method not found @26BEC84
						object obj34 = default;
						int num6 = default;
						if (previousFrameResultCount == (nint)obj34)
						{
							bool flag20 = num6 == 0;
							object obj35 = !flag20;
							if (obj35 != null)
							{
								return;
							}
							bool flag21 = (object)SessionContentParent == null;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							flag2 = false;
							if (!flag21)
							{
								Transform transform = SessionContentParent.transform;
								bool flag22 = (object)transform == null;
								enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								flag2 = false;
								if (!flag22)
								{
									IEnumerator enumerator2 = transform.GetEnumerator();
									// not recovered: Unmanaged memory load: [3CD4D10]
									object obj36 = 0;
									// not recovered: Unmanaged memory load: [3CD4D20]
									object obj37 = 0;
									object obj38 = 0;
									flag2 = false;
									object obj44 = default;
									Component component = default;
									while (true)
									{
										bool flag23 = enumerator2 == null;
										enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
										obj23 = 0;
										session2 = null;
										obj25 = (object)(&obj16);
										session4 = (Session)(&obj13);
										if (flag23)
										{
											break;
										}
										nint num7 = (nint)enumerator2;
										// not recovered: Unmanaged memory load: [v1954 @ X8_v107 (Il2CppClass<System.Collections.IEnumerator>)+126]
										object obj39 = 0;
										// not recovered: Unmanaged memory load: [v1954 @ X8_v107 (Il2CppClass<System.Collections.IEnumerator>)+126]
										if ((nint)0 == 0)
										{
											goto IL_06b2;
										}
										// not recovered: Unmanaged memory load: [v1954 @ X8_v107 (Il2CppClass<System.Collections.IEnumerator>)+90]
										object obj40 = (nint)0 + (nint)8;
										while (true)
										{
											// not recovered: Unmanaged memory load: [v2194 @ X10_v85-8]
											if (0 == (nint)obj36)
											{
												break;
											}
											obj39--;
											obj40 += 16;
											if ((nint)obj39 != 1)
											{
												continue;
											}
											goto IL_06b2;
										}
										object obj41 = num7 + obj40;
										object obj42 = obj41 + 304;
										goto IL_1c9b;
										IL_06b2:
										// not recovered: Method not found @186D9C8
										sessionDetails = null;
										goto IL_1c9b;
										IL_1c9b:
										// not recovered: Unmanaged memory load: [v2319 @ X0_v187+8]
										flag2 = false;
										// not recovered: Indirect call: [v2319 @ X0_v187] (should have been resolved before IL gen)
										object obj43 = obj44 & 1;
										if (obj43 == null)
										{
											goto IL_1994;
										}
										bool flag24 = enumerator2 == null;
										enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
										obj23 = 0;
										session2 = null;
										obj25 = (object)(&obj16);
										session4 = (Session)(&obj13);
										if (flag24)
										{
											goto IL_17b2;
										}
										nint num8 = (nint)enumerator2;
										// not recovered: Unmanaged memory load: [v2438 @ X8_v113 (Il2CppClass<System.Collections.IEnumerator>)+126]
										object obj45 = 0;
										// not recovered: Unmanaged memory load: [v2438 @ X8_v113 (Il2CppClass<System.Collections.IEnumerator>)+126]
										if ((nint)0 == 0)
										{
											goto IL_07be;
										}
										// not recovered: Unmanaged memory load: [v2438 @ X8_v113 (Il2CppClass<System.Collections.IEnumerator>)+90]
										object obj46 = (nint)0 + (nint)8;
										while (true)
										{
											// not recovered: Unmanaged memory load: [v2558 @ X10_v80-8]
											if (0 == (nint)obj36)
											{
												break;
											}
											obj45--;
											obj46 += 16;
											if ((nint)obj45 != 1)
											{
												continue;
											}
											goto IL_07be;
										}
										object obj47 = obj46 + 1;
										object obj48 = num8 + obj47;
										object obj49 = obj48 + 304;
										goto IL_1d04;
										IL_1d04:
										// not recovered: Unmanaged memory load: [v2618 @ X0_v192+8]
										flag2 = false;
										// not recovered: Indirect call: [v2618 @ X0_v192] (should have been resolved before IL gen)
										bool flag25 = (object)component == null;
										enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
										obj23 = 0;
										session2 = null;
										obj25 = (object)(&obj16);
										session4 = (Session)(&obj13);
										if (!flag25)
										{
											flag2 = (byte)(int)obj37 != 0;
											nint num9 = (nint)component;
											// not recovered: Unmanaged memory load: [v573 @ X8_v116 (Il2CppClass<UnityEngine.Component>)+128]
											nint num10 = 0;
											// not recovered: Unmanaged memory load: [v1599 @ X1_v4 (System.Boolean)+128]
											bool flag26 = num10 < 0;
											object obj50 = !flag26;
											object obj51 = ~obj50;
											enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
											obj23 = 0;
											session5 = null;
											obj25 = (object)(&obj16);
											session4 = (Session)(&obj13);
											if (obj51 == null)
											{
												// not recovered: Unmanaged memory load: [v573 @ X8_v116 (Il2CppClass<UnityEngine.Component>)+A8]
												nint num11 = 0;
												// not recovered: Unmanaged memory load: [v1599 @ X1_v4 (System.Boolean)+128]
												object obj52 = num11 + 0;
												// not recovered: Unmanaged memory load: [v2674 @ X8_v118-8]
												bool flag27 = (nint)0 != (flag2 ? 1 : 0);
												enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
												obj23 = 0;
												session5 = null;
												obj25 = (object)(&obj16);
												session4 = (Session)(&obj13);
												if (!flag27)
												{
													GameObject obj53 = component.gameObject;
													bool flag28 = obj38 == null;
													object obj54 = !flag28;
													if (obj54 == null)
													{
														obj38 = 1;
													}
													UnityEngine.Object.Destroy(obj53);
													flag2 = false;
													continue;
												}
											}
											goto IL_1764;
										}
										goto IL_17c0;
										IL_07be:
										// not recovered: Method not found @186D9C8
										sessionDetails = (SessionDetails)1;
										goto IL_1d04;
									}
									goto IL_17a4;
								}
							}
						}
						else
						{
							previousFrameResultCount = num6;
							SessionSearch currentSearch2 = getEOSSessionsManager.CurrentSearch;
							bool flag29 = getEOSSessionsManager.CurrentSearch == null;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							flag2 = false;
							if (!flag29)
							{
								bool flag30 = currentSearch2.SearchResults == null;
								enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								flag2 = false;
								if (!flag30)
								{
									Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = ((Dictionary<System.__Canon, System.__Canon>)(object)currentSearch2.SearchResults).GetEnumerator();
									// not recovered: Unmanaged memory load: [3CD5EF8]
									object obj55 = 0;
									// not recovered: Unmanaged memory load: [3CE4EF8]
									object obj56 = 0;
									object obj57 = 0;
									Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4 = default;
									Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator5 = default;
									Session session7;
									object obj59 = default;
									UnityEngine.Object obj60 = default;
									SessionDetails sessionDetails2 = default;
									while (true)
									{
										bool flag31 = enumerator4.MoveNext();
										bool flag32 = !flag31;
										Session session6 = session5;
										enumerator = enumerator5;
										session7 = null;
										session4 = (Session)(&enumerator4);
										if (flag32)
										{
											break;
										}
										bool flag33 = (object)SessionContentParent == null;
										session6 = session5;
										enumerator = enumerator5;
										session3 = null;
										obj25 = 0;
										session4 = (Session)(&enumerator4);
										flag2 = false;
										if (flag33)
										{
											goto IL_1708;
										}
										Transform transform2 = SessionContentParent.transform;
										bool flag34 = obj57 == null;
										object obj58 = !flag34;
										if (obj58 == null)
										{
											obj57 = 1;
										}
										sessionDetails = (SessionDetails)obj55;
										// not recovered: Method not found @1F3AE00
										bool flag35 = obj59 == null;
										session6 = session5;
										enumerator = enumerator5;
										session3 = null;
										obj25 = 0;
										session4 = (Session)(&enumerator4);
										flag2 = (byte)(int)transform2 != 0;
										if (flag35)
										{
											goto IL_1716;
										}
										// not recovered: Method not found @1E8AD04
										bool flag36 = obj60 != null;
										bool flag37 = !flag36;
										sessionDetails = null;
										if (flag37)
										{
											continue;
										}
										bool flag38 = (object)obj60 == null;
										session6 = session5;
										enumerator = enumerator5;
										session2 = null;
										obj25 = 0;
										session4 = (Session)(&enumerator4);
										sessionDetails = null;
										flag2 = false;
										if (!flag38)
										{
											((UISessionEntry)obj60).SetUIElementsFromSessionAndDetails(session5, sessionDetails2, this);
											UISessionsMatchmakingMenu uISessionsMatchmakingMenu = this;
											sessionDetails = sessionDetails2;
											continue;
										}
										goto IL_1796;
									}
									// not recovered: Method not found @27AFA94
									if (session7 != null)
									{
										flag2 = false;
										session8 = session4;
										goto IL_1b67;
									}
									return;
								}
							}
						}
					}
				}
			}
		}
		else
		{
			Text currentSessionsHeader2 = CurrentSessionsHeader;
			previousFrameResultCount = 0;
			bool flag39 = (object)CurrentSessionsHeader == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			if (!flag39)
			{
				// not recovered: Unmanaged memory load: [3CE4F20]
				object obj61 = 0;
				nint num12 = (nint)currentSessionsHeader2;
				flag2 = (byte)(int)obj61 != 0;
				// not recovered: Unmanaged memory load: [v229 @ X9_v35 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
				sessionDetails = (SessionDetails)0;
				// not recovered: Indirect call: [v229 @ X9_v35 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
				bool flag40 = !flag4;
				object obj62 = !flag40;
				if (obj62 != null)
				{
					goto IL_1026;
				}
				bool flag41 = getEOSSessionsManager.CurrentSessions == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				if (!flag41)
				{
					// not recovered: Method not found @26BEC84
					object obj63 = default;
					bool flag42 = previousFrameSessionCount != (nint)obj63;
					flag2 = false;
					if (flag42)
					{
						goto IL_1026;
					}
					bool flag43 = getEOSSessionsManager.CurrentSessions == null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					flag2 = false;
					if (!flag43)
					{
						// not recovered: Method not found @26BEC84
						object obj64 = default;
						bool flag44 = obj64 == null;
						object obj65 = !flag44;
						if (obj65 != null)
						{
							return;
						}
						bool flag45 = (object)SessionContentParent == null;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						flag2 = false;
						if (!flag45)
						{
							Transform transform3 = SessionContentParent.transform;
							bool flag46 = (object)transform3 == null;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							flag2 = false;
							if (!flag46)
							{
								IEnumerator enumerator6 = transform3.GetEnumerator();
								// not recovered: Unmanaged memory load: [3CD4D10]
								object obj66 = 0;
								// not recovered: Unmanaged memory load: [3CD4D20]
								object obj67 = 0;
								object obj68 = 0;
								flag2 = false;
								object obj74 = default;
								Component component2 = default;
								while (true)
								{
									bool flag47 = enumerator6 == null;
									enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
									obj23 = 0;
									session2 = null;
									obj25 = (object)(&obj16);
									session4 = (Session)(&obj13);
									if (flag47)
									{
										break;
									}
									nint num13 = (nint)enumerator6;
									// not recovered: Unmanaged memory load: [v2155 @ X8_v79 (Il2CppClass<System.Collections.IEnumerator>)+126]
									object obj69 = 0;
									// not recovered: Unmanaged memory load: [v2155 @ X8_v79 (Il2CppClass<System.Collections.IEnumerator>)+126]
									if ((nint)0 == 0)
									{
										goto IL_0b9c;
									}
									// not recovered: Unmanaged memory load: [v2155 @ X8_v79 (Il2CppClass<System.Collections.IEnumerator>)+90]
									object obj70 = (nint)0 + (nint)8;
									while (true)
									{
										// not recovered: Unmanaged memory load: [v2337 @ X10_v67-8]
										if (0 == (nint)obj66)
										{
											break;
										}
										obj69--;
										obj70 += 16;
										if ((nint)obj69 != 1)
										{
											continue;
										}
										goto IL_0b9c;
									}
									object obj71 = num13 + obj70;
									object obj72 = obj71 + 304;
									goto IL_1de2;
									IL_0b9c:
									// not recovered: Method not found @186D9C8
									sessionDetails = null;
									goto IL_1de2;
									IL_1de2:
									// not recovered: Unmanaged memory load: [v2389 @ X0_v142+8]
									flag2 = false;
									// not recovered: Indirect call: [v2389 @ X0_v142] (should have been resolved before IL gen)
									object obj73 = obj74 & 1;
									bool flag48 = obj73 == null;
									enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
									obj23 = 0;
									session2 = null;
									obj25 = (object)(&obj16);
									session4 = (Session)(&obj13);
									if (flag48)
									{
										goto IL_189c;
									}
									bool flag49 = enumerator6 == null;
									enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
									obj23 = 0;
									session2 = null;
									obj25 = (object)(&obj16);
									session4 = (Session)(&obj13);
									if (flag49)
									{
										goto IL_17f8;
									}
									nint num14 = (nint)enumerator6;
									// not recovered: Unmanaged memory load: [v2511 @ X8_v82 (Il2CppClass<System.Collections.IEnumerator>)+126]
									object obj75 = 0;
									// not recovered: Unmanaged memory load: [v2511 @ X8_v82 (Il2CppClass<System.Collections.IEnumerator>)+126]
									if ((nint)0 == 0)
									{
										goto IL_0ca8;
									}
									// not recovered: Unmanaged memory load: [v2511 @ X8_v82 (Il2CppClass<System.Collections.IEnumerator>)+90]
									object obj76 = (nint)0 + (nint)8;
									while (true)
									{
										// not recovered: Unmanaged memory load: [v2641 @ X10_v62-8]
										if (0 == (nint)obj66)
										{
											break;
										}
										obj75--;
										obj76 += 16;
										if ((nint)obj75 != 1)
										{
											continue;
										}
										goto IL_0ca8;
									}
									object obj77 = obj76 + 1;
									object obj78 = num14 + obj77;
									object obj79 = obj78 + 304;
									goto IL_1e72;
									IL_1e72:
									// not recovered: Unmanaged memory load: [v2665 @ X0_v145+8]
									flag2 = false;
									// not recovered: Indirect call: [v2665 @ X0_v145] (should have been resolved before IL gen)
									bool flag50 = (object)component2 == null;
									enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
									obj23 = 0;
									session2 = null;
									obj25 = (object)(&obj16);
									session4 = (Session)(&obj13);
									if (!flag50)
									{
										flag2 = (byte)(int)obj67 != 0;
										nint num15 = (nint)component2;
										// not recovered: Unmanaged memory load: [v1143 @ X8_v85 (Il2CppClass<UnityEngine.Component>)+128]
										nint num16 = 0;
										// not recovered: Unmanaged memory load: [v1599 @ X1_v4 (System.Boolean)+128]
										bool flag51 = num16 < 0;
										object obj80 = !flag51;
										object obj81 = ~obj80;
										enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
										obj23 = 0;
										session2 = null;
										obj25 = (object)(&obj16);
										session4 = (Session)(&obj13);
										if (obj81 == null)
										{
											// not recovered: Unmanaged memory load: [v1143 @ X8_v85 (Il2CppClass<UnityEngine.Component>)+A8]
											nint num17 = 0;
											// not recovered: Unmanaged memory load: [v1599 @ X1_v4 (System.Boolean)+128]
											object obj82 = num17 + 0;
											// not recovered: Unmanaged memory load: [v2695 @ X8_v87-8]
											bool flag52 = (nint)0 != (flag2 ? 1 : 0);
											enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
											obj23 = 0;
											session2 = null;
											obj25 = (object)(&obj16);
											session4 = (Session)(&obj13);
											if (!flag52)
											{
												GameObject obj83 = component2.gameObject;
												bool flag53 = obj68 == null;
												object obj84 = !flag53;
												if (obj84 == null)
												{
													obj68 = 1;
												}
												UnityEngine.Object.Destroy(obj83);
												flag2 = false;
												continue;
											}
										}
										goto IL_17dc;
									}
									goto IL_1806;
									IL_0ca8:
									// not recovered: Method not found @186D9C8
									sessionDetails = (SessionDetails)1;
									goto IL_1e72;
								}
								goto IL_17ea;
							}
						}
					}
				}
			}
		}
		goto IL_172c;
		IL_189c:
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj85 = 0;
		flag2 = (byte)(int)obj85 != 0;
		// not recovered: Method not found @1833984
		obj25 = obj27;
		if (obj27 != null)
		{
			obj29 = obj27;
			object obj86 = obj85;
			// not recovered: Unmanaged memory load: [v2303 @ X8_v11+126]
			object obj87 = 0;
			// not recovered: Unmanaged memory load: [v2303 @ X8_v11+126]
			bool flag54 = (nint)0 == 0;
			obj26 = obj27;
			if (flag54)
			{
				goto IL_1af4;
			}
			// not recovered: Unmanaged memory load: [v2303 @ X8_v11+90]
			obj30 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v2289 @ X10_v7-8]
				bool flag55 = 0 == (nint)obj86;
				obj26 = obj27;
				if (flag55)
				{
					break;
				}
				obj87--;
				obj30 += 16;
				if ((nint)obj87 != 1)
				{
					continue;
				}
				goto IL_1987;
			}
			goto IL_1b08;
		}
		goto IL_222d;
		IL_1994:
		Session session9 = (Session)(&obj13);
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj88 = 0;
		flag2 = (byte)(int)obj88 != 0;
		// not recovered: Method not found @1833984
		object obj89 = (object)(&obj16);
		object obj90 = default;
		obj89 = obj90;
		bool flag56 = obj90 == null;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		obj23 = 0;
		session2 = null;
		session4 = (Session)(&obj13);
		if (!flag56)
		{
			obj29 = obj90;
			object obj86 = obj88;
			// not recovered: Unmanaged memory load: [v2303 @ X8_v11+126]
			object obj91 = 0;
			// not recovered: Unmanaged memory load: [v2303 @ X8_v11+126]
			bool flag57 = (nint)0 == 0;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			obj23 = 0;
			session2 = null;
			session4 = (Session)(&obj13);
			obj26 = obj90;
			if (flag57)
			{
				goto IL_1af4;
			}
			// not recovered: Unmanaged memory load: [v2303 @ X8_v11+90]
			obj30 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v2289 @ X10_v7-8]
				bool flag58 = 0 == (nint)obj86;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				obj23 = 0;
				session2 = null;
				session4 = (Session)(&obj13);
				obj26 = obj90;
				if (flag58)
				{
					break;
				}
				obj91--;
				obj30 += 16;
				bool flag59 = (nint)obj91 != 1;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				obj23 = 0;
				session2 = null;
				session4 = (Session)(&obj13);
				obj26 = obj90;
				if (flag59)
				{
					continue;
				}
				goto IL_1af4;
			}
			goto IL_1b08;
		}
		goto IL_222d;
		IL_172c:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_173a;
		IL_1716:
		NullReferenceException ex12 = new NullReferenceException();
		session5 = session3;
		goto IL_172c;
		IL_1026:
		bool flag60 = getEOSSessionsManager.CurrentSessions == null;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		if (!flag60)
		{
			// not recovered: Method not found @26BEC84
			int num18 = default;
			previousFrameSessionCount = num18;
			bool flag61 = (object)SessionContentParent == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			flag2 = false;
			if (!flag61)
			{
				Transform transform4 = SessionContentParent.transform;
				bool flag62 = (object)transform4 == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				flag2 = false;
				if (!flag62)
				{
					IEnumerator enumerator7 = transform4.GetEnumerator();
					// not recovered: Unmanaged memory load: [3CD4D10]
					object obj92 = 0;
					// not recovered: Unmanaged memory load: [3CD4D20]
					object obj93 = 0;
					object obj94 = 0;
					flag2 = false;
					object obj100 = default;
					Component component3 = default;
					while (true)
					{
						bool flag63 = enumerator7 == null;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						obj23 = 0;
						session5 = null;
						obj25 = (object)(&obj16);
						session4 = (Session)(&obj13);
						if (flag63)
						{
							break;
						}
						nint num19 = (nint)enumerator7;
						// not recovered: Unmanaged memory load: [v1674 @ X8_v49 (Il2CppClass<System.Collections.IEnumerator>)+126]
						object obj95 = 0;
						// not recovered: Unmanaged memory load: [v1674 @ X8_v49 (Il2CppClass<System.Collections.IEnumerator>)+126]
						if ((nint)0 == 0)
						{
							goto IL_11ad;
						}
						// not recovered: Unmanaged memory load: [v1674 @ X8_v49 (Il2CppClass<System.Collections.IEnumerator>)+90]
						object obj96 = (nint)0 + (nint)8;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v1886 @ X10_v53-8]
							if (0 == (nint)obj92)
							{
								break;
							}
							obj95--;
							obj96 += 16;
							if ((nint)obj95 != 1)
							{
								continue;
							}
							goto IL_11ad;
						}
						object obj97 = num19 + obj96;
						object obj98 = obj97 + 304;
						goto IL_1ff4;
						IL_11ad:
						// not recovered: Method not found @186D9C8
						sessionDetails = null;
						goto IL_1ff4;
						IL_1ff4:
						// not recovered: Unmanaged memory load: [v2024 @ X0_v89+8]
						flag2 = false;
						// not recovered: Indirect call: [v2024 @ X0_v89] (should have been resolved before IL gen)
						object obj99 = obj100 & 1;
						if (obj99 != null)
						{
							bool flag64 = enumerator7 == null;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							obj23 = 0;
							session5 = null;
							obj25 = (object)(&obj16);
							session4 = (Session)(&obj13);
							if (flag64)
							{
								goto IL_1748;
							}
							nint num20 = (nint)enumerator7;
							// not recovered: Unmanaged memory load: [v2243 @ X8_v65 (Il2CppClass<System.Collections.IEnumerator>)+126]
							object obj101 = 0;
							// not recovered: Unmanaged memory load: [v2243 @ X8_v65 (Il2CppClass<System.Collections.IEnumerator>)+126]
							if ((nint)0 == 0)
							{
								goto IL_12b9;
							}
							// not recovered: Unmanaged memory load: [v2243 @ X8_v65 (Il2CppClass<System.Collections.IEnumerator>)+90]
							object obj102 = (nint)0 + (nint)8;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v2403 @ X10_v48-8]
								if (0 == (nint)obj92)
								{
									break;
								}
								obj101--;
								obj102 += 16;
								if ((nint)obj101 != 1)
								{
									continue;
								}
								goto IL_12b9;
							}
							object obj103 = obj102 + 1;
							object obj104 = num20 + obj103;
							object obj105 = obj104 + 304;
							goto IL_205d;
						}
						goto IL_2356;
						IL_205d:
						// not recovered: Unmanaged memory load: [v2447 @ X0_v118+8]
						flag2 = false;
						// not recovered: Indirect call: [v2447 @ X0_v118] (should have been resolved before IL gen)
						bool flag65 = (object)component3 == null;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						obj23 = 0;
						session5 = null;
						obj25 = (object)(&obj16);
						session4 = (Session)(&obj13);
						if (!flag65)
						{
							flag2 = (byte)(int)obj93 != 0;
							nint num21 = (nint)component3;
							// not recovered: Unmanaged memory load: [v2515 @ X8_v68 (Il2CppClass<UnityEngine.Component>)+128]
							nint num22 = 0;
							// not recovered: Unmanaged memory load: [v1599 @ X1_v4 (System.Boolean)+128]
							bool flag66 = num22 < 0;
							object obj106 = !flag66;
							object obj107 = ~obj106;
							if (obj107 == null)
							{
								// not recovered: Unmanaged memory load: [v2515 @ X8_v68 (Il2CppClass<UnityEngine.Component>)+A8]
								nint num23 = 0;
								// not recovered: Unmanaged memory load: [v1599 @ X1_v4 (System.Boolean)+128]
								object obj108 = num23 + 0;
								// not recovered: Unmanaged memory load: [v2601 @ X8_v71-8]
								if ((nint)0 == (flag2 ? 1 : 0))
								{
									GameObject obj109 = component3.gameObject;
									bool flag67 = obj94 == null;
									object obj110 = !flag67;
									if (obj110 == null)
									{
										obj94 = 1;
									}
									UnityEngine.Object.Destroy(obj109);
									flag2 = false;
									continue;
								}
							}
							goto IL_16d3;
						}
						goto IL_1756;
						IL_12b9:
						// not recovered: Method not found @186D9C8
						sessionDetails = (SessionDetails)1;
						goto IL_205d;
					}
					goto IL_173a;
				}
			}
		}
		goto IL_172c;
		IL_1748:
		NullReferenceException ex13 = new NullReferenceException();
		goto IL_1756;
		IL_17f8:
		NullReferenceException ex14 = new NullReferenceException();
		goto IL_1806;
		IL_1756:
		NullReferenceException ex15 = new NullReferenceException();
		goto IL_1764;
		IL_17c0:
		NullReferenceException ex16 = new NullReferenceException();
		NullReferenceException ex17 = new NullReferenceException();
		goto IL_17dc;
		IL_1b67:
		// not recovered: Method not found @186C100
		OutOfMemoryException ex18 = new OutOfMemoryException();
		// not recovered: Method not found @15D4A28
		ex5 = (NullReferenceException)(object)ex18;
		goto IL_1b84;
		IL_1764:
		InvalidCastException ex19 = new InvalidCastException();
		NullReferenceException ex20 = new NullReferenceException();
		NullReferenceException ex21 = new NullReferenceException();
		session2 = session5;
		goto IL_1796;
		IL_1b59:
		OutOfMemoryException ex22 = new OutOfMemoryException();
		// not recovered: Method not found @15D4910
		ex5 = (NullReferenceException)(object)ex22;
		goto IL_1b84;
		IL_222d:
		bool flag68 = session2 == null;
		object obj111 = !flag68;
		if (obj111 != null)
		{
			goto IL_1b59;
		}
		bool flag69 = obj23 == null;
		object obj112 = !flag69;
		session8 = session2;
		if (obj112 == null)
		{
			return;
		}
		goto IL_1b67;
		IL_1b84:
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_22e3:
		// not recovered: Unmanaged memory load: [v2310 @ X0_v2+8]
		flag2 = false;
		// not recovered: Indirect call: [v2310 @ X0_v2] (should have been resolved before IL gen)
		goto IL_222d;
		IL_1af4:
		// not recovered: Method not found @186D9C8
		sessionDetails = null;
		goto IL_22e3;
	}

	[Token(Token = "0x60004AF")]
	[Address(RVA = "0x1C49AE4", Offset = "0x1C45AE4", Length = "0x298")]
	public void CreateNewSessionOnClick()
	{
		// not recovered: Unmanaged memory load: [3CE3320]
		object obj = 0;
		Session session = new Session();
		Toggle joinInProgressVal = JoinInProgressVal;
		if ((object)JoinInProgressVal != null && session != null)
		{
			session.AllowJoinInProgress = joinInProgressVal.m_IsOn;
			Toggle invitesAllowedVal = InvitesAllowedVal;
			if ((object)InvitesAllowedVal != null)
			{
				session.InvitesAllowed = invitesAllowedVal.m_IsOn;
				Toggle sanctionsVal = SanctionsVal;
				if ((object)SanctionsVal != null)
				{
					session.SanctionsEnabled = sanctionsVal.m_IsOn;
					if ((object)MaxPlayersVal != null)
					{
						List<Dropdown.OptionData> options = MaxPlayersVal.options;
						Dropdown maxPlayersVal = MaxPlayersVal;
						if ((object)MaxPlayersVal != null && options != null)
						{
							System.__Canon _Canon = ((List<System.__Canon>)(object)options)[maxPlayersVal.m_Value];
							if (_Canon != null)
							{
								// not recovered: Unmanaged memory load: [v118 @ X0_v10 (System.__Canon)+10]
								int maxPlayers = int.Parse((string)0);
								session.MaxPlayers = (uint)maxPlayers;
								Text sessionNameVal = SessionNameVal;
								if ((object)SessionNameVal != null)
								{
									nint num = (nint)sessionNameVal;
									// not recovered: Indirect call: [v232 @ X8_v12 (Il2CppClass<UnityEngine.UI.Text>)+5D0] (should have been resolved before IL gen)
									object obj2 = session + 16;
									object obj3 = default;
									obj2 = obj3;
									// not recovered: Method not found @1833880
									Dropdown permissionVal = PermissionVal;
									if ((object)PermissionVal != null)
									{
										// not recovered: Unmanaged memory load: [3CE32F8]
										object obj4 = 0;
										session.PermissionLevel = (OnlineSessionPermissionLevel)permissionVal.m_Value;
										SessionAttribute sessionAttribute = new SessionAttribute();
										if (sessionAttribute != null)
										{
											// not recovered: Unmanaged memory load: [3CE4EC0]
											object obj5 = 0;
											object obj6 = sessionAttribute + 24;
											obj6 = obj5;
											// not recovered: Method not found @1833880
											if ((object)LevelVal != null)
											{
												List<Dropdown.OptionData> options2 = LevelVal.options;
												Dropdown levelVal = LevelVal;
												if ((object)LevelVal != null && options2 != null)
												{
													System.__Canon _Canon2 = ((List<System.__Canon>)(object)options2)[levelVal.m_Value];
													if (_Canon2 != null)
													{
														object obj7 = sessionAttribute + 72;
														// not recovered: Unmanaged memory load: [v124 @ X0_v25 (System.__Canon)+10]
														obj7 = 0;
														// not recovered: Method not found @1833880
														_ = 3;
														_ = 1;
														List<System.__Canon> attributes = (List<System.__Canon>)(object)session.Attributes;
														if (session.Attributes != null)
														{
															System.__Canon[] items = attributes._items;
															int version = attributes._version + 1;
															attributes._version = version;
															if (attributes._items != null)
															{
																bool flag = attributes._size < items.Length;
																object obj8 = !flag;
																UISessionsMatchmakingMenu attributes2 = default;
																if (obj8 == null)
																{
																	int size = attributes._size + 1;
																	attributes._size = size;
																	bool flag2 = attributes._size < items.Length;
																	object obj9 = !flag2;
																	if (obj9 != null)
																	{
																		goto IL_0573;
																	}
																	object obj10 = attributes._items + attributes._size;
																	object obj11 = obj10 + 32;
																	obj11 = sessionAttribute;
																	// not recovered: Method not found @1833880
																}
																else
																{
																	((List<System.__Canon>)(object)session.Attributes).AddWithResize((System.__Canon)(object)sessionAttribute);
																	attributes2 = (UISessionsMatchmakingMenu)(object)session.Attributes;
																}
																// not recovered: Unmanaged memory load: [3CE3550]
																object obj12 = 0;
																// not recovered: Unmanaged memory load: [3CE4F28]
																object obj13 = 0;
																EOSSessionsManager getEOSSessionsManager = attributes2.GetEOSSessionsManager;
																SessionsManagerCreateSessionCallback createSessionCallback = new SessionsManagerCreateSessionCallback(this, (IntPtr)obj13);
																Toggle presenceVal = PresenceVal;
																if ((object)PresenceVal != null && getEOSSessionsManager != null)
																{
																	bool flag3 = getEOSSessionsManager.CreateSession(session, createSessionCallback, presenceVal.m_IsOn);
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
		NullReferenceException ex = new NullReferenceException();
		goto IL_0573;
		IL_0573:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60004B0")]
	[Address(RVA = "0x1C49D7C", Offset = "0x1C45D7C", Length = "0x4")]
	private void UIOnSessionCreated(SessionsManagerCreateSessionCallbackInfo info)
	{
	}

	[Token(Token = "0x60004B1")]
	[Address(RVA = "0x1C49D80", Offset = "0x1C45D80", Length = "0xA4")]
	public void JoinButtonOnClick(SessionDetails sessionHandle)
	{
		// not recovered: Unmanaged memory load: [3CE4F30]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4F38]
		object obj2 = 0;
		EOSSessionsManager getEOSSessionsManager = GetEOSSessionsManager;
		Action<Unity.IL2CPP.Metadata.__Il2CppInt32Enum> callback = new Action<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>(this, (IntPtr)obj2);
		getEOSSessionsManager.JoinSession(sessionHandle, presenceSession: true, (Action<Result>)(object)callback);
	}

	[Token(Token = "0x60004B2")]
	[Address(RVA = "0x1C49E24", Offset = "0x1C45E24", Length = "0x10")]
	private void OnJoinSessionFinished(Result result)
	{
		if (result != Result.Success)
		{
			RefreshSearch();
		}
		else
		{
			ShowSearchResults = false;
		}
	}

	[Token(Token = "0x60004B3")]
	[Address(RVA = "0x1C49E58", Offset = "0x1C45E58", Length = "0x24")]
	public void StartButtonOnClick(string sessionName)
	{
		EOSSessionsManager getEOSSessionsManager = GetEOSSessionsManager;
		getEOSSessionsManager.StartSession(sessionName);
	}

	[Token(Token = "0x60004B4")]
	[Address(RVA = "0x1C49E7C", Offset = "0x1C45E7C", Length = "0x24")]
	public void EndButtonOnClick(string sessionName)
	{
		EOSSessionsManager getEOSSessionsManager = GetEOSSessionsManager;
		getEOSSessionsManager.EndSession(sessionName);
	}

	[Token(Token = "0x60004B5")]
	[Address(RVA = "0x1C49EA0", Offset = "0x1C45EA0", Length = "0x26C")]
	public void ModifyButtonOnClick(string sessionName)
	{
		// not recovered: Unmanaged memory load: [3CE3320]
		object obj = 0;
		Session session = new Session();
		if (session != null)
		{
			object obj2 = session + 16;
			obj2 = sessionName;
			// not recovered: Method not found @1833880
			if ((object)MaxPlayersVal != null)
			{
				List<Dropdown.OptionData> options = MaxPlayersVal.options;
				Dropdown maxPlayersVal = MaxPlayersVal;
				if ((object)MaxPlayersVal != null && options != null)
				{
					System.__Canon _Canon = ((List<System.__Canon>)(object)options)[maxPlayersVal.m_Value];
					if (_Canon != null)
					{
						// not recovered: Unmanaged memory load: [v115 @ X0_v13 (System.__Canon)+10]
						int maxPlayers = int.Parse((string)0);
						session.MaxPlayers = (uint)maxPlayers;
						Toggle joinInProgressVal = JoinInProgressVal;
						if ((object)JoinInProgressVal != null)
						{
							session.AllowJoinInProgress = joinInProgressVal.m_IsOn;
							Toggle invitesAllowedVal = InvitesAllowedVal;
							if ((object)InvitesAllowedVal != null)
							{
								session.InvitesAllowed = invitesAllowedVal.m_IsOn;
								Dropdown permissionVal = PermissionVal;
								if ((object)PermissionVal != null)
								{
									// not recovered: Unmanaged memory load: [3CE32F8]
									object obj3 = 0;
									session.PermissionLevel = (OnlineSessionPermissionLevel)permissionVal.m_Value;
									SessionAttribute sessionAttribute = new SessionAttribute();
									if (sessionAttribute != null)
									{
										// not recovered: Unmanaged memory load: [3CE4EC0]
										object obj4 = 0;
										object obj5 = sessionAttribute + 24;
										obj5 = obj4;
										// not recovered: Method not found @1833880
										_ = 3;
										if ((object)LevelVal != null)
										{
											List<Dropdown.OptionData> options2 = LevelVal.options;
											Dropdown levelVal = LevelVal;
											if ((object)LevelVal != null && options2 != null)
											{
												System.__Canon _Canon2 = ((List<System.__Canon>)(object)options2)[levelVal.m_Value];
												if (_Canon2 != null)
												{
													object obj6 = sessionAttribute + 72;
													// not recovered: Unmanaged memory load: [v120 @ X0_v22 (System.__Canon)+10]
													obj6 = 0;
													// not recovered: Method not found @1833880
													_ = 1;
													List<System.__Canon> attributes = (List<System.__Canon>)(object)session.Attributes;
													if (session.Attributes != null)
													{
														System.__Canon[] items = attributes._items;
														int version = attributes._version + 1;
														attributes._version = version;
														if (attributes._items != null)
														{
															bool flag = attributes._size < items.Length;
															object obj7 = !flag;
															UISessionsMatchmakingMenu attributes2 = default;
															if (obj7 == null)
															{
																int size = attributes._size + 1;
																attributes._size = size;
																bool flag2 = attributes._size < items.Length;
																object obj8 = !flag2;
																if (obj8 != null)
																{
																	goto IL_04d7;
																}
																object obj9 = attributes._items + attributes._size;
																object obj10 = obj9 + 32;
																obj10 = sessionAttribute;
																// not recovered: Method not found @1833880
															}
															else
															{
																((List<System.__Canon>)(object)session.Attributes).AddWithResize((System.__Canon)(object)sessionAttribute);
																attributes2 = (UISessionsMatchmakingMenu)(object)session.Attributes;
															}
															// not recovered: Unmanaged memory load: [3CD4898]
															object obj11 = 0;
															// not recovered: Unmanaged memory load: [3CE4F40]
															object obj12 = 0;
															EOSSessionsManager getEOSSessionsManager = attributes2.GetEOSSessionsManager;
															Action callback = new Action(this, (IntPtr)obj12);
															if (getEOSSessionsManager != null)
															{
																bool flag3 = getEOSSessionsManager.ModifySession(session, callback);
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
		NullReferenceException ex = new NullReferenceException();
		goto IL_04d7;
		IL_04d7:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60004B6")]
	[Address(RVA = "0x1C4A10C", Offset = "0x1C4610C", Length = "0x8")]
	private void OnModifySessionCompleted()
	{
		previousFrameSessionCount = 0;
	}

	[Token(Token = "0x60004B7")]
	[Address(RVA = "0x1C4A114", Offset = "0x1C46114", Length = "0x28")]
	public void LeaveButtonOnClick(string sessionName)
	{
		EOSSessionsManager getEOSSessionsManager = GetEOSSessionsManager;
		getEOSSessionsManager.DestroySession(sessionName);
	}

	[Token(Token = "0x60004B8")]
	[Address(RVA = "0x1C49E34", Offset = "0x1C45E34", Length = "0x24")]
	public void RefreshSearch()
	{
		UIConsoleInputField searchByLevelBox = SearchByLevelBox;
		InputField inputField = searchByLevelBox.InputField;
		SearchByLevelEndEdit(inputField.m_Text);
	}

	[Token(Token = "0x60004B9")]
	[Address(RVA = "0x1C4A13C", Offset = "0x1C4613C", Length = "0x1D0")]
	public void SearchByLevelEndEdit(string searchPattern)
	{
		bool showSearchResults;
		if (string.IsNullOrEmpty(searchPattern))
		{
			showSearchResults = false;
			goto IL_02e0;
		}
		// not recovered: Unmanaged memory load: [3CE32F8]
		object obj = 0;
		SessionAttribute sessionAttribute = new SessionAttribute();
		if (sessionAttribute != null)
		{
			// not recovered: Unmanaged memory load: [3CE4EC0]
			object obj2 = 0;
			object obj3 = sessionAttribute + 24;
			obj3 = obj2;
			// not recovered: Method not found @1833880
			_ = 3;
			if (searchPattern != null)
			{
				string text = searchPattern.ToUpper();
				object obj4 = sessionAttribute + 72;
				obj4 = text;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE3340]
				object obj5 = 0;
				_ = 1;
				List<System.__Canon> list = new List<System.__Canon>();
				if (list != null)
				{
					System.__Canon[] items = list._items;
					int version = list._version + 1;
					list._version = version;
					if (list._items != null)
					{
						bool flag = list._size < items.Length;
						object obj6 = !flag;
						UISessionsMatchmakingMenu uISessionsMatchmakingMenu = default;
						if (obj6 == null)
						{
							int size = list._size + 1;
							list._size = size;
							bool flag2 = list._size < items.Length;
							object obj7 = !flag2;
							if (obj7 != null)
							{
								goto IL_02af;
							}
							object obj8 = list._items + list._size;
							object obj9 = obj8 + 32;
							obj9 = sessionAttribute;
							// not recovered: Method not found @1833880
						}
						else
						{
							list.AddWithResize((System.__Canon)(object)sessionAttribute);
							uISessionsMatchmakingMenu = (UISessionsMatchmakingMenu)(object)list;
						}
						EOSSessionsManager getEOSSessionsManager = uISessionsMatchmakingMenu.GetEOSSessionsManager;
						if (getEOSSessionsManager != null)
						{
							// not recovered: Unmanaged memory load: [3CE3530]
							object bucketId = 0;
							getEOSSessionsManager.Search((List<SessionAttribute>)(object)list, (string)bucketId);
							previousFrameResultCount = 0;
							showSearchResults = true;
							goto IL_02e0;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_02af;
		IL_02af:
		throw new IndexOutOfRangeException();
		IL_02e0:
		ShowSearchResults = showSearchResults;
	}

	[Token(Token = "0x60004BA")]
	[Address(RVA = "0x1C4A30C", Offset = "0x1C4630C", Length = "0x44")]
	public void AcceptInviteButtonOnClick()
	{
		Toggle invitePresence = InvitePresence;
		EOSSessionsManager getEOSSessionsManager = GetEOSSessionsManager;
		bool flag = !invitePresence.m_IsOn;
		bool invitePresenceToggled = !flag;
		getEOSSessionsManager.AcceptLobbyInvite(invitePresenceToggled);
		ShowSearchResults = false;
	}

	[Token(Token = "0x60004BB")]
	[Address(RVA = "0x1C4A350", Offset = "0x1C46350", Length = "0x1C")]
	public void DeclineInviteButtonOnClick()
	{
		EOSSessionsManager getEOSSessionsManager = GetEOSSessionsManager;
		getEOSSessionsManager.DeclineLobbyInvite();
	}

	[Token(Token = "0x60004BC")]
	[Address(RVA = "0x1C4A36C", Offset = "0x1C4636C", Length = "0xFC")]
	protected override void ShowInternal()
	{
		EOSSessionsManager getEOSSessionsManager = GetEOSSessionsManager;
		getEOSSessionsManager.OnLoggedIn();
		EOSSessionsManager getEOSSessionsManager2 = ((UISessionsMatchmakingMenu)(object)getEOSSessionsManager).GetEOSSessionsManager;
		// not recovered: Unmanaged memory load: [3CD6048]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4F48]
		object obj2 = 0;
		UnityAction call = new UnityAction(this, (IntPtr)obj2);
		getEOSSessionsManager2.OnPresenceChange.AddListener(call);
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		instance.SetLogLevel(LogCategory.AllCategories, LogLevel.Warning);
		EOSManager.EOSSingleton instance2 = EOSManager.Instance;
		instance2.SetLogLevel(LogCategory.Sessions, LogLevel.Verbose);
	}

	[Token(Token = "0x60004BD")]
	[Address(RVA = "0x1C4A468", Offset = "0x1C46468", Length = "0xBC")]
	protected override void HideInternal()
	{
		EOSSessionsManager getEOSSessionsManager = GetEOSSessionsManager;
		if (~(getEOSSessionsManager.userLoggedIn ? 1u : 0u) == 0)
		{
			EOSSessionsManager getEOSSessionsManager2 = ((UISessionsMatchmakingMenu)(object)getEOSSessionsManager).GetEOSSessionsManager;
			// not recovered: Unmanaged memory load: [3CD6048]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE4F48]
			object obj2 = 0;
			UnityAction call = new UnityAction(this, (IntPtr)obj2);
			getEOSSessionsManager2.OnPresenceChange.RemoveListener(call);
			EOSSessionsManager getEOSSessionsManager3 = ((UISessionsMatchmakingMenu)(object)getEOSSessionsManager2.OnPresenceChange).GetEOSSessionsManager;
			getEOSSessionsManager3.OnLoggedOut();
		}
	}

	[Token(Token = "0x60004BE")]
	[Address(RVA = "0x1C4A524", Offset = "0x1C46524", Length = "0x3CC")]
	public unsafe bool TryGetExistingUISessionEntryById(string sessionId, out UISessionEntry entry)
	{
		bool flag = (object)SessionContentParent == null;
		ref UISessionEntry reference = ref entry;
		string text = sessionId;
		object obj2 = default;
		object obj6;
		UISessionsMatchmakingMenu uISessionsMatchmakingMenu = default;
		object obj20 = default;
		OutOfMemoryException ex4 = default;
		IEnumerator enumerator3 = default;
		bool result;
		object obj28;
		object obj;
		object obj7 = default;
		object obj21;
		object obj22;
		if (!flag)
		{
			Transform transform = SessionContentParent.transform;
			bool flag2 = (object)transform == null;
			reference = ref entry;
			text = null;
			if (!flag2)
			{
				IEnumerator enumerator = transform.GetEnumerator();
				bool flag3 = enumerator == null;
				reference = ref entry;
				obj = (object)(&obj2);
				if (flag3)
				{
					goto IL_0461;
				}
				// not recovered: Unmanaged memory load: [3CD4D10]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [3CD4D20]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [3CE4F50]
				object obj5 = 0;
				ref UISessionEntry reference2 = ref entry;
				obj6 = obj7;
				object obj8 = 0;
				IEnumerator enumerator2 = enumerator;
				object obj12 = default;
				object obj24 = default;
				while (true)
				{
					nint num = (nint)enumerator2;
					// not recovered: Unmanaged memory load: [v315 @ X8_v22 (Il2CppClass<System.Collections.IEnumerator>)+126]
					obj = 0;
					// not recovered: Unmanaged memory load: [v315 @ X8_v22 (Il2CppClass<System.Collections.IEnumerator>)+126]
					if ((nint)0 == 0)
					{
						goto IL_0137;
					}
					// not recovered: Unmanaged memory load: [v315 @ X8_v22 (Il2CppClass<System.Collections.IEnumerator>)+90]
					object obj9 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v466 @ X10_v29-8]
						if (0 == (nint)obj3)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v315 @ X8_v22 (Il2CppClass<System.Collections.IEnumerator>)+126]
						obj = -1;
						obj6 = obj9 + 16;
						bool flag4 = (nint)obj != 1;
						obj9 = obj6;
						if (flag4)
						{
							continue;
						}
						goto IL_0137;
					}
					obj = obj9;
					object obj10 = num + obj9;
					object obj11 = obj10 + 304;
					reference = ref reference2;
					obj6 = obj9;
					goto IL_07f4;
					IL_0244:
					// not recovered: Method not found @186D9C8
					reference = ref *(UISessionEntry*)1;
					goto IL_0866;
					IL_0866:
					// not recovered: Unmanaged memory load: [v748 @ X0_v49+8]
					text = (string)0;
					// not recovered: Indirect call: [v748 @ X0_v49] (should have been resolved before IL gen)
					if (obj12 != null)
					{
						text = (string)obj4;
						object obj13 = obj12;
						// not recovered: Unmanaged memory load: [v755 @ X8_v31+128]
						obj6 = 0;
						// not recovered: Unmanaged memory load: [v221 @ X1_v8 (System.String)+128]
						obj = 0;
						// not recovered: Unmanaged memory load: [v755 @ X8_v31+128]
						nint num2 = 0;
						// not recovered: Unmanaged memory load: [v221 @ X1_v8 (System.String)+128]
						bool flag5 = num2 < 0;
						object obj14 = !flag5;
						object obj15 = ~obj14;
						if (obj15 == null)
						{
							// not recovered: Unmanaged memory load: [v755 @ X8_v31+A8]
							nint num3 = 0;
							// not recovered: Unmanaged memory load: [v221 @ X1_v8 (System.String)+128]
							object obj16 = num3 + 0;
							// not recovered: Unmanaged memory load: [v779 @ X8_v34-8]
							if (0 == (nint)text)
							{
								// not recovered: Method not found @1E45870
								bool flag6 = obj8 == null;
								object obj17 = !flag6;
								if (obj17 == null)
								{
									obj8 = 1;
								}
								bool flag7 = null == uISessionsMatchmakingMenu;
								bool flag8 = !flag7;
								object obj18 = !flag8;
								reference = ref *(UISessionEntry*)null;
								if (obj18 == null)
								{
									bool flag9 = (object)uISessionsMatchmakingMenu == null;
									reference = ref *(UISessionEntry*)null;
									text = (string)(object)uISessionsMatchmakingMenu;
									if (flag9)
									{
										goto IL_069d;
									}
									Toggle joinInProgressVal = uISessionsMatchmakingMenu.JoinInProgressVal;
									bool flag10 = (object)uISessionsMatchmakingMenu.JoinInProgressVal == null;
									reference = ref *(UISessionEntry*)null;
									if (!flag10)
									{
										bool flag11 = (string)(object)((MonoBehaviour)joinInProgressVal).m_CancellationTokenSource != sessionId;
										bool flag12 = !flag11;
										reference = ref *(UISessionEntry*)null;
										if (flag12)
										{
											goto IL_04a1;
										}
									}
								}
								bool flag13 = enumerator == null;
								object obj19 = !flag13;
								obj7 = obj6;
								reference2 = ref reference;
								enumerator2 = enumerator;
								if (obj19 != null)
								{
									continue;
								}
								goto IL_0461;
							}
						}
						InvalidCastException ex = new InvalidCastException();
					}
					NullReferenceException ex2 = new NullReferenceException();
					goto IL_068f;
					IL_069d:
					NullReferenceException ex3 = new NullReferenceException();
					obj7 = obj6;
					obj20 = 0;
					ex4 = null;
					obj21 = (object)(&obj2);
					obj22 = (object)(&enumerator3);
					goto IL_06d1;
					IL_0137:
					// not recovered: Method not found @186D9C8
					reference = ref *(UISessionEntry*)null;
					goto IL_07f4;
					IL_07f4:
					// not recovered: Unmanaged memory load: [v488 @ X0_v42+8]
					text = (string)0;
					// not recovered: Indirect call: [v488 @ X0_v42] (should have been resolved before IL gen)
					object obj23 = obj24 & 1;
					bool flag14 = obj23 == null;
					obj7 = obj6;
					if (flag14)
					{
						break;
					}
					if (enumerator == null)
					{
						goto IL_068f;
					}
					nint num4 = (nint)enumerator;
					// not recovered: Unmanaged memory load: [v549 @ X8_v27 (Il2CppClass<System.Collections.IEnumerator>)+126]
					obj = 0;
					// not recovered: Unmanaged memory load: [v549 @ X8_v27 (Il2CppClass<System.Collections.IEnumerator>)+126]
					if ((nint)0 == 0)
					{
						goto IL_0244;
					}
					// not recovered: Unmanaged memory load: [v549 @ X8_v27 (Il2CppClass<System.Collections.IEnumerator>)+90]
					object obj25 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v718 @ X10_v24-8]
						if (0 == (nint)obj3)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v549 @ X8_v27 (Il2CppClass<System.Collections.IEnumerator>)+126]
						obj = -1;
						obj6 = obj25 + 16;
						bool flag15 = (nint)obj != 1;
						obj25 = obj6;
						if (flag15)
						{
							continue;
						}
						goto IL_0244;
					}
					obj = obj25 + 1;
					object obj26 = num4 + obj;
					object obj27 = obj26 + 304;
					obj6 = obj25;
					goto IL_0866;
					IL_068f:
					NullReferenceException ex5 = new NullReferenceException();
					goto IL_069d;
				}
				obj20 = 0;
				ex4 = null;
				obj21 = (object)(&obj2);
				obj22 = (object)(&enumerator3);
				result = false;
				obj28 = 5;
				goto IL_0915;
			}
		}
		goto IL_06d1;
		IL_06ed:
		// not recovered: Method not found @186C100
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj20 = 1;
		}
		else
		{
			if ((nint)text != 1)
			{
				// not recovered: Method not found @15D4910
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				bool result2 = default;
				return result2;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj29 = default;
			ex4 = (OutOfMemoryException)obj29;
		}
		result = false;
		obj28 = 0;
		goto IL_0915;
		IL_095c:
		bool flag16 = ex4 == null;
		object obj30 = !flag16;
		if (obj30 != null)
		{
			goto IL_06df;
		}
		bool flag17 = obj20 == null;
		object obj31 = !flag17;
		OutOfMemoryException ex6 = ex4;
		if (obj31 != null)
		{
			goto IL_06ed;
		}
		if ((nint)obj28 != 5)
		{
			bool flag18 = obj28 == null;
			object obj32 = !flag18;
			if (obj32 != null)
			{
				goto IL_09c7;
			}
		}
		ref UISessionEntry reference3 = ref *(UISessionEntry*)null;
		// not recovered: Method not found @1833880
		result = false;
		goto IL_09c7;
		IL_09a8:
		// not recovered: Unmanaged memory load: [v699 @ X0_v12+8]
		text = (string)0;
		// not recovered: Indirect call: [v699 @ X0_v12] (should have been resolved before IL gen)
		goto IL_095c;
		IL_06df:
		ex6 = new OutOfMemoryException();
		goto IL_06ed;
		IL_0599:
		// not recovered: Method not found @186D9C8
		reference = ref *(UISessionEntry*)null;
		goto IL_09a8;
		IL_0915:
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj33 = 0;
		text = (string)obj33;
		// not recovered: Method not found @1833984
		UISessionsMatchmakingMenu uISessionsMatchmakingMenu2 = default;
		obj21 = uISessionsMatchmakingMenu2;
		if ((object)uISessionsMatchmakingMenu2 == null)
		{
			goto IL_095c;
		}
		nint num5 = (nint)uISessionsMatchmakingMenu2;
		// not recovered: Unmanaged memory load: [v492 @ X8_v8 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.UISessionsMatchmakingMenu>)+126]
		obj = 0;
		// not recovered: Unmanaged memory load: [v492 @ X8_v8 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.UISessionsMatchmakingMenu>)+126]
		if ((nint)0 == 0)
		{
			goto IL_0599;
		}
		// not recovered: Unmanaged memory load: [v492 @ X8_v8 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.UISessionsMatchmakingMenu>)+90]
		object obj34 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v597 @ X10_v7-8]
			if (0 == (nint)obj33)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v492 @ X8_v8 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.UISessionsMatchmakingMenu>)+126]
			obj = -1;
			obj7 = obj34 + 16;
			bool flag19 = (nint)obj != 1;
			obj34 = obj7;
			if (flag19)
			{
				continue;
			}
			goto IL_0599;
		}
		obj = obj34;
		object obj35 = num5 + obj34;
		object obj36 = obj35 + 304;
		obj7 = obj34;
		goto IL_09a8;
		IL_06d1:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_06df;
		IL_09c7:
		return result;
		IL_0461:
		throw new NullReferenceException();
		IL_04a1:
		reference3 = ref *(UISessionEntry*)uISessionsMatchmakingMenu;
		// not recovered: Method not found @1833880
		reference = ref *(UISessionEntry*)null;
		obj7 = obj6;
		obj20 = 0;
		ex4 = null;
		obj21 = (object)(&obj2);
		obj22 = (object)(&enumerator3);
		result = true;
		obj28 = 4;
		goto IL_0915;
	}

	[Token(Token = "0x60004BF")]
	[Address(RVA = "0x1C4A8F0", Offset = "0x1C468F0", Length = "0x150")]
	public void OnSessionRefresh(Session session, SessionDetails details)
	{
		if (TryGetExistingUISessionEntryById(session.Id, out var entry))
		{
			// not recovered: Unmanaged memory load: [3CE4F68]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE4F58]
			object obj2 = 0;
			string message = (string)obj + session.Id + (string)obj2;
			Debug.Log(message);
			entry.SetUIElementsFromSessionAndDetails(session, details, this);
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CE4F70]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE4F60]
			object obj4 = 0;
			string message2 = (string)obj3 + session.Id + (string)obj4;
			Debug.Log(message2);
		}
	}

	[Token(Token = "0x60004C0")]
	[Address(RVA = "0x1C4AA40", Offset = "0x1C46A40", Length = "0x40")]
	public override string GetFriendInteractButtonText()
	{
		// not recovered: Unmanaged memory load: [3CE4618]
		return (string)0;
	}

	[Token(Token = "0x60004C1")]
	[Address(RVA = "0x1C4AA80", Offset = "0x1C46A80", Length = "0xD4")]
	public override void OnFriendInteractButtonClicked(FriendData friendData)
	{
		EOSSessionsManager getEOSSessionsManager = GetEOSSessionsManager;
		if (getEOSSessionsManager.TryGetPresenceSession(out var foundSession))
		{
			bool flag = foundSession.ActiveSession == null;
			if (!flag)
			{
				EOSSessionsManager getEOSSessionsManager2 = ((UISessionsMatchmakingMenu)flag).GetEOSSessionsManager;
				getEOSSessionsManager2.InviteToSession(foundSession.Name, friendData.UserProductUserId);
				return;
			}
		}
		// not recovered: Unmanaged memory load: [3CE4F78]
		object message = 0;
		Debug.LogError(message);
	}

	[Token(Token = "0x60004C2")]
	[Address(RVA = "0x1C4AB54", Offset = "0x1C46B54", Length = "0x60")]
	public override FriendInteractionState GetFriendInteractionState(FriendData friendData)
	{
		if (friendData != null)
		{
			if (friendData.IsFriend() && friendData.IsOnline() && OwnInvitationState__BackingField != OwnSessionInvitationAbilityState.NoSessionToInviteTo)
			{
				object obj = OwnInvitationState__BackingField - 1;
				bool flag = obj == null;
				object obj2 = !flag;
				object obj3 = ~obj2;
				if (obj3 == null)
				{
					return FriendInteractionState.Enabled;
				}
				return FriendInteractionState.Disabled;
			}
			return FriendInteractionState.Hidden;
		}
		NullReferenceException ex = new NullReferenceException();
		return (FriendInteractionState)ex;
	}

	[Token(Token = "0x60004C3")]
	[Address(RVA = "0x1C4ABB4", Offset = "0x1C46BB4", Length = "0x1D4")]
	public unsafe override void OnFriendStateChanged()
	{
		ActiveSessionInfo? outActiveSessionInfo = default;
		object obj = (object)(&outActiveSessionInfo);
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		obj = 0;
		EOSSessionsManager eOSSessionsManager = GetEOSSessionsManager;
		bool flag;
		Handle handle;
		Handle handle2;
		ActiveSessionInfo activeSessionInfo;
		object obj6 = default;
		object obj7 = default;
		SessionDetailsInfo? sessionDetailsInfo = default;
		object obj8 = default;
		object obj4;
		object obj2;
		nint num;
		if (eOSSessionsManager != null)
		{
			flag = eOSSessionsManager.TryGetPresenceSession(out var foundSession);
			bool flag2 = !flag;
			obj2 = 0;
			handle = (Handle)(&foundSession);
			if (flag2)
			{
				goto IL_010f;
			}
			bool flag3 = foundSession == null;
			obj2 = 0;
			num = (nint)(&foundSession);
			eOSSessionsManager = (EOSSessionsManager)flag;
			if (!flag3)
			{
				flag = foundSession.ActiveSession == null;
				bool flag4 = !flag;
				obj2 = 0;
				handle = null;
				if (!flag4)
				{
					goto IL_010f;
				}
				bool flag5 = foundSession == null;
				obj2 = 0;
				num = unchecked((nint)null);
				eOSSessionsManager = (EOSSessionsManager)flag;
				if (!flag5)
				{
					bool flag6 = (byte)(~(foundSession.InvitesAllowed ? 1u : 0u)) != 0;
					obj2 = 0;
					handle2 = null;
					activeSessionInfo = (ActiveSessionInfo)flag;
					if (!flag6)
					{
						bool flag7 = (object)foundSession.ActiveSession == null;
						obj2 = 0;
						num = unchecked((nint)null);
						eOSSessionsManager = (EOSSessionsManager)(object)foundSession.ActiveSession;
						if (flag7)
						{
							goto IL_049f;
						}
						ActiveSessionCopyInfoOptions options = default;
						Result result = foundSession.ActiveSession.CopyInfo(ref options, out outActiveSessionInfo);
						bool flag8 = result == Result.Success;
						object obj3 = !flag8;
						obj4 = 0;
						obj2 = (object)(&outActiveSessionInfo);
						handle2 = (Handle)(&options);
						activeSessionInfo = (ActiveSessionInfo)result;
						if (obj3 == null)
						{
							bool flag9 = (ActiveSessionInfo)outActiveSessionInfo == (ActiveSessionInfo)(object)0;
							obj4 = 0;
							obj2 = (object)(&outActiveSessionInfo);
							handle2 = (Handle)(&options);
							activeSessionInfo = (ActiveSessionInfo)result;
							if (!flag9)
							{
								ActiveSessionInfo value = outActiveSessionInfo.Value;
								object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj6, 20));
								// not recovered: Method not found @3AE3D60
								num = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj7, 4));
								// not recovered: Method not found @3AE3D60
								bool flag10 = (SessionDetailsInfo)sessionDetailsInfo == (SessionDetailsInfo)(object)0;
								obj4 = 0;
								obj2 = 88;
								handle2 = (Handle)num;
								activeSessionInfo = (ActiveSessionInfo)eOSSessionsManager;
								if (!flag10)
								{
									bool flag11 = foundSession == null;
									obj4 = 0;
									obj2 = 88;
									if (flag11)
									{
										goto IL_049f;
									}
									if (~(foundSession.AllowJoinInProgress ? 1u : 0u) == 0)
									{
										goto IL_033e;
									}
									activeSessionInfo = outActiveSessionInfo.Value;
									bool flag12 = (nint)obj8 == 3;
									obj4 = 0;
									obj2 = 88;
									handle2 = null;
									if (!flag12)
									{
										activeSessionInfo = outActiveSessionInfo.Value;
										bool flag13 = (nint)obj8 != 4;
										obj4 = 0;
										obj2 = 88;
										handle2 = null;
										if (flag13)
										{
											goto IL_033e;
										}
									}
								}
							}
						}
					}
					goto IL_0480;
				}
			}
		}
		goto IL_049f;
		IL_010f:
		OwnInvitationState__BackingField = OwnSessionInvitationAbilityState.NoSessionToInviteTo;
		num = (nint)handle;
		NullReferenceException ex = (NullReferenceException)flag;
		goto IL_04ef;
		IL_033e:
		ActiveSessionInfo value2 = outActiveSessionInfo.Value;
		object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj6, 20));
		// not recovered: Method not found @3AE3D60
		object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj7, 4));
		// not recovered: Method not found @3AE3D60
		SessionDetailsInfo value3 = sessionDetailsInfo.Value;
		bool flag14 = obj8 == null;
		obj4 = 0;
		obj2 = 88;
		handle2 = null;
		activeSessionInfo = (ActiveSessionInfo)value3;
		if (flag14)
		{
			goto IL_0480;
		}
		obj4 = 0;
		obj2 = 88;
		num = unchecked((nint)null);
		ex = (NullReferenceException)value3;
		OwnSessionInvitationAbilityState ownSessionInvitationAbilityState = OwnSessionInvitationAbilityState.ValidSessionToInviteTo;
		goto IL_051e;
		IL_0480:
		num = (nint)handle2;
		ex = (NullReferenceException)activeSessionInfo;
		ownSessionInvitationAbilityState = OwnSessionInvitationAbilityState.InvalidSessionToInviteTo;
		goto IL_051e;
		IL_049f:
		// not recovered: Unmanaged memory load: [v13 @ SYSREG+28]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [v13 @ SYSREG+28]
		bool flag15 = num2 != 0;
		ex = (NullReferenceException)(object)eOSSessionsManager;
		if (!flag15)
		{
			ex = new NullReferenceException();
		}
		goto IL_04e4;
		IL_04e4:
		// not recovered: Method not found @3AE3E30
		return;
		IL_04ef:
		// not recovered: Unmanaged memory load: [v13 @ SYSREG+28]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [v13 @ SYSREG+28]
		if (num3 == 0)
		{
			return;
		}
		goto IL_04e4;
		IL_051e:
		OwnInvitationState__BackingField = ownSessionInvitationAbilityState;
		goto IL_04ef;
	}

	[Token(Token = "0x60004C4")]
	[Address(RVA = "0x1C4AD88", Offset = "0x1C46D88", Length = "0x20")]
	private void SetDirtyFlagAction()
	{
		nint num = (nint)this;
		// not recovered: Unmanaged memory load: [v2 @ X8_v1 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.UISessionsMatchmakingMenu>)+218]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v2 @ X8_v1 (Il2CppClass<PlayEveryWare.EpicOnlineServices.Samples.UISessionsMatchmakingMenu>)+210]
		object obj2 = 0;
		// not recovered: Indirect jump: v5 @ X3_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}
}
