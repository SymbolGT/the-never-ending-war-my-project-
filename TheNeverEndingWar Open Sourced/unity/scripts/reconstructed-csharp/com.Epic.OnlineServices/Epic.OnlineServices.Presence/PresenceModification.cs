using System;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000333")]
public sealed class PresenceModification : Handle
{
	[Token(Token = "0x6000EE2")]
	[Address(RVA = "0x1B79508", Offset = "0x1B75508", Length = "0x8")]
	public PresenceModification()
	{
	}

	[Token(Token = "0x6000EE3")]
	[Address(RVA = "0x1B79510", Offset = "0x1B75510", Length = "0x8")]
	public PresenceModification(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x6000EE4")]
	[Address(RVA = "0x1B79518", Offset = "0x1B75518", Length = "0x9C")]
	public Result DeleteData(ref PresenceModificationDeleteDataOptions options)
	{
		PresenceModificationDeleteDataOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_PresenceModification_DeleteData(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000EE5")]
	[Address(RVA = "0x1B7964C", Offset = "0x1B7564C", Length = "0x18")]
	public void Release()
	{
		Bindings.EOS_PresenceModification_Release(base.InnerHandle__BackingField);
	}

	[Token(Token = "0x6000EE6")]
	[Address(RVA = "0x1B79664", Offset = "0x1B75664", Length = "0x9C")]
	public Result SetData(ref PresenceModificationSetDataOptions options)
	{
		PresenceModificationSetDataOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_PresenceModification_SetData(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000EE7")]
	[Address(RVA = "0x1B79798", Offset = "0x1B75798", Length = "0x9C")]
	public Result SetJoinInfo(ref PresenceModificationSetJoinInfoOptions options)
	{
		PresenceModificationSetJoinInfoOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_PresenceModification_SetJoinInfo(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000EE8")]
	[Address(RVA = "0x1B798B0", Offset = "0x1B758B0", Length = "0x9C")]
	public Result SetRawRichText(ref PresenceModificationSetRawRichTextOptions options)
	{
		PresenceModificationSetRawRichTextOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_PresenceModification_SetRawRichText(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000EE9")]
	[Address(RVA = "0x1B799C8", Offset = "0x1B759C8", Length = "0x9C")]
	public Result SetStatus(ref PresenceModificationSetStatusOptions options)
	{
		if ((object)this != null)
		{
			PresenceModificationSetStatusOptionsInternal options2 = default;
			Result result = Bindings.EOS_PresenceModification_SetStatus(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000EEA")]
	[Address(RVA = "0x1B79A78", Offset = "0x1B75A78", Length = "0xA0")]
	public Result SetTemplateData(ref PresenceModificationSetTemplateDataOptions options)
	{
		PresenceModificationSetTemplateDataOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_PresenceModification_SetTemplateData(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000EEB")]
	[Address(RVA = "0x1B79BE8", Offset = "0x1B75BE8", Length = "0x9C")]
	public Result SetTemplateId(ref PresenceModificationSetTemplateIdOptions options)
	{
		PresenceModificationSetTemplateIdOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_PresenceModification_SetTemplateId(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}
}
