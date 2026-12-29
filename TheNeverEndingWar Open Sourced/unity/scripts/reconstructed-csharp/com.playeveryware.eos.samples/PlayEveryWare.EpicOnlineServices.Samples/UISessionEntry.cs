using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices.Sessions;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000B2")]
public class UISessionEntry : MonoBehaviour
{
	[Token(Token = "0x4000364")]
	[FieldOffset(Offset = "0x20")]
	public Text NameTxt;

	[Token(Token = "0x4000365")]
	[FieldOffset(Offset = "0x28")]
	public Text StatusTxt;

	[Token(Token = "0x4000366")]
	[FieldOffset(Offset = "0x30")]
	public Text PlayersTxt;

	[Token(Token = "0x4000367")]
	[FieldOffset(Offset = "0x38")]
	public Text LevelTxt;

	[Token(Token = "0x4000368")]
	[FieldOffset(Offset = "0x40")]
	public Text JIPTxt;

	[Token(Token = "0x4000369")]
	[FieldOffset(Offset = "0x48")]
	public Text PermissionTxt;

	[Token(Token = "0x400036A")]
	[FieldOffset(Offset = "0x50")]
	public Text InvitesTxt;

	[Token(Token = "0x400036B")]
	[FieldOffset(Offset = "0x58")]
	public Button JoinButton;

	[HideInInspector]
	[Token(Token = "0x400036C")]
	[FieldOffset(Offset = "0x60")]
	public SessionDetails JoinSessionDetails;

	[Token(Token = "0x400036E")]
	[FieldOffset(Offset = "0x70")]
	public Button StartButton;

	[Token(Token = "0x400036F")]
	[FieldOffset(Offset = "0x78")]
	public Button EndButton;

	[Token(Token = "0x4000370")]
	[FieldOffset(Offset = "0x80")]
	public Button ModifyButton;

	[Token(Token = "0x4000371")]
	[FieldOffset(Offset = "0x88")]
	public Button LeaveButton;

	[Token(Token = "0x4000372")]
	[FieldOffset(Offset = "0x90")]
	public Action<string> StartOnClick;

	[Token(Token = "0x4000373")]
	[FieldOffset(Offset = "0x98")]
	public Action<string> EndOnClick;

	[Token(Token = "0x4000374")]
	[FieldOffset(Offset = "0xA0")]
	public Action<string> ModifyOnClick;

	[Token(Token = "0x4000375")]
	[FieldOffset(Offset = "0xA8")]
	public Action<string> LeaveOnClick;

	[Token(Token = "0x4000376")]
	[FieldOffset(Offset = "0xB0")]
	public Action<SessionDetails> JoinOnClick;

	[Token(Token = "0x1700002E")]
	[field: Token(Token = "0x400036D")]
	[field: FieldOffset(Offset = "0x68")]
	public Session RepresentedSession
	{
		[Token(Token = "0x600049C")]
		[Address(RVA = "0x1C47EB0", Offset = "0x1C43EB0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600049D")]
		[Address(RVA = "0x1C47EB8", Offset = "0x1C43EB8", Length = "0x8")]
		set
		{
			object obj = this + 104;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600049E")]
	[Address(RVA = "0x1C47EC0", Offset = "0x1C43EC0", Length = "0xCC")]
	public void OnlyEnableSearchResultButtons()
	{
		Transform transform = NameTxt.transform;
		GameObject gameObject = transform.gameObject;
		gameObject.SetActive(value: false);
		Transform transform2 = JoinButton.transform;
		GameObject gameObject2 = transform2.gameObject;
		gameObject2.SetActive(value: true);
		StartButton.interactable = true;
		StartButton.interactable = false;
		EndButton.interactable = false;
		ModifyButton.interactable = false;
		LeaveButton.interactable = false;
	}

	[Token(Token = "0x600049F")]
	[Address(RVA = "0x1C47F8C", Offset = "0x1C43F8C", Length = "0x13C")]
	public void EnableButtonsBySessionState(bool updating, OnlineSessionState state, bool isOwner)
	{
		if (state != OnlineSessionState.NoSession)
		{
			Transform transform = NameTxt.transform;
			GameObject gameObject = transform.gameObject;
			gameObject.SetActive(value: true);
			Selectable modifyButton;
			bool interactable3;
			if (isOwner)
			{
				object obj = (long)state & 0xFFFFFFFBL;
				object obj2 = (updating ? 1 : 0) ^ 1;
				object obj3 = obj - 2;
				bool flag = obj3 == null;
				bool interactable = (byte)((flag & obj2) ? 1 : 0) != 0;
				StartButton.interactable = interactable;
				object obj4 = state - 4;
				bool flag2 = obj4 == null;
				bool interactable2 = (byte)((flag2 & obj2) ? 1 : 0) != 0;
				EndButton.interactable = interactable2;
				modifyButton = ModifyButton;
				interactable3 = (byte)(obj2 & 1) != 0;
			}
			else
			{
				StartButton.interactable = false;
				EndButton.interactable = false;
				modifyButton = ModifyButton;
				interactable3 = false;
			}
			modifyButton.interactable = interactable3;
			Transform transform2 = JoinButton.transform;
			GameObject gameObject2 = transform2.gameObject;
			gameObject2.SetActive(value: false);
			LeaveButton.interactable = true;
		}
		else
		{
			OnlyEnableSearchResultButtons();
		}
	}

	[Token(Token = "0x60004A0")]
	[Address(RVA = "0x1C480C8", Offset = "0x1C440C8", Length = "0x90")]
	public void JoinOnClickHandler()
	{
		Action<SessionDetails> joinOnClick = JoinOnClick;
		if (JoinOnClick != null)
		{
			SessionDetails joinSessionDetails = JoinSessionDetails;
			IntPtr method_code = ((Delegate)joinOnClick).method_code;
			IntPtr method = ((Delegate)joinOnClick).method;
			IntPtr invoke_impl = ((Delegate)joinOnClick).invoke_impl;
			// not recovered: Indirect jump: v44 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CE4E50]
		object message = 0;
		Debug.LogError(message);
	}

	[Token(Token = "0x60004A1")]
	[Address(RVA = "0x1C48158", Offset = "0x1C44158", Length = "0xAC")]
	public void StartOnClickHandler()
	{
		Action<string> startOnClick = StartOnClick;
		if (StartOnClick != null)
		{
			Text nameTxt = NameTxt;
			nint num = (nint)nameTxt;
			// not recovered: Indirect call: [v47 @ X8_v8 (Il2CppClass<UnityEngine.UI.Text>)+5D0] (should have been resolved before IL gen)
			IntPtr method_code = ((Delegate)startOnClick).method_code;
			IntPtr method = ((Delegate)startOnClick).method;
			IntPtr invoke_impl = ((Delegate)startOnClick).invoke_impl;
			// not recovered: Indirect jump: v54 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CE4E58]
		object message = 0;
		Debug.LogError(message);
	}

	[Token(Token = "0x60004A2")]
	[Address(RVA = "0x1C48204", Offset = "0x1C44204", Length = "0xAC")]
	public void EndOnClickHandler()
	{
		Action<string> endOnClick = EndOnClick;
		if (EndOnClick != null)
		{
			Text nameTxt = NameTxt;
			nint num = (nint)nameTxt;
			// not recovered: Indirect call: [v47 @ X8_v8 (Il2CppClass<UnityEngine.UI.Text>)+5D0] (should have been resolved before IL gen)
			IntPtr method_code = ((Delegate)endOnClick).method_code;
			IntPtr method = ((Delegate)endOnClick).method;
			IntPtr invoke_impl = ((Delegate)endOnClick).invoke_impl;
			// not recovered: Indirect jump: v54 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CE4E60]
		object message = 0;
		Debug.LogError(message);
	}

	[Token(Token = "0x60004A3")]
	[Address(RVA = "0x1C482B0", Offset = "0x1C442B0", Length = "0xAC")]
	public void ModOnClickHandler()
	{
		Action<string> modifyOnClick = ModifyOnClick;
		if (ModifyOnClick != null)
		{
			Text nameTxt = NameTxt;
			nint num = (nint)nameTxt;
			// not recovered: Indirect call: [v47 @ X8_v8 (Il2CppClass<UnityEngine.UI.Text>)+5D0] (should have been resolved before IL gen)
			IntPtr method_code = ((Delegate)modifyOnClick).method_code;
			IntPtr method = ((Delegate)modifyOnClick).method;
			IntPtr invoke_impl = ((Delegate)modifyOnClick).invoke_impl;
			// not recovered: Indirect jump: v54 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CE4E68]
		object message = 0;
		Debug.LogError(message);
	}

	[Token(Token = "0x60004A4")]
	[Address(RVA = "0x1C4835C", Offset = "0x1C4435C", Length = "0xAC")]
	public void LeaveOnClickHandler()
	{
		Action<string> leaveOnClick = LeaveOnClick;
		if (LeaveOnClick != null)
		{
			Text nameTxt = NameTxt;
			nint num = (nint)nameTxt;
			// not recovered: Indirect call: [v47 @ X8_v8 (Il2CppClass<UnityEngine.UI.Text>)+5D0] (should have been resolved before IL gen)
			IntPtr method_code = ((Delegate)leaveOnClick).method_code;
			IntPtr method = ((Delegate)leaveOnClick).method;
			IntPtr invoke_impl = ((Delegate)leaveOnClick).invoke_impl;
			// not recovered: Indirect jump: v54 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CE4E70]
		object message = 0;
		Debug.LogError(message);
	}

	[Token(Token = "0x60004A5")]
	[Address(RVA = "0x1C48408", Offset = "0x1C44408", Length = "0x600")]
	public unsafe void SetUIElementsFromSession(Session session, UISessionsMatchmakingMenu ui)
	{
		Action<System.__Canon> action = (Action<System.__Canon>)(this + 104);
		action = (Action<System.__Canon>)(object)session;
		// not recovered: Method not found @1833880
		bool flag = session == null;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		UISessionsMatchmakingMenu uISessionsMatchmakingMenu = ui;
		Session session2 = session;
		Session session3 = session;
		NullReferenceException ex = default;
		object obj5 = default;
		OnlineSessionState onlineSessionState = default;
		bool flag12;
		List<System.__Canon>.Enumerator enumerator3 = default;
		nint num3;
		List<System.__Canon>.Enumerator enumerator4;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v241 @ X22_v4 (System.Action`1<System.__Canon>)-48]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v241 @ X22_v4 (System.Action`1<System.__Canon>)-48]
			bool flag2 = (nint)0 == 0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			uISessionsMatchmakingMenu = ui;
			session2 = session;
			session3 = session;
			if (!flag2)
			{
				object obj2 = obj;
				session2 = (Session)(object)session.Name;
				// not recovered: Unmanaged memory load: [v246 @ X8_v28+5E8]
				uISessionsMatchmakingMenu = (UISessionsMatchmakingMenu)0;
				// not recovered: Indirect call: [v246 @ X8_v28+5E0] (should have been resolved before IL gen)
				action = (Action<System.__Canon>)(object)StatusTxt;
				if (~(session.UpdateInProgress ? 1u : 0u) == 0)
				{
					bool flag3 = (object)StatusTxt == null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					session3 = session;
					if (flag3)
					{
						goto IL_08e6;
					}
					// not recovered: Unmanaged memory load: [3CE4EB8]
					object obj3 = 0;
					nint num = (nint)action;
					// not recovered: Indirect call: [v353 @ X9_v23 (Il2CppClass<System.Action`1<System.__Canon>>)+5E0] (should have been resolved before IL gen)
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CE4E80]
					object obj4 = 0;
					string text = ((Enum)(&ex)).ToString();
					bool flag4 = (object)StatusTxt == null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					obj5 = -1;
					ex = (NullReferenceException)obj4;
					onlineSessionState = session.SessionState;
					session2 = null;
					session3 = session;
					if (flag4)
					{
						goto IL_08e6;
					}
					nint num2 = (nint)action;
					// not recovered: Indirect call: [v370 @ X8_v50 (Il2CppClass<System.Action`1<System.__Canon>>)+5E0] (should have been resolved before IL gen)
					obj5 = -1;
					ex = (NullReferenceException)obj4;
					onlineSessionState = session.SessionState;
				}
				// not recovered: Unmanaged memory load: [3CE49E8]
				object format = 0;
				bool isOwner = session.DoesLocalUserOwnSession();
				EnableButtonsBySessionState(session.UpdateInProgress, session.SessionState, isOwner);
				// not recovered: Unmanaged memory load: [3CDC968]
				object obj6 = 0;
				action = (Action<System.__Canon>)(object)PlayersTxt;
				// not recovered: Method not found @1833988
				// not recovered: Method not found @1833988
				object obj7 = default;
				object obj8 = default;
				string text2 = string.Format((string)format, obj7, obj8);
				bool flag5 = (object)PlayersTxt == null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				object obj9 = obj7;
				num3 = unchecked((nint)null);
				uISessionsMatchmakingMenu = (UISessionsMatchmakingMenu)obj8;
				session2 = (Session)obj7;
				session3 = session;
				if (!flag5)
				{
					nint num4 = (nint)action;
					// not recovered: Unmanaged memory load: [v483 @ X8_v34 (Il2CppClass<System.Action`1<System.__Canon>>)+5E8]
					uISessionsMatchmakingMenu = (UISessionsMatchmakingMenu)0;
					// not recovered: Indirect call: [v483 @ X8_v34 (Il2CppClass<System.Action`1<System.__Canon>>)+5E0] (should have been resolved before IL gen)
					action = (Action<System.__Canon>)(object)JIPTxt;
					bool flag6 = (byte)(session + 48) != 0;
					string text3 = (flag6 ? ((bool*)1) : ((bool*)null))->ToString();
					bool flag7 = (object)JIPTxt == null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					obj9 = obj7;
					num3 = unchecked((nint)null);
					session2 = null;
					session3 = session;
					if (!flag7)
					{
						nint num5 = (nint)action;
						// not recovered: Unmanaged memory load: [3CE4E78]
						obj9 = 0;
						// not recovered: Unmanaged memory load: [v570 @ X8_v38 (Il2CppClass<System.Action`1<System.__Canon>>)+5E8]
						uISessionsMatchmakingMenu = (UISessionsMatchmakingMenu)0;
						// not recovered: Indirect call: [v570 @ X8_v38 (Il2CppClass<System.Action`1<System.__Canon>>)+5E0] (should have been resolved before IL gen)
						action = (Action<System.__Canon>)(object)PermissionTxt;
						string text4 = ((Enum)(&ex)).ToString();
						bool flag8 = (object)PermissionTxt == null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						num3 = unchecked((nint)null);
						obj5 = -1;
						ex = (NullReferenceException)obj9;
						onlineSessionState = (OnlineSessionState)session.PermissionLevel;
						session2 = null;
						session3 = session;
						if (!flag8)
						{
							nint num6 = (nint)action;
							// not recovered: Unmanaged memory load: [v225 @ X8_v40 (Il2CppClass<System.Action`1<System.__Canon>>)+5E8]
							uISessionsMatchmakingMenu = (UISessionsMatchmakingMenu)0;
							// not recovered: Indirect call: [v225 @ X8_v40 (Il2CppClass<System.Action`1<System.__Canon>>)+5E0] (should have been resolved before IL gen)
							action = (Action<System.__Canon>)(object)InvitesTxt;
							bool flag9 = (byte)(session + 49) != 0;
							string text5 = (flag9 ? ((bool*)1) : ((bool*)null))->ToString();
							bool flag10 = (object)InvitesTxt == null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							num3 = unchecked((nint)null);
							obj5 = -1;
							ex = (NullReferenceException)obj9;
							onlineSessionState = (OnlineSessionState)session.PermissionLevel;
							session2 = null;
							session3 = session;
							if (!flag10)
							{
								// not recovered: Unmanaged memory load: [3CD7318]
								obj9 = 0;
								// not recovered: Unmanaged memory load: [3CE4EA0]
								object obj10 = 0;
								// not recovered: Unmanaged memory load: [3CE4E88]
								object obj11 = 0;
								// not recovered: Unmanaged memory load: [3CE4E98]
								obj6 = 0;
								nint num7 = (nint)action;
								// not recovered: Unmanaged memory load: [3CE4E90]
								format = 0;
								// not recovered: Indirect call: [v226 @ X8_v41 (Il2CppClass<System.Action`1<System.__Canon>>)+5E0] (should have been resolved before IL gen)
								Action<System.__Canon> action2 = new Action<System.__Canon>(ui, (IntPtr)obj10);
								object obj12 = this + 144;
								obj12 = action2;
								// not recovered: Method not found @1833880
								Action<System.__Canon> action3 = new Action<System.__Canon>(ui, (IntPtr)obj11);
								object obj13 = this + 152;
								obj13 = action3;
								// not recovered: Method not found @1833880
								Action<System.__Canon> action4 = new Action<System.__Canon>(ui, (IntPtr)obj6);
								object obj14 = this + 160;
								obj14 = action4;
								// not recovered: Method not found @1833880
								Action<System.__Canon> action5 = new Action<System.__Canon>(ui, (IntPtr)format);
								object obj15 = this + 168;
								obj15 = action5;
								// not recovered: Method not found @1833880
								bool flag11 = session.Attributes == null;
								enumerator = (List<System.__Canon>.Enumerator)0;
								num3 = unchecked((nint)null);
								obj5 = -1;
								ex = (NullReferenceException)obj9;
								onlineSessionState = (OnlineSessionState)session.PermissionLevel;
								uISessionsMatchmakingMenu = (UISessionsMatchmakingMenu)format;
								session2 = (Session)(object)action5;
								session3 = session;
								action = action5;
								if (!flag11)
								{
									// not recovered: Unmanaged memory load: [3CE4EC0]
									action = (Action<System.__Canon>)0;
									List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)session.Attributes).GetEnumerator();
									num3 = unchecked((nint)null);
									uISessionsMatchmakingMenu = (UISessionsMatchmakingMenu)format;
									object obj16 = default;
									while (true)
									{
										flag12 = enumerator.MoveNext();
										if (!flag12)
										{
											break;
										}
										if (obj16 != null)
										{
											// not recovered: Unmanaged memory load: [v680 @ stack_-98 (System.Object)+18]
											if ((nint)0 != 0)
											{
												// not recovered: Unmanaged memory load: [v680 @ stack_-98 (System.Object)+18]
												bool flag13 = ((string)0).Equals((string)(object)action, StringComparison.OrdinalIgnoreCase);
												bool flag14 = !flag13;
												num3 = unchecked((nint)null);
												uISessionsMatchmakingMenu = (UISessionsMatchmakingMenu)5;
												if (flag14)
												{
													continue;
												}
												goto IL_0662;
											}
										}
										else
										{
											NullReferenceException ex2 = new NullReferenceException();
										}
										NullReferenceException ex3 = new NullReferenceException();
										enumerator = enumerator3;
										enumerator4 = enumerator3;
										obj5 = 0;
										ex = (NullReferenceException)(&enumerator);
										onlineSessionState = OnlineSessionState.NoSession;
										session2 = null;
										session3 = session;
										goto IL_08e6;
									}
									goto IL_0ae8;
								}
							}
						}
					}
				}
			}
		}
		goto IL_08e6;
		IL_0b85:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0ba8:
		bool flag15 = onlineSessionState == OnlineSessionState.NoSession;
		object obj17 = !flag15;
		object obj18;
		object obj21;
		if (obj17 == null)
		{
			if ((nint)obj18 != 6)
			{
				bool flag16 = obj18 == null;
				object obj19 = !flag16;
				if (obj19 != null)
				{
					return;
				}
			}
			object obj20 = obj21 & 1;
			if (obj20 != null)
			{
				// not recovered: Unmanaged memory load: [3CE4EB0]
				object obj22 = 0;
				// not recovered: Unmanaged memory load: [3CE1340]
				object obj23 = 0;
				string text6 = (string)obj22 + session3.Name + (string)obj23;
				// not recovered: Unmanaged memory load: [3CD4F50]
				object obj24 = 0;
				object obj25 = obj24;
				// not recovered: Unmanaged memory load: [v603 @ X21_v5+38]
				object obj26 = 0;
				// not recovered: Unmanaged memory load: [v603 @ X21_v5+38]
				bool flag17 = (nint)0 == 0;
				object obj27 = !flag17;
				if (obj27 == null)
				{
					throw new ArgumentNullException();
				}
				object obj28 = obj26;
				// not recovered: Unmanaged memory load: [v628 @ X0_v10+98]
				object obj29 = 0;
				Debug.LogErrorFormat(text6, (object[])obj29);
				Text levelTxt = LevelTxt;
				bool flag18 = (object)LevelTxt == null;
				num3 = unchecked((nint)null);
				uISessionsMatchmakingMenu = null;
				session2 = (Session)obj29;
				session3 = (Session)(object)text6;
				if (!flag18)
				{
					// not recovered: Unmanaged memory load: [3CE4EA8]
					object obj30 = 0;
					nint num8 = (nint)levelTxt;
					// not recovered: Indirect call: [v583 @ X9_v7 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
					return;
				}
				goto IL_08e6;
			}
			return;
		}
		goto IL_08f4;
		IL_0662:
		Text levelTxt2 = LevelTxt;
		bool flag19 = (object)LevelTxt == null;
		enumerator = enumerator3;
		enumerator4 = enumerator3;
		num3 = unchecked((nint)null);
		obj5 = 0;
		ex = (NullReferenceException)(&enumerator);
		onlineSessionState = OnlineSessionState.NoSession;
		uISessionsMatchmakingMenu = (UISessionsMatchmakingMenu)5;
		session2 = (Session)(object)action;
		session3 = session;
		if (flag19)
		{
			goto IL_0903;
		}
		nint num9 = (nint)levelTxt2;
		// not recovered: Unmanaged memory load: [v700 @ X8_v46 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
		uISessionsMatchmakingMenu = (UISessionsMatchmakingMenu)0;
		// not recovered: Indirect call: [v700 @ X8_v46 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		num3 = unchecked((nint)null);
		goto IL_0ae8;
		IL_08f4:
		// not recovered: Method not found @186C100
		goto IL_0903;
		IL_0903:
		NullReferenceException ex4 = new NullReferenceException();
		object obj31;
		NullReferenceException ex5;
		if ((nint)session2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			onlineSessionState = OnlineSessionState.Creating;
			obj31 = obj5;
		}
		else
		{
			bool flag20 = (nint)session2 != 1;
			ex5 = ex4;
			if (flag20)
			{
				goto IL_0b85;
			}
			// not recovered: Method not found @3AE3D70
			object obj32 = default;
			obj31 = obj32;
			// not recovered: Method not found @3AE3D80
			obj5 = obj32;
		}
		// not recovered: Method not found @277284C
		bool flag21 = obj31 == null;
		object obj33 = !flag21;
		NullReferenceException ex6;
		if (obj33 == null)
		{
			session2 = null;
			ex6 = ex;
			obj18 = 0;
			obj21 = 1;
			goto IL_0ba8;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		session2 = null;
		ex5 = (NullReferenceException)(object)ex7;
		goto IL_0b85;
		IL_0ae8:
		obj21 = (flag12 ? 1 : 0) ^ 1;
		// not recovered: Method not found @277284C
		enumerator = enumerator3;
		enumerator4 = enumerator3;
		obj5 = 0;
		ex = (NullReferenceException)(&enumerator);
		onlineSessionState = OnlineSessionState.NoSession;
		session2 = null;
		ex6 = (NullReferenceException)(&enumerator);
		obj18 = 6;
		session3 = session;
		goto IL_0ba8;
		IL_08e6:
		ex6 = new NullReferenceException();
		goto IL_08f4;
	}

	[Token(Token = "0x60004A6")]
	[Address(RVA = "0x1C48A08", Offset = "0x1C44A08", Length = "0xB8")]
	public void SetUIElementsFromSessionAndDetails(Session session, SessionDetails details, UISessionsMatchmakingMenu ui)
	{
		// not recovered: Unmanaged memory load: [3CE4EC8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4ED0]
		object obj2 = 0;
		SetUIElementsFromSession(session, ui);
		Action<System.__Canon> action = new Action<System.__Canon>(ui, (IntPtr)obj2);
		object obj3 = this + 176;
		obj3 = action;
		// not recovered: Method not found @1833880
		object obj4 = this + 96;
		obj4 = details;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60004A7")]
	[Address(RVA = "0x1C48AC0", Offset = "0x1C44AC0", Length = "0x8")]
	public UISessionEntry()
	{
	}
}
