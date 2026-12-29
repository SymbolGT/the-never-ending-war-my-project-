using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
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
		[CompilerGenerated]
		[Token(Token = "0x600018C")]
		[Address(RVA = "0x1C104BC", Offset = "0x1C0C4BC", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600018D")]
	[Address(RVA = "0x1C104C4", Offset = "0x1C0C4C4", Length = "0x90")]
	public SessionSearch()
	{
		// not recovered: Unmanaged memory load: [3CE32E8]
		object obj = 0;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj2 = this + 24;
		obj2 = dictionary;
		// not recovered: Method not found @1833880
		base._002Ector();
		Release();
	}

	[Token(Token = "0x600018E")]
	[Address(RVA = "0x1C10554", Offset = "0x1C0C554", Length = "0x70")]
	public void Release()
	{
		// not recovered: Method not found @26BF84C
		object obj = this + 16;
		if ((Handle)obj != null)
		{
			((Epic.OnlineServices.Sessions.SessionSearch)obj).Release();
			obj = 0;
			// not recovered: Method not found @1833880
		}
		object obj2 = this + 32;
		obj2 = 0;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600018F")]
	[Address(RVA = "0x1C105C4", Offset = "0x1C0C5C4", Length = "0x40")]
	public void SetNewSearch(Epic.OnlineServices.Sessions.SessionSearch handle, Action<SessionSearch> actionToRunOnResultsReceived = null)
	{
		Release();
		object obj = this + 32;
		obj = actionToRunOnResultsReceived;
		// not recovered: Method not found @1833880
		object obj2 = this + 16;
		obj2 = handle;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000190")]
	[Address(RVA = "0x1C10604", Offset = "0x1C0C604", Length = "0x8")]
	public Epic.OnlineServices.Sessions.SessionSearch GetSearchHandle()
	{
		return SearchHandle;
	}

	[Token(Token = "0x6000191")]
	[Address(RVA = "0x1C1060C", Offset = "0x1C0C60C", Length = "0x8")]
	public Dictionary<Session, SessionDetails> GetResults()
	{
		return SearchResults;
	}

	[Token(Token = "0x6000192")]
	[Address(RVA = "0x1C10614", Offset = "0x1C0C614", Length = "0x178")]
	public unsafe bool TryGetSessionHandleById(string sessionId, out SessionDetails sessionHandle)
	{
		ref SessionDetails reference = ref *(SessionDetails*)null;
		// not recovered: Method not found @1833880
		bool flag = SearchResults == null;
		object obj2 = default;
		object obj = obj2;
		object obj3 = 0;
		object obj5 = default;
		NullReferenceException ex3 = default;
		bool result;
		NullReferenceException ex4;
		if (!flag)
		{
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = ((Dictionary<System.__Canon, System.__Canon>)(object)SearchResults).GetEnumerator();
			ref SessionDetails reference2 = ref reference;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = default;
			object obj4 = default;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = default;
			while (true)
			{
				bool flag2 = enumerator2.MoveNext();
				bool flag3 = !flag2;
				StringComparison stringComparison = (StringComparison)(int)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2);
				object obj6;
				Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4;
				if (!flag3)
				{
					if (obj2 != null)
					{
						// not recovered: Unmanaged memory load: [v46 @ stack_-78+18]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v46 @ stack_-78+18]
							bool flag4 = ((string)0).Equals(sessionId, StringComparison.OrdinalIgnoreCase);
							bool flag5 = !flag4;
							nint num = unchecked((nint)null);
							reference2 = ref *(SessionDetails*)5;
							if (flag5)
							{
								continue;
							}
							reference = ref *(SessionDetails*)obj4;
							// not recovered: Method not found @1833880
							num = unchecked((nint)null);
							stringComparison = StringComparison.OrdinalIgnoreCase;
							goto IL_010f;
						}
					}
					else
					{
						NullReferenceException ex = new NullReferenceException();
					}
					NullReferenceException ex2 = new NullReferenceException();
					reference = ref reference2;
					obj = 0;
					enumerator2 = enumerator3;
					obj5 = 0;
					obj6 = obj2;
					enumerator4 = enumerator3;
					ex3 = (NullReferenceException)(&enumerator2);
					obj3 = 0;
					break;
				}
				goto IL_010f;
				IL_010f:
				// not recovered: Method not found @27AFA94
				reference = ref *(SessionDetails*)(int)stringComparison;
				obj = 0;
				enumerator2 = enumerator3;
				obj5 = 0;
				obj6 = obj2;
				enumerator4 = enumerator3;
				ex3 = (NullReferenceException)(&enumerator2);
				obj3 = 0;
				ex4 = (NullReferenceException)(&enumerator2);
				result = flag2;
				goto IL_0172;
			}
		}
		ex4 = new NullReferenceException();
		goto IL_020d;
		IL_0172:
		bool flag6 = obj == null;
		object obj7 = !flag6;
		if (obj7 == null)
		{
			return result;
		}
		goto IL_020d;
		IL_0368:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result2 = default;
		return result2;
		IL_020d:
		// not recovered: Method not found @186C100
		object obj8;
		OutOfMemoryException ex5;
		if ((nint)obj3 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
			obj8 = obj5;
		}
		else
		{
			bool flag7 = (nint)obj3 != 1;
			OutOfMemoryException ex6 = default;
			ex5 = ex6;
			if (flag7)
			{
				goto IL_0368;
			}
			// not recovered: Method not found @3AE3D70
			object obj9 = default;
			obj8 = obj9;
			// not recovered: Method not found @3AE3D80
			obj5 = obj9;
		}
		// not recovered: Method not found @27AFA94
		bool flag8 = obj8 == null;
		object obj10 = !flag8;
		if (obj10 == null)
		{
			obj3 = 0;
			ex4 = ex3;
			result = false;
			goto IL_0172;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		ex5 = ex7;
		obj3 = 0;
		goto IL_0368;
	}

	[Token(Token = "0x6000193")]
	[Address(RVA = "0x1C1078C", Offset = "0x1C0C78C", Length = "0x4C")]
	public void OnSearchResultReceived(Dictionary<Session, SessionDetails> results)
	{
		object obj = this + 24;
		obj = results;
		// not recovered: Method not found @1833880
		object obj2 = this + 32;
		object obj3 = obj2;
		if (obj2 != null)
		{
			// not recovered: Indirect call: [v27 @ X8_v1+18] (should have been resolved before IL gen)
		}
		obj2 = 0;
		// not recovered: Method not found @1833880
	}
}
