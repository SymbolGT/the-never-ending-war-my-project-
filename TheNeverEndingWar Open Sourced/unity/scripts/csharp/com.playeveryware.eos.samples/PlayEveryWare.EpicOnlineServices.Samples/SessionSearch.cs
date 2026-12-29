using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices.Sessions;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200003A")]
public class SessionSearch
{
	[Token(Token = "0x4000107")]
	[FieldOffset(Offset = "0x10")]
	public Epic.OnlineServices.Sessions.SessionSearch SearchHandle;

	[Token(Token = "0x4000108")]
	[FieldOffset(Offset = "0x18")]
	private Dictionary<Session, SessionDetails> SearchResults;

	[Token(Token = "0x17000007")]
	[field: Token(Token = "0x4000109")]
	[field: FieldOffset(Offset = "0x20")]
	public Action<SessionSearch> RunOnSearchResultReceived
	{
		[Token(Token = "0x600018B")]
		[Address(RVA = "0x1C104B4", Offset = "0x1C0C4B4", Length = "0x8")]
		get;
		[Token(Token = "0x600018C")]
		[Address(RVA = "0x1C104BC", Offset = "0x1C0C4BC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600018D")]
	[Address(RVA = "0x1C104C4", Offset = "0x1C0C4C4", Length = "0x90")]
	public SessionSearch()
	{
	}

	[Token(Token = "0x600018E")]
	[Address(RVA = "0x1C10554", Offset = "0x1C0C554", Length = "0x70")]
	public void Release()
	{
	}

	[Token(Token = "0x600018F")]
	[Address(RVA = "0x1C105C4", Offset = "0x1C0C5C4", Length = "0x40")]
	public void SetNewSearch(Epic.OnlineServices.Sessions.SessionSearch handle, Action<SessionSearch> actionToRunOnResultsReceived = null)
	{
	}

	[Token(Token = "0x6000190")]
	[Address(RVA = "0x1C10604", Offset = "0x1C0C604", Length = "0x8")]
	public Epic.OnlineServices.Sessions.SessionSearch GetSearchHandle()
	{
		return null;
	}

	[Token(Token = "0x6000191")]
	[Address(RVA = "0x1C1060C", Offset = "0x1C0C60C", Length = "0x8")]
	public Dictionary<Session, SessionDetails> GetResults()
	{
		return null;
	}

	[Token(Token = "0x6000192")]
	[Address(RVA = "0x1C10614", Offset = "0x1C0C614", Length = "0x178")]
	public bool TryGetSessionHandleById(string sessionId, out SessionDetails sessionHandle)
	{
		sessionHandle = null;
		return false;
	}

	[Token(Token = "0x6000193")]
	[Address(RVA = "0x1C1078C", Offset = "0x1C0C78C", Length = "0x4C")]
	public void OnSearchResultReceived(Dictionary<Session, SessionDetails> results)
	{
	}
}
