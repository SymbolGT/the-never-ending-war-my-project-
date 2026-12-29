using System;
using Cpp2ILInjected;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x20000E2")]
public class UserOptions
{
	[JsonProperty("max_users")]
	[Preserve]
	[Token(Token = "0x4000295")]
	[FieldOffset(Offset = "0x10")]
	public uint MaxUsers;

	[JsonProperty("service_providers")]
	[JsonConverter(typeof(EnumArrayDescriptionConverter<ServiceProvider>))]
	[Preserve]
	[Token(Token = "0x4000296")]
	[FieldOffset(Offset = "0x18")]
	public ServiceProvider[] ServiceProviders;

	[JsonProperty("time_window")]
	[JsonConverter(typeof(EnumDescriptionConverter<TimeWindow>))]
	[Preserve]
	[Token(Token = "0x4000297")]
	[FieldOffset(Offset = "0x20")]
	public TimeWindow TimeWindow;

	[Token(Token = "0x600031D")]
	[Address(RVA = "0x2F8AA40", Offset = "0x2F86A40", Length = "0x5C")]
	public string ToJson()
	{
		return null;
	}

	[Preserve]
	[Token(Token = "0x600031E")]
	[Address(RVA = "0x2F8AA9C", Offset = "0x2F86A9C", Length = "0x8")]
	public UserOptions()
	{
	}

	[Preserve]
	[Token(Token = "0x600031F")]
	[Address(RVA = "0x2F8AAA4", Offset = "0x2F86AA4", Length = "0x8")]
	public void SetMaxUsers(uint value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000320")]
	[Address(RVA = "0x2F8AAAC", Offset = "0x2F86AAC", Length = "0x8")]
	public void SetServiceProviders(ServiceProvider[] value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000321")]
	[Address(RVA = "0x2F8AAB4", Offset = "0x2F86AB4", Length = "0x154")]
	public void AddServiceProvider(ServiceProvider value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000322")]
	[Address(RVA = "0x2F8AC08", Offset = "0x2F86C08", Length = "0xC")]
	public void ClearServiceProviders()
	{
	}

	[Preserve]
	[Token(Token = "0x6000323")]
	[Address(RVA = "0x2F8AC14", Offset = "0x2F86C14", Length = "0x8")]
	public void SetTimeWindow(TimeWindow value)
	{
	}

	[Token(Token = "0x6000324")]
	[Address(RVA = "0x2F8AC1C", Offset = "0x2F86C1C", Length = "0x14")]
	~UserOptions()
	{
	}
}
