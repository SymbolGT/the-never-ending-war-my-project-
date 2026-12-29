using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000108")]
public class LaunchDetails
{
	[JsonProperty("deeplink_message")]
	[Preserve]
	[Token(Token = "0x17000046")]
	[field: Token(Token = "0x4000311")]
	[field: FieldOffset(Offset = "0x10")]
	public string DeeplinkMessage
	{
		[Token(Token = "0x6000405")]
		[Address(RVA = "0x2F94838", Offset = "0x2F90838", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000406")]
		[Address(RVA = "0x2F94840", Offset = "0x2F90840", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("destination_api_name")]
	[Preserve]
	[Token(Token = "0x17000047")]
	[field: Token(Token = "0x4000312")]
	[field: FieldOffset(Offset = "0x18")]
	public string DestinationApiName
	{
		[Token(Token = "0x6000407")]
		[Address(RVA = "0x2F94848", Offset = "0x2F90848", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000408")]
		[Address(RVA = "0x2F94850", Offset = "0x2F90850", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("launch_source")]
	[Preserve]
	[Token(Token = "0x17000048")]
	[field: Token(Token = "0x4000313")]
	[field: FieldOffset(Offset = "0x20")]
	public string LaunchSource
	{
		[Token(Token = "0x6000409")]
		[Address(RVA = "0x2F94858", Offset = "0x2F90858", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600040A")]
		[Address(RVA = "0x2F94860", Offset = "0x2F90860", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("type")]
	[JsonConverter(typeof(EnumDescriptionConverter<LaunchType>))]
	[Preserve]
	[Token(Token = "0x17000049")]
	[field: Token(Token = "0x4000314")]
	[field: FieldOffset(Offset = "0x28")]
	public LaunchType LaunchType
	{
		[Token(Token = "0x600040B")]
		[Address(RVA = "0x2F94868", Offset = "0x2F90868", Length = "0x8")]
		get;
		[Token(Token = "0x600040C")]
		[Address(RVA = "0x2F94870", Offset = "0x2F90870", Length = "0x8")]
		set;
	}

	[JsonProperty("lobby_session_id")]
	[Preserve]
	[Token(Token = "0x1700004A")]
	[field: Token(Token = "0x4000315")]
	[field: FieldOffset(Offset = "0x30")]
	public string LobbySessionID
	{
		[Token(Token = "0x600040D")]
		[Address(RVA = "0x2F94878", Offset = "0x2F90878", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600040E")]
		[Address(RVA = "0x2F94880", Offset = "0x2F90880", Length = "0x8")]
		set
		{
			object obj = this + 48;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("match_session_id")]
	[Preserve]
	[Token(Token = "0x1700004B")]
	[field: Token(Token = "0x4000316")]
	[field: FieldOffset(Offset = "0x38")]
	public string MatchSessionID
	{
		[Token(Token = "0x600040F")]
		[Address(RVA = "0x2F94888", Offset = "0x2F90888", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000410")]
		[Address(RVA = "0x2F94890", Offset = "0x2F90890", Length = "0x8")]
		set
		{
			object obj = this + 56;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("tracking_id")]
	[Preserve]
	[Token(Token = "0x1700004C")]
	[field: Token(Token = "0x4000317")]
	[field: FieldOffset(Offset = "0x40")]
	public string TrackingID
	{
		[Token(Token = "0x6000411")]
		[Address(RVA = "0x2F94898", Offset = "0x2F90898", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000412")]
		[Address(RVA = "0x2F948A0", Offset = "0x2F908A0", Length = "0x8")]
		set
		{
			object obj = this + 64;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("users")]
	[Preserve]
	[Token(Token = "0x1700004D")]
	[field: Token(Token = "0x4000318")]
	[field: FieldOffset(Offset = "0x48")]
	public UserList UsersOptional
	{
		[Token(Token = "0x6000413")]
		[Address(RVA = "0x2F948A8", Offset = "0x2F908A8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000414")]
		[Address(RVA = "0x2F948B0", Offset = "0x2F908B0", Length = "0x8")]
		set
		{
			object obj = this + 72;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000415")]
	[Address(RVA = "0x2F948B8", Offset = "0x2F908B8", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000416")]
	[Address(RVA = "0x2F94914", Offset = "0x2F90914", Length = "0x8")]
	public LaunchDetails()
	{
	}
}
