using System;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000452")]
public sealed class LobbyModification : Handle
{
	[Token(Token = "0x600134F")]
	[Address(RVA = "0x1B8CC34", Offset = "0x1B88C34", Length = "0x8")]
	public LobbyModification()
	{
	}

	[Token(Token = "0x6001350")]
	[Address(RVA = "0x1B8CC3C", Offset = "0x1B88C3C", Length = "0x8")]
	public LobbyModification(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x6001351")]
	[Address(RVA = "0x1B8CC44", Offset = "0x1B88C44", Length = "0xA0")]
	public Result AddAttribute(ref LobbyModificationAddAttributeOptions options)
	{
		LobbyModificationAddAttributeOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_LobbyModification_AddAttribute(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001352")]
	[Address(RVA = "0x1B8CDA4", Offset = "0x1B88DA4", Length = "0xA0")]
	public Result AddMemberAttribute(ref LobbyModificationAddMemberAttributeOptions options)
	{
		LobbyModificationAddMemberAttributeOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_LobbyModification_AddMemberAttribute(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001353")]
	[Address(RVA = "0x1B8CF04", Offset = "0x1B88F04", Length = "0x18")]
	public void Release()
	{
		Bindings.EOS_LobbyModification_Release(base.InnerHandle__BackingField);
	}

	[Token(Token = "0x6001354")]
	[Address(RVA = "0x1B8CF1C", Offset = "0x1B88F1C", Length = "0x9C")]
	public Result RemoveAttribute(ref LobbyModificationRemoveAttributeOptions options)
	{
		LobbyModificationRemoveAttributeOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_LobbyModification_RemoveAttribute(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001355")]
	[Address(RVA = "0x1B8D034", Offset = "0x1B89034", Length = "0x9C")]
	public Result RemoveMemberAttribute(ref LobbyModificationRemoveMemberAttributeOptions options)
	{
		LobbyModificationRemoveMemberAttributeOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_LobbyModification_RemoveMemberAttribute(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001356")]
	[Address(RVA = "0x1B8D14C", Offset = "0x1B8914C", Length = "0xA0")]
	public Result SetAllowedPlatformIds(ref LobbyModificationSetAllowedPlatformIdsOptions options)
	{
		LobbyModificationSetAllowedPlatformIdsOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_LobbyModification_SetAllowedPlatformIds(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001357")]
	[Address(RVA = "0x1B8D284", Offset = "0x1B89284", Length = "0x9C")]
	public Result SetBucketId(ref LobbyModificationSetBucketIdOptions options)
	{
		LobbyModificationSetBucketIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_LobbyModification_SetBucketId(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001358")]
	[Address(RVA = "0x1B8D39C", Offset = "0x1B8939C", Length = "0x9C")]
	public Result SetInvitesAllowed(ref LobbyModificationSetInvitesAllowedOptions options)
	{
		LobbyModificationSetInvitesAllowedOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_LobbyModification_SetInvitesAllowed(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001359")]
	[Address(RVA = "0x1B8D4B0", Offset = "0x1B894B0", Length = "0x9C")]
	public Result SetMaxMembers(ref LobbyModificationSetMaxMembersOptions options)
	{
		if ((object)this != null)
		{
			LobbyModificationSetMaxMembersOptionsInternal options2 = default;
			Result result = Bindings.EOS_LobbyModification_SetMaxMembers(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600135A")]
	[Address(RVA = "0x1B8D560", Offset = "0x1B89560", Length = "0x9C")]
	public Result SetPermissionLevel(ref LobbyModificationSetPermissionLevelOptions options)
	{
		if ((object)this != null)
		{
			LobbyModificationSetPermissionLevelOptionsInternal options2 = default;
			Result result = Bindings.EOS_LobbyModification_SetPermissionLevel(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}
}
