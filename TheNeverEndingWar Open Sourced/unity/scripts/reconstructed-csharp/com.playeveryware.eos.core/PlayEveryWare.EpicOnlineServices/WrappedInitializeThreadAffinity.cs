using Epic.OnlineServices.Platform;
using PlayEveryWare.Common;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000068")]
public class WrappedInitializeThreadAffinity : Wrapped<InitializeThreadAffinity>
{
	[ConfigField("Network", ConfigFieldType.Ulong, "Any thread related to network management that is not IO.", -1, null)]
	[Token(Token = "0x17000027")]
	public ulong NetworkWork
	{
		[Token(Token = "0x6000206")]
		[Address(RVA = "0x1BE7714", Offset = "0x1BE3714", Length = "0x8")]
		get
		{
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.WrappedInitializeThreadAffinity)+10]
			return 0uL;
		}
		[Token(Token = "0x6000207")]
		[Address(RVA = "0x1BD98A0", Offset = "0x1BD58A0", Length = "0x8")]
		set
		{
		}
	}

	[ConfigField("Storage IO", ConfigFieldType.Ulong, "Any thread that will interact with a storage device.", -1, null)]
	[Token(Token = "0x17000028")]
	public ulong StorageIo
	{
		[Token(Token = "0x6000208")]
		[Address(RVA = "0x1BE771C", Offset = "0x1BE371C", Length = "0x8")]
		get
		{
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.WrappedInitializeThreadAffinity)+18]
			return 0uL;
		}
		[Token(Token = "0x6000209")]
		[Address(RVA = "0x1BD98A8", Offset = "0x1BD58A8", Length = "0x8")]
		set
		{
		}
	}

	[ConfigField("Web Socket IO", ConfigFieldType.Ulong, "Any thread that will generate web socket IO.", -1, null)]
	[Token(Token = "0x17000029")]
	public ulong WebSocketIo
	{
		[Token(Token = "0x600020A")]
		[Address(RVA = "0x1BE7724", Offset = "0x1BE3724", Length = "0x8")]
		get
		{
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.WrappedInitializeThreadAffinity)+20]
			return 0uL;
		}
		[Token(Token = "0x600020B")]
		[Address(RVA = "0x1BD98B0", Offset = "0x1BD58B0", Length = "0x8")]
		set
		{
		}
	}

	[ConfigField("P2P IO", ConfigFieldType.Ulong, "Any thread that will generate IO related to P2P traffic and management.", -1, null)]
	[Token(Token = "0x1700002A")]
	public ulong P2PIo
	{
		[Token(Token = "0x600020C")]
		[Address(RVA = "0x1BE772C", Offset = "0x1BE372C", Length = "0x8")]
		get
		{
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.WrappedInitializeThreadAffinity)+28]
			return 0uL;
		}
		[Token(Token = "0x600020D")]
		[Address(RVA = "0x1BD98B8", Offset = "0x1BD58B8", Length = "0x8")]
		set
		{
		}
	}

	[ConfigField("HTTP Request IO", ConfigFieldType.Ulong, "Any thread that will generate http request IO.", -1, null)]
	[Token(Token = "0x1700002B")]
	public ulong HttpRequestIo
	{
		[Token(Token = "0x600020E")]
		[Address(RVA = "0x1BE7734", Offset = "0x1BE3734", Length = "0x8")]
		get
		{
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.WrappedInitializeThreadAffinity)+30]
			return 0uL;
		}
		[Token(Token = "0x600020F")]
		[Address(RVA = "0x1BD98C0", Offset = "0x1BD58C0", Length = "0x8")]
		set
		{
		}
	}

	[ConfigField("RTC IO", ConfigFieldType.Ulong, "Any thread that will generate IO related to RTC traffic and management.", -1, null)]
	[Token(Token = "0x1700002C")]
	public ulong RTCIo
	{
		[Token(Token = "0x6000210")]
		[Address(RVA = "0x1BE773C", Offset = "0x1BE373C", Length = "0x8")]
		get
		{
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.WrappedInitializeThreadAffinity)+38]
			return 0uL;
		}
		[Token(Token = "0x6000211")]
		[Address(RVA = "0x1BD98C8", Offset = "0x1BD58C8", Length = "0x8")]
		set
		{
		}
	}

	[ConfigField("Embedded Overlay Main Thread", ConfigFieldType.Ulong, "Main thread of the external overlay.", -1, null)]
	[Token(Token = "0x1700002D")]
	public ulong EmbeddedOverlayMainThread
	{
		[Token(Token = "0x6000212")]
		[Address(RVA = "0x1BE7744", Offset = "0x1BE3744", Length = "0x8")]
		get
		{
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.WrappedInitializeThreadAffinity)+40]
			return 0uL;
		}
		[Token(Token = "0x6000213")]
		[Address(RVA = "0x1BE774C", Offset = "0x1BE374C", Length = "0x8")]
		set
		{
		}
	}

	[ConfigField("Embedded Overlay Worker Threads", ConfigFieldType.Ulong, "Worker threads of the external overlay.", -1, null)]
	[Token(Token = "0x1700002E")]
	public ulong EmbeddedOverlayWorkerThreads
	{
		[Token(Token = "0x6000214")]
		[Address(RVA = "0x1BE7754", Offset = "0x1BE3754", Length = "0x8")]
		get
		{
			// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.WrappedInitializeThreadAffinity)+48]
			return 0uL;
		}
		[Token(Token = "0x6000215")]
		[Address(RVA = "0x1BE775C", Offset = "0x1BE375C", Length = "0x8")]
		set
		{
		}
	}

	[Token(Token = "0x6000216")]
	[Address(RVA = "0x1BD9700", Offset = "0x1BD5700", Length = "0x8")]
	public WrappedInitializeThreadAffinity()
	{
		// not recovered: Method not found @24DCAD0
	}
}
