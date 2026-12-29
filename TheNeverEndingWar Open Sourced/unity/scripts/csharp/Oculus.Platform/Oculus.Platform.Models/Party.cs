using Cpp2ILInjected;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000148")]
public class Party
{
	[JsonProperty("id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x17000105")]
	[field: Token(Token = "0x40003D4")]
	[field: FieldOffset(Offset = "0x10")]
	public ulong ID
	{
		[Token(Token = "0x60005F8")]
		[Address(RVA = "0x2F96D7C", Offset = "0x2F92D7C", Length = "0x8")]
		get;
		[Token(Token = "0x60005F9")]
		[Address(RVA = "0x2F96D84", Offset = "0x2F92D84", Length = "0x8")]
		set;
	}

	[JsonProperty("invited_users")]
	[Preserve]
	[Token(Token = "0x17000106")]
	[field: Token(Token = "0x40003D5")]
	[field: FieldOffset(Offset = "0x18")]
	public UserList InvitedUsersOptional
	{
		[Token(Token = "0x60005FA")]
		[Address(RVA = "0x2F96D8C", Offset = "0x2F92D8C", Length = "0x8")]
		get;
		[Token(Token = "0x60005FB")]
		[Address(RVA = "0x2F96D94", Offset = "0x2F92D94", Length = "0x8")]
		set;
	}

	[JsonProperty("leader")]
	[Preserve]
	[Token(Token = "0x17000107")]
	[field: Token(Token = "0x40003D6")]
	[field: FieldOffset(Offset = "0x20")]
	public User LeaderOptional
	{
		[Token(Token = "0x60005FC")]
		[Address(RVA = "0x2F96D9C", Offset = "0x2F92D9C", Length = "0x8")]
		get;
		[Token(Token = "0x60005FD")]
		[Address(RVA = "0x2F96DA4", Offset = "0x2F92DA4", Length = "0x8")]
		set;
	}

	[JsonProperty("users")]
	[Preserve]
	[Token(Token = "0x17000108")]
	[field: Token(Token = "0x40003D7")]
	[field: FieldOffset(Offset = "0x28")]
	public UserList UsersOptional
	{
		[Token(Token = "0x60005FE")]
		[Address(RVA = "0x2F96DAC", Offset = "0x2F92DAC", Length = "0x8")]
		get;
		[Token(Token = "0x60005FF")]
		[Address(RVA = "0x2F96DB4", Offset = "0x2F92DB4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000600")]
	[Address(RVA = "0x2F96DBC", Offset = "0x2F92DBC", Length = "0x5C")]
	public string ToJson()
	{
		return null;
	}

	[Token(Token = "0x6000601")]
	[Address(RVA = "0x2F96E18", Offset = "0x2F92E18", Length = "0x8")]
	public Party()
	{
	}
}
