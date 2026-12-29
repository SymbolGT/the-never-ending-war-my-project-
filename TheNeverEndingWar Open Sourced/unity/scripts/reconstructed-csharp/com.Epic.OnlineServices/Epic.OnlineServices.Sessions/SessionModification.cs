using System;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000190")]
public sealed class SessionModification : Handle
{
	[Token(Token = "0x6000881")]
	[Address(RVA = "0x1B5C380", Offset = "0x1B58380", Length = "0x8")]
	public SessionModification()
	{
	}

	[Token(Token = "0x6000882")]
	[Address(RVA = "0x1B5C388", Offset = "0x1B58388", Length = "0x8")]
	public SessionModification(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x6000883")]
	[Address(RVA = "0x1B5C390", Offset = "0x1B58390", Length = "0xA0")]
	public Result AddAttribute(ref SessionModificationAddAttributeOptions options)
	{
		SessionModificationAddAttributeOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_SessionModification_AddAttribute(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000884")]
	[Address(RVA = "0x1B5C4F0", Offset = "0x1B584F0", Length = "0x18")]
	public void Release()
	{
		Bindings.EOS_SessionModification_Release(base.InnerHandle__BackingField);
	}

	[Token(Token = "0x6000885")]
	[Address(RVA = "0x1B5C508", Offset = "0x1B58508", Length = "0x9C")]
	public Result RemoveAttribute(ref SessionModificationRemoveAttributeOptions options)
	{
		SessionModificationRemoveAttributeOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_SessionModification_RemoveAttribute(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000886")]
	[Address(RVA = "0x1B5C620", Offset = "0x1B58620", Length = "0xA0")]
	public Result SetAllowedPlatformIds(ref SessionModificationSetAllowedPlatformIdsOptions options)
	{
		SessionModificationSetAllowedPlatformIdsOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_SessionModification_SetAllowedPlatformIds(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000887")]
	[Address(RVA = "0x1B5C758", Offset = "0x1B58758", Length = "0x9C")]
	public Result SetBucketId(ref SessionModificationSetBucketIdOptions options)
	{
		SessionModificationSetBucketIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_SessionModification_SetBucketId(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000888")]
	[Address(RVA = "0x1B5C870", Offset = "0x1B58870", Length = "0x9C")]
	public Result SetHostAddress(ref SessionModificationSetHostAddressOptions options)
	{
		SessionModificationSetHostAddressOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_SessionModification_SetHostAddress(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000889")]
	[Address(RVA = "0x1B5C988", Offset = "0x1B58988", Length = "0x9C")]
	public Result SetInvitesAllowed(ref SessionModificationSetInvitesAllowedOptions options)
	{
		SessionModificationSetInvitesAllowedOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_SessionModification_SetInvitesAllowed(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600088A")]
	[Address(RVA = "0x1B5CA9C", Offset = "0x1B58A9C", Length = "0x9C")]
	public Result SetJoinInProgressAllowed(ref SessionModificationSetJoinInProgressAllowedOptions options)
	{
		SessionModificationSetJoinInProgressAllowedOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_SessionModification_SetJoinInProgressAllowed(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600088B")]
	[Address(RVA = "0x1B5CBB0", Offset = "0x1B58BB0", Length = "0x9C")]
	public Result SetMaxPlayers(ref SessionModificationSetMaxPlayersOptions options)
	{
		if ((object)this != null)
		{
			SessionModificationSetMaxPlayersOptionsInternal options2 = default;
			Result result = Bindings.EOS_SessionModification_SetMaxPlayers(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600088C")]
	[Address(RVA = "0x1B5CC60", Offset = "0x1B58C60", Length = "0x9C")]
	public Result SetPermissionLevel(ref SessionModificationSetPermissionLevelOptions options)
	{
		if ((object)this != null)
		{
			SessionModificationSetPermissionLevelOptionsInternal options2 = default;
			Result result = Bindings.EOS_SessionModification_SetPermissionLevel(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}
}
