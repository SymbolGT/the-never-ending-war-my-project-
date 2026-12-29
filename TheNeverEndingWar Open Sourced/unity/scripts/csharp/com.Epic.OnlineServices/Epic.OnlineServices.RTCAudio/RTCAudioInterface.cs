using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200027D")]
public sealed class RTCAudioInterface : Handle
{
	[Token(Token = "0x400072B")]
	public const int ADDNOTIFYAUDIOBEFORERENDER_API_LATEST = 1;

	[Token(Token = "0x400072C")]
	public const int ADDNOTIFYAUDIOBEFORESEND_API_LATEST = 1;

	[Token(Token = "0x400072D")]
	public const int ADDNOTIFYAUDIODEVICESCHANGED_API_LATEST = 1;

	[Token(Token = "0x400072E")]
	public const int ADDNOTIFYAUDIOINPUTSTATE_API_LATEST = 1;

	[Token(Token = "0x400072F")]
	public const int ADDNOTIFYAUDIOOUTPUTSTATE_API_LATEST = 1;

	[Token(Token = "0x4000730")]
	public const int ADDNOTIFYPARTICIPANTUPDATED_API_LATEST = 1;

	[Token(Token = "0x4000731")]
	public const int AUDIOBUFFER_API_LATEST = 1;

	[Token(Token = "0x4000732")]
	public const int AUDIOINPUTDEVICEINFO_API_LATEST = 1;

	[Token(Token = "0x4000733")]
	public const int AUDIOOUTPUTDEVICEINFO_API_LATEST = 1;

	[Token(Token = "0x4000734")]
	public const int COPYINPUTDEVICEINFORMATIONBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000735")]
	public const int COPYOUTPUTDEVICEINFORMATIONBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000736")]
	public const int GETAUDIOINPUTDEVICEBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000737")]
	public const int GETAUDIOINPUTDEVICESCOUNT_API_LATEST = 1;

	[Token(Token = "0x4000738")]
	public const int GETAUDIOOUTPUTDEVICEBYINDEX_API_LATEST = 1;

	[Token(Token = "0x4000739")]
	public const int GETAUDIOOUTPUTDEVICESCOUNT_API_LATEST = 1;

	[Token(Token = "0x400073A")]
	public const int GETINPUTDEVICESCOUNT_API_LATEST = 1;

	[Token(Token = "0x400073B")]
	public const int GETOUTPUTDEVICESCOUNT_API_LATEST = 1;

	[Token(Token = "0x400073C")]
	public const int INPUTDEVICEINFORMATION_API_LATEST = 1;

	[Token(Token = "0x400073D")]
	public const int OUTPUTDEVICEINFORMATION_API_LATEST = 1;

	[Token(Token = "0x400073E")]
	public const int QUERYINPUTDEVICESINFORMATION_API_LATEST = 1;

	[Token(Token = "0x400073F")]
	public const int QUERYOUTPUTDEVICESINFORMATION_API_LATEST = 1;

	[Token(Token = "0x4000740")]
	public const int REGISTERPLATFORMAUDIOUSER_API_LATEST = 1;

	[Token(Token = "0x4000741")]
	public const int REGISTERPLATFORMUSER_API_LATEST = 1;

	[Token(Token = "0x4000742")]
	public const int SENDAUDIO_API_LATEST = 1;

	[Token(Token = "0x4000743")]
	public const int SETAUDIOINPUTSETTINGS_API_LATEST = 1;

	[Token(Token = "0x4000744")]
	public const int SETAUDIOOUTPUTSETTINGS_API_LATEST = 1;

	[Token(Token = "0x4000745")]
	public const int SETINPUTDEVICESETTINGS_API_LATEST = 1;

	[Token(Token = "0x4000746")]
	public const int SETOUTPUTDEVICESETTINGS_API_LATEST = 1;

	[Token(Token = "0x4000747")]
	public const int UNREGISTERPLATFORMAUDIOUSER_API_LATEST = 1;

	[Token(Token = "0x4000748")]
	public const int UNREGISTERPLATFORMUSER_API_LATEST = 1;

	[Token(Token = "0x4000749")]
	public const int UPDATEPARTICIPANTVOLUME_API_LATEST = 1;

	[Token(Token = "0x400074A")]
	public const int UPDATERECEIVINGVOLUME_API_LATEST = 1;

	[Token(Token = "0x400074B")]
	public const int UPDATERECEIVING_API_LATEST = 1;

	[Token(Token = "0x400074C")]
	public const int UPDATESENDINGVOLUME_API_LATEST = 1;

	[Token(Token = "0x400074D")]
	public const int UPDATESENDING_API_LATEST = 1;

	[Token(Token = "0x6000BD6")]
	[Address(RVA = "0x1B6B978", Offset = "0x1B67978", Length = "0x8")]
	public RTCAudioInterface()
	{
	}

	[Token(Token = "0x6000BD7")]
	[Address(RVA = "0x1B6B980", Offset = "0x1B67980", Length = "0x8")]
	public RTCAudioInterface(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6000BD8")]
	[Address(RVA = "0x1B6B988", Offset = "0x1B67988", Length = "0x198")]
	public ulong AddNotifyAudioBeforeRender(ref AddNotifyAudioBeforeRenderOptions options, object clientData, OnAudioBeforeRenderCallback completionDelegate)
	{
		return 0uL;
	}

	[Token(Token = "0x6000BD9")]
	[Address(RVA = "0x1B6BB20", Offset = "0x1B67B20", Length = "0x19C")]
	public ulong AddNotifyAudioBeforeSend(ref AddNotifyAudioBeforeSendOptions options, object clientData, OnAudioBeforeSendCallback completionDelegate)
	{
		return 0uL;
	}

	[Token(Token = "0x6000BDA")]
	[Address(RVA = "0x1B6BCBC", Offset = "0x1B67CBC", Length = "0x188")]
	public ulong AddNotifyAudioDevicesChanged(ref AddNotifyAudioDevicesChangedOptions options, object clientData, OnAudioDevicesChangedCallback completionDelegate)
	{
		return 0uL;
	}

	[Token(Token = "0x6000BDB")]
	[Address(RVA = "0x1B6BE44", Offset = "0x1B67E44", Length = "0x19C")]
	public ulong AddNotifyAudioInputState(ref AddNotifyAudioInputStateOptions options, object clientData, OnAudioInputStateCallback completionDelegate)
	{
		return 0uL;
	}

	[Token(Token = "0x6000BDC")]
	[Address(RVA = "0x1B6BFE0", Offset = "0x1B67FE0", Length = "0x19C")]
	public ulong AddNotifyAudioOutputState(ref AddNotifyAudioOutputStateOptions options, object clientData, OnAudioOutputStateCallback completionDelegate)
	{
		return 0uL;
	}

	[Token(Token = "0x6000BDD")]
	[Address(RVA = "0x1B6C17C", Offset = "0x1B6817C", Length = "0x19C")]
	public ulong AddNotifyParticipantUpdated(ref AddNotifyParticipantUpdatedOptions options, object clientData, OnParticipantUpdatedCallback completionDelegate)
	{
		return 0uL;
	}

	[Token(Token = "0x6000BDE")]
	[Address(RVA = "0x1B6C318", Offset = "0x1B68318", Length = "0xE4")]
	public Result CopyInputDeviceInformationByIndex(ref CopyInputDeviceInformationByIndexOptions options, out InputDeviceInformation? outInputDeviceInformation)
	{
		outInputDeviceInformation = null;
		return Result.Success;
	}

	[Token(Token = "0x6000BDF")]
	[Address(RVA = "0x1B6C3FC", Offset = "0x1B683FC", Length = "0xE4")]
	public Result CopyOutputDeviceInformationByIndex(ref CopyOutputDeviceInformationByIndexOptions options, out OutputDeviceInformation? outOutputDeviceInformation)
	{
		outOutputDeviceInformation = null;
		return Result.Success;
	}

	[Token(Token = "0x6000BE0")]
	[Address(RVA = "0x1B6C4E0", Offset = "0x1B684E0", Length = "0xD8")]
	public AudioInputDeviceInfo? GetAudioInputDeviceByIndex(ref GetAudioInputDeviceByIndexOptions options)
	{
		return null;
	}

	[Token(Token = "0x6000BE1")]
	[Address(RVA = "0x1B6C5B8", Offset = "0x1B685B8", Length = "0x88")]
	public uint GetAudioInputDevicesCount(ref GetAudioInputDevicesCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x6000BE2")]
	[Address(RVA = "0x1B6C640", Offset = "0x1B68640", Length = "0xD8")]
	public AudioOutputDeviceInfo? GetAudioOutputDeviceByIndex(ref GetAudioOutputDeviceByIndexOptions options)
	{
		return null;
	}

	[Token(Token = "0x6000BE3")]
	[Address(RVA = "0x1B6C718", Offset = "0x1B68718", Length = "0x88")]
	public uint GetAudioOutputDevicesCount(ref GetAudioOutputDevicesCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x6000BE4")]
	[Address(RVA = "0x1B6C7A0", Offset = "0x1B687A0", Length = "0x88")]
	public uint GetInputDevicesCount(ref GetInputDevicesCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x6000BE5")]
	[Address(RVA = "0x1B6C828", Offset = "0x1B68828", Length = "0x88")]
	public uint GetOutputDevicesCount(ref GetOutputDevicesCountOptions options)
	{
		return 0u;
	}

	[Token(Token = "0x6000BE6")]
	[Address(RVA = "0x1B6C8B0", Offset = "0x1B688B0", Length = "0x170")]
	public void QueryInputDevicesInformation(ref QueryInputDevicesInformationOptions options, object clientData, OnQueryInputDevicesInformationCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000BE7")]
	[Address(RVA = "0x1B6CA20", Offset = "0x1B68A20", Length = "0x170")]
	public void QueryOutputDevicesInformation(ref QueryOutputDevicesInformationOptions options, object clientData, OnQueryOutputDevicesInformationCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000BE8")]
	[Address(RVA = "0x1B6CB90", Offset = "0x1B68B90", Length = "0x9C")]
	public Result RegisterPlatformAudioUser(ref RegisterPlatformAudioUserOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6000BE9")]
	[Address(RVA = "0x1B6CCA8", Offset = "0x1B68CA8", Length = "0x17C")]
	public void RegisterPlatformUser(ref RegisterPlatformUserOptions options, object clientData, OnRegisterPlatformUserCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000BEA")]
	[Address(RVA = "0x1B6CEA0", Offset = "0x1B68EA0", Length = "0x74")]
	public void RemoveNotifyAudioBeforeRender(ulong notificationId)
	{
	}

	[Token(Token = "0x6000BEB")]
	[Address(RVA = "0x1B6CF14", Offset = "0x1B68F14", Length = "0x74")]
	public void RemoveNotifyAudioBeforeSend(ulong notificationId)
	{
	}

	[Token(Token = "0x6000BEC")]
	[Address(RVA = "0x1B6CF88", Offset = "0x1B68F88", Length = "0x74")]
	public void RemoveNotifyAudioDevicesChanged(ulong notificationId)
	{
	}

	[Token(Token = "0x6000BED")]
	[Address(RVA = "0x1B6CFFC", Offset = "0x1B68FFC", Length = "0x74")]
	public void RemoveNotifyAudioInputState(ulong notificationId)
	{
	}

	[Token(Token = "0x6000BEE")]
	[Address(RVA = "0x1B6D070", Offset = "0x1B69070", Length = "0x74")]
	public void RemoveNotifyAudioOutputState(ulong notificationId)
	{
	}

	[Token(Token = "0x6000BEF")]
	[Address(RVA = "0x1B6D0E4", Offset = "0x1B690E4", Length = "0x74")]
	public void RemoveNotifyParticipantUpdated(ulong notificationId)
	{
	}

	[Token(Token = "0x6000BF0")]
	[Address(RVA = "0x1B6D158", Offset = "0x1B69158", Length = "0xA4")]
	public Result SendAudio(ref SendAudioOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6000BF1")]
	[Address(RVA = "0x1B6D1FC", Offset = "0x1B691FC", Length = "0xA4")]
	public Result SetAudioInputSettings(ref SetAudioInputSettingsOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6000BF2")]
	[Address(RVA = "0x1B6D2A0", Offset = "0x1B692A0", Length = "0xA4")]
	public Result SetAudioOutputSettings(ref SetAudioOutputSettingsOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6000BF3")]
	[Address(RVA = "0x1B6D344", Offset = "0x1B69344", Length = "0x184")]
	public void SetInputDeviceSettings(ref SetInputDeviceSettingsOptions options, object clientData, OnSetInputDeviceSettingsCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000BF4")]
	[Address(RVA = "0x1B6D4C8", Offset = "0x1B694C8", Length = "0x188")]
	public void SetOutputDeviceSettings(ref SetOutputDeviceSettingsOptions options, object clientData, OnSetOutputDeviceSettingsCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000BF5")]
	[Address(RVA = "0x1B6D650", Offset = "0x1B69650", Length = "0xA0")]
	public Result UnregisterPlatformAudioUser(ref UnregisterPlatformAudioUserOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6000BF6")]
	[Address(RVA = "0x1B6D6F0", Offset = "0x1B696F0", Length = "0x180")]
	public void UnregisterPlatformUser(ref UnregisterPlatformUserOptions options, object clientData, OnUnregisterPlatformUserCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000BF7")]
	[Address(RVA = "0x1B6D870", Offset = "0x1B69870", Length = "0x188")]
	public void UpdateParticipantVolume(ref UpdateParticipantVolumeOptions options, object clientData, OnUpdateParticipantVolumeCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000BF8")]
	[Address(RVA = "0x1B6D9F8", Offset = "0x1B699F8", Length = "0x188")]
	public void UpdateReceiving(ref UpdateReceivingOptions options, object clientData, OnUpdateReceivingCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000BF9")]
	[Address(RVA = "0x1B6DB80", Offset = "0x1B69B80", Length = "0x184")]
	public void UpdateReceivingVolume(ref UpdateReceivingVolumeOptions options, object clientData, OnUpdateReceivingVolumeCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000BFA")]
	[Address(RVA = "0x1B6DD04", Offset = "0x1B69D04", Length = "0x184")]
	public void UpdateSending(ref UpdateSendingOptions options, object clientData, OnUpdateSendingCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000BFB")]
	[Address(RVA = "0x1B6DE88", Offset = "0x1B69E88", Length = "0x184")]
	public void UpdateSendingVolume(ref UpdateSendingVolumeOptions options, object clientData, OnUpdateSendingVolumeCallback completionDelegate)
	{
	}
}
