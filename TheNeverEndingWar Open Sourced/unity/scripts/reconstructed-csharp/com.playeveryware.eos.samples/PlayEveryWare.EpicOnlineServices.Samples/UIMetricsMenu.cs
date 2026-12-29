using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Epic.OnlineServices;
using Epic.OnlineServices.Metrics;
using Epic.OnlineServices.UserInfo;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000B6")]
public class UIMetricsMenu : SampleMenu
{
	[Token(Token = "0x4000390")]
	[FieldOffset(Offset = "0x38")]
	public UIConsoleInputField DisplayNameVal;

	[Token(Token = "0x4000391")]
	[FieldOffset(Offset = "0x40")]
	public Dropdown ControllerTypeDropdown;

	[Token(Token = "0x4000392")]
	[FieldOffset(Offset = "0x48")]
	public UIConsoleInputField ServerIpVal;

	[Token(Token = "0x4000393")]
	[FieldOffset(Offset = "0x50")]
	public Text ErrorMessageTxt;

	[Token(Token = "0x4000394")]
	[FieldOffset(Offset = "0x58")]
	public UIConsoleInputField SessionIdVal;

	[Token(Token = "0x4000395")]
	[FieldOffset(Offset = "0x60")]
	public Button BeginBtn;

	[Token(Token = "0x4000396")]
	[FieldOffset(Offset = "0x68")]
	public Button EndBtn;

	[Token(Token = "0x4000397")]
	[FieldOffset(Offset = "0x70")]
	private readonly Regex _ipv4Validator;

	[Token(Token = "0x4000398")]
	[FieldOffset(Offset = "0x78")]
	private readonly Regex _ipv6Validator;

	[Token(Token = "0x4000399")]
	[FieldOffset(Offset = "0x80")]
	private EOSMetricsManager MetricsManager;

	[Token(Token = "0x400039A")]
	[FieldOffset(Offset = "0x88")]
	private EOSUserInfoManager UserInfoManager;

	[CompilerGenerated]
	[Token(Token = "0x400039B")]
	[FieldOffset(Offset = "0x90")]
	private bool Initialized__BackingField;

	[Token(Token = "0x17000031")]
	private bool Initialized
	{
		[CompilerGenerated]
		[Token(Token = "0x60004C8")]
		[Address(RVA = "0x1C4AE70", Offset = "0x1C46E70", Length = "0x8")]
		get
		{
			return Initialized__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60004C9")]
		[Address(RVA = "0x1C4AE78", Offset = "0x1C46E78", Length = "0x8")]
		set
		{
			Initialized__BackingField = value;
		}
	}

	[Token(Token = "0x60004CA")]
	[Address(RVA = "0x1C4AE80", Offset = "0x1C46E80", Length = "0x4")]
	private void Start()
	{
		Initialize();
	}

	[Token(Token = "0x60004CB")]
	[Address(RVA = "0x1C4AE84", Offset = "0x1C46E84", Length = "0x2BC")]
	private void Initialize()
	{
		bool flag = (byte)(~(Initialized__BackingField ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj != null)
		{
			return;
		}
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		List<System.__Canon> list;
		if (instance != null)
		{
			// not recovered: Unmanaged memory load: [3CE4F80]
			object obj2 = 0;
			// not recovered: Method not found @207FFB0
			object obj3 = this + 128;
			object obj4 = default;
			obj3 = obj4;
			// not recovered: Method not found @1833880
			EOSManager.EOSSingleton instance2 = EOSManager.Instance;
			if (instance2 != null)
			{
				// not recovered: Unmanaged memory load: [3CE2AC8]
				object obj5 = 0;
				// not recovered: Method not found @207FFB0
				object obj6 = this + 136;
				object obj7 = default;
				obj6 = obj7;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE4378]
				object obj8 = 0;
				list = new List<System.__Canon>();
				// not recovered: Unmanaged memory load: [3CE4F88]
				object obj9 = 0;
				Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj9);
				string[] names = Enum.GetNames(typeFromHandle);
				if (names != null)
				{
					if (names.Length < 1)
					{
						goto IL_0328;
					}
					// not recovered: Unmanaged memory load: [3CE4390]
					object obj10 = 0;
					object obj11 = names.Length & 0xFFFFFFFFL;
					object obj12 = names + 32;
					object obj13 = 0;
					while (true)
					{
						bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11);
						object obj14 = !flag2;
						if (obj14 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v218 @ X27_v6+v220 @ X24_v7*8]
						Dropdown.OptionData optionData = new Dropdown.OptionData((string)0);
						if (list != null)
						{
							System.__Canon[] items = list._items;
							int version = list._version + 1;
							list._version = version;
							if (list._items != null)
							{
								bool flag3 = list._size < items.Length;
								object obj15 = !flag3;
								if (obj15 == null)
								{
									int size = list._size + 1;
									list._size = size;
									bool flag4 = list._size < items.Length;
									object obj16 = !flag4;
									if (obj16 != null)
									{
										break;
									}
									object obj17 = list._items + list._size;
									object obj18 = obj17 + 32;
									obj18 = optionData;
									// not recovered: Method not found @1833880
								}
								else
								{
									list.AddWithResize((System.__Canon)(object)optionData);
								}
								obj11 = names.Length;
								obj13++;
								if ((nint)obj13 < names.Length)
								{
									continue;
								}
								goto IL_0328;
							}
						}
						goto IL_03f9;
					}
					goto IL_0407;
				}
			}
		}
		goto IL_03f9;
		IL_0328:
		if ((object)ControllerTypeDropdown != null)
		{
			ControllerTypeDropdown.options = (List<Dropdown.OptionData>)(object)list;
			if ((object)ControllerTypeDropdown != null)
			{
				ControllerTypeDropdown.value = 0;
				if ((object)ErrorMessageTxt != null)
				{
					GameObject gameObject = ErrorMessageTxt.gameObject;
					if ((object)gameObject != null)
					{
						gameObject.SetActive(value: false);
						UpdateButtons();
						Initialized__BackingField = true;
						return;
					}
				}
			}
		}
		goto IL_03f9;
		IL_0407:
		throw new IndexOutOfRangeException();
		IL_03f9:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0407;
	}

	[Token(Token = "0x60004CC")]
	[Address(RVA = "0x1C4B1A0", Offset = "0x1C471A0", Length = "0x88")]
	protected override void OnDestroy()
	{
		base.OnDestroy();
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		instance.RemoveManager<T>();
	}

	[Token(Token = "0x60004CD")]
	[Address(RVA = "0x1C4B228", Offset = "0x1C47228", Length = "0xA0")]
	private unsafe bool ValidateIp(ref string ip)
	{
		if (string.IsNullOrWhiteSpace(ip))
		{
			ref string reference = ref *(string*)null;
			// not recovered: Method not found @1833880
			goto IL_00d6;
		}
		if (ip != null)
		{
			string text = ip.Trim();
			ref string reference = ref *(string*)text;
			// not recovered: Method not found @1833880
			if (_ipv4Validator != null)
			{
				if (_ipv4Validator.IsMatch(ip))
				{
					goto IL_00d6;
				}
				if (_ipv6Validator != null)
				{
					return _ipv6Validator.IsMatch(ip);
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_00d6:
		return true;
	}

	[Token(Token = "0x60004CE")]
	[Address(RVA = "0x1C4B2C8", Offset = "0x1C472C8", Length = "0xA8")]
	private void LogError(string error)
	{
		Text errorMessageTxt = ErrorMessageTxt;
		// not recovered: Unmanaged memory load: [3CE4F98]
		object obj = 0;
		nint num = (nint)errorMessageTxt;
		// not recovered: Indirect call: [v46 @ X8_v3 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
		string message = (string)obj + error;
		Debug.LogError(message);
	}

	[Token(Token = "0x60004CF")]
	[Address(RVA = "0x1C4B370", Offset = "0x1C47370", Length = "0x7C")]
	private bool CheckError()
	{
		Text errorMessageTxt = ErrorMessageTxt;
		bool flag;
		if ((object)ErrorMessageTxt != null)
		{
			nint num = (nint)errorMessageTxt;
			// not recovered: Indirect call: [v10 @ X8_v2 (Il2CppClass<UnityEngine.UI.Text>)+5D0] (should have been resolved before IL gen)
			// not recovered: Unmanaged memory load: [3CE0FF0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v31 @ X8_v5+98]
			object obj3 = 0;
			string text = default;
			flag = text != (string)obj3;
			if (!flag)
			{
				goto IL_00ef;
			}
			if ((object)ErrorMessageTxt != null)
			{
				GameObject gameObject = ErrorMessageTxt.gameObject;
				if ((object)gameObject != null)
				{
					gameObject.SetActive(value: true);
					goto IL_00ef;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_00ef:
		return flag;
	}

	[Token(Token = "0x60004D0")]
	[Address(RVA = "0x1C4B140", Offset = "0x1C47140", Length = "0x60")]
	private void UpdateButtons()
	{
		EOSMetricsManager metricsManager = MetricsManager;
		if (MetricsManager != null)
		{
			bool interactable = !metricsManager.sessionActive;
			BeginBtn.interactable = interactable;
			bool flag = !metricsManager.sessionActive;
			bool interactable2 = !flag;
			EndBtn.interactable = interactable2;
		}
	}

	[Token(Token = "0x60004D1")]
	[Address(RVA = "0x1C4B3EC", Offset = "0x1C473EC", Length = "0x238")]
	public void BeginSessionOnClick()
	{
		Text errorMessageTxt = ErrorMessageTxt;
		if ((object)ErrorMessageTxt != null)
		{
			// not recovered: Unmanaged memory load: [3CE0FF0]
			object obj = 0;
			nint num = (nint)errorMessageTxt;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v48 @ X8_v7+98]
			object obj3 = 0;
			// not recovered: Indirect call: [v47 @ X9_v3 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
			UIConsoleInputField displayNameVal = DisplayNameVal;
			if ((object)DisplayNameVal != null)
			{
				InputField inputField = displayNameVal.InputField;
				if ((object)displayNameVal.InputField != null && inputField.m_Text != null)
				{
					string text = inputField.m_Text.Trim();
					if (string.IsNullOrWhiteSpace(text))
					{
						// not recovered: Unmanaged memory load: [3CE4FA8]
						object error = 0;
						LogError((string)error);
					}
					// not recovered: Unmanaged memory load: [3CE4F88]
					object obj4 = 0;
					Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj4);
					if ((object)ControllerTypeDropdown != null)
					{
						List<Dropdown.OptionData> options = ControllerTypeDropdown.options;
						Dropdown controllerTypeDropdown = ControllerTypeDropdown;
						if ((object)ControllerTypeDropdown != null && options != null)
						{
							System.__Canon _Canon = ((List<System.__Canon>)(object)options)[controllerTypeDropdown.m_Value];
							if (_Canon != null)
							{
								// not recovered: Unmanaged memory load: [v122 @ X0_v18 (System.__Canon)+10]
								object obj5 = Enum.Parse(typeFromHandle, (string)0, ignoreCase: true);
								if (obj5 != null)
								{
									// not recovered: Unmanaged memory load: [3CE4FA0]
									object obj6 = 0;
									object obj7 = obj6;
									nint num2 = (nint)obj5;
									// not recovered: Unmanaged memory load: [v249 @ X8_v24 (Il2CppClass<System.Object>)+40]
									nint num3 = 0;
									// not recovered: Unmanaged memory load: [v107 @ X1_v11+40]
									if (num3 != 0)
									{
										goto IL_0466;
									}
									UIConsoleInputField serverIpVal = ServerIpVal;
									if ((object)ServerIpVal != null)
									{
										InputField inputField2 = serverIpVal.InputField;
										if ((object)serverIpVal.InputField != null)
										{
											string ip = default;
											bool flag = ValidateIp(ref ip);
											bool flag2 = !flag;
											object obj8 = !flag2;
											if (obj8 == null)
											{
												// not recovered: Unmanaged memory load: [3CE4FB0]
												object error2 = 0;
												LogError((string)error2);
											}
											UIConsoleInputField sessionIdVal = SessionIdVal;
											if ((object)SessionIdVal != null)
											{
												InputField inputField3 = sessionIdVal.InputField;
												if ((object)sessionIdVal.InputField != null && inputField3.m_Text != null)
												{
													string text2 = inputField3.m_Text.Trim();
													bool flag3 = string.IsNullOrWhiteSpace(text2);
													bool flag4 = !flag3;
													object obj9 = !flag4;
													object obj10 = ~obj9;
													string sessionId = ((obj10 != null) ? text2 : null);
													bool flag5 = CheckError();
													bool flag6 = !flag5;
													object obj11 = !flag6;
													if (obj11 == null)
													{
														if (MetricsManager == null)
														{
															goto IL_0458;
														}
														EOSMetricsManager metricsManager = MetricsManager;
														// not recovered: Unmanaged memory load: [v123 @ X0_v21 (System.Object)+10]
														metricsManager.BeginSession(text, UserControllerType.Unknown, inputField2.m_Text, sessionId);
													}
													UpdateButtons();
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
		goto IL_0458;
		IL_0466:
		throw new InvalidCastException();
		IL_0458:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0466;
	}

	[Token(Token = "0x60004D2")]
	[Address(RVA = "0x1C4B624", Offset = "0x1C47624", Length = "0x28")]
	public void EndSessionOnClick()
	{
		MetricsManager.EndSession();
		UpdateButtons();
	}

	[Token(Token = "0x60004D3")]
	[Address(RVA = "0x1C4B64C", Offset = "0x1C4764C", Length = "0x4")]
	protected override void HideInternal()
	{
		UpdateButtons();
	}

	[Token(Token = "0x60004D4")]
	[Address(RVA = "0x1C4B650", Offset = "0x1C47650", Length = "0x23C")]
	protected override void ShowInternal()
	{
		Initialize();
		EOSUserInfoManager userInfoManager = UserInfoManager;
		// not recovered: Unmanaged memory load: [v49 @ X8_v3 (PlayEveryWare.EpicOnlineServices.Samples.EOSUserInfoManager)+20]
		Utf8String utf8String = (Utf8String)0;
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj = 0;
		InputField inputField;
		InputField inputField2;
		if (userInfoManager.LocalUserInfo != (UserInfoData)(object)0 && ((EpicAccountId)userInfoManager.LocalUserInfo).IsValid())
		{
			UIConsoleInputField displayNameVal = DisplayNameVal;
			string text = utf8String;
			displayNameVal.InputField.text = text;
			UIConsoleInputField displayNameVal2 = DisplayNameVal;
			inputField = displayNameVal2.InputField;
			EOSUserInfoManager.OnUserInfoQueryIdCallback onUserInfoQueryIdCallback = null;
		}
		else
		{
			UIConsoleInputField displayNameVal3 = DisplayNameVal;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v168 @ X8_v12+98]
			object text2 = 0;
			displayNameVal3.InputField.text = (string)text2;
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v203 @ X0_v22+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v205 @ X8_v18+8]
			bool flag = (nint)0 == 0;
			EOSUserInfoManager.OnUserInfoQueryIdCallback onUserInfoQueryIdCallback = null;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [v205 @ X8_v18+8]
				bool flag2 = ((EpicAccountId)0).IsValid();
				bool flag3 = !flag2;
				onUserInfoQueryIdCallback = null;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CE3AF0]
					object obj6 = 0;
					object obj7 = default;
					EOSUserInfoManager.OnUserInfoQueryIdCallback onUserInfoQueryIdCallback2 = new EOSUserInfoManager.OnUserInfoQueryIdCallback(this, (IntPtr)obj7);
					// not recovered: Unmanaged memory load: [3CE4FB8]
					obj7 = 0;
					EOSUserInfoManager userInfoManager2 = UserInfoManager;
					// not recovered: Unmanaged memory load: [v205 @ X8_v18+8]
					userInfoManager2.QueryUserInfoById((EpicAccountId)0, onUserInfoQueryIdCallback2);
					onUserInfoQueryIdCallback = onUserInfoQueryIdCallback2;
				}
			}
			UIConsoleInputField displayNameVal4 = DisplayNameVal;
			inputField = displayNameVal4.InputField;
			bool flag4 = userInfoManager.LocalUserInfo == (UserInfoData)(object)0;
			inputField2 = displayNameVal4.InputField;
			if (flag4)
			{
				goto IL_0261;
			}
		}
		bool flag5 = ((EpicAccountId)userInfoManager.LocalUserInfo).IsValid();
		bool flag6 = !flag5;
		inputField2 = inputField;
		if (flag6)
		{
			goto IL_0261;
		}
		nint num = (nint)utf8String;
		// not recovered: Indirect call: [v242 @ X8_v10 (Il2CppClass<Epic.OnlineServices.Utf8String>)+160] (should have been resolved before IL gen)
		inputField2 = inputField;
		string text4 = default;
		string text3 = text4;
		goto IL_0286;
		IL_0261:
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [v236 @ X8_v7+98]
		object obj9 = 0;
		text3 = (string)obj9;
		goto IL_0286;
		IL_0286:
		inputField2.text = text3;
		UpdateButtons();
	}

	[Token(Token = "0x60004D5")]
	[Address(RVA = "0x1C4B88C", Offset = "0x1C4788C", Length = "0xE4")]
	private void OnLocalUserQueryFinished(EpicAccountId UserId, Result QueryResult)
	{
		bool flag = QueryResult == Result.Success;
		object obj = !flag;
		if (obj != null)
		{
			return;
		}
		UIConsoleInputField displayNameVal = DisplayNameVal;
		InputField inputField = displayNameVal.InputField;
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v104 @ X9_v5+98]
		object obj4 = 0;
		if (inputField.m_Text == (string)obj4)
		{
			EOSUserInfoManager userInfoManager = UserInfoManager;
			if (userInfoManager.LocalUserInfo != (UserInfoData)(object)0 && ((EpicAccountId)userInfoManager.LocalUserInfo).IsValid())
			{
				UIConsoleInputField displayNameVal2 = DisplayNameVal;
				// not recovered: Unmanaged memory load: [v59 @ X8_v7 (PlayEveryWare.EpicOnlineServices.Samples.EOSUserInfoManager)+20]
				string text = (Utf8String)0;
				displayNameVal2.InputField.text = text;
			}
		}
	}

	[Token(Token = "0x60004D6")]
	[Address(RVA = "0x1C4B970", Offset = "0x1C47970", Length = "0xD0")]
	public UIMetricsMenu()
	{
		// not recovered: Unmanaged memory load: [3CE10C8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE4FC0]
		object pattern = 0;
		// not recovered: Unmanaged memory load: [3CE4FC8]
		object pattern2 = 0;
		Regex regex = new Regex((string)pattern);
		object obj2 = this + 112;
		obj2 = regex;
		// not recovered: Method not found @1833880
		Regex regex2 = new Regex((string)pattern2);
		object obj3 = this + 120;
		obj3 = regex2;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
