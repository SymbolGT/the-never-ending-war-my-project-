using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Epic.OnlineServices;
using Epic.OnlineServices.Lobby;
using PlayEveryWare.EpicOnlineServices;
using UnityEngine;

[Token(Token = "0x20000B6")]
public class _0024lkNyNv : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20000B7")]
	private sealed class _0024SYWaHw
	{
		[Token(Token = "0x4000674")]
		[FieldOffset(Offset = "0x10")]
		public LobbyModification _0024YggZrO;

		[Token(Token = "0x4000675")]
		[FieldOffset(Offset = "0x18")]
		public _0024lkNyNv _0024rZQRfi;

		[Token(Token = "0x4000676")]
		[FieldOffset(Offset = "0x20")]
		public string _0024WgleKw;

		[Token(Token = "0x4000677")]
		[FieldOffset(Offset = "0x28")]
		public int _0024UKbGWK;

		[Token(Token = "0x600051B")]
		[Address(RVA = "0x1AB912C", Offset = "0x1AB512C", Length = "0x8")]
		public _0024SYWaHw()
		{
		}

		[Token(Token = "0x600051C")]
		[Address(RVA = "0x1AB9134", Offset = "0x1AB5134", Length = "0x9C")]
		internal void _0024DxYwVr(ref UpdateLobbyCallbackInfo _1)
		{
			_0024YggZrO.Release();
			_0024lkNyNv obj = _0024rZQRfi;
			obj._0024pfEITz = false;
			if (_1.ResultCode__BackingField != Result.NoChange)
			{
				bool flag = _1.ResultCode__BackingField == Result.Success;
				object obj2 = !flag;
				if (obj2 != null)
				{
					_0024lkNyNv obj3 = _0024rZQRfi;
					float unscaledTime = Time.unscaledTime;
					float num = unscaledTime + 15f;
					obj3._0024XhOLFe = num;
					return;
				}
			}
			object obj4 = _0024rZQRfi + 56;
			obj4 = _0024WgleKw;
			// not recovered: Method not found @1833880
			_0024lkNyNv obj5 = _0024rZQRfi;
			int num2 = obj5._0024sNXEUP;
			object obj6 = obj5._0024sNXEUP - _0024UKbGWK;
			bool flag2 = (nint)obj6 < 0;
			bool flag3 = obj6 == null;
			int num3 = obj5._0024sNXEUP ^ _0024UKbGWK;
			int num4 = obj5._0024sNXEUP ^ obj6;
			int num5 = num3 & num4;
			bool flag4 = num5 < 0;
			bool flag5 = flag2 == flag4;
			object obj7 = !flag3;
			object obj8 = flag5 & obj7;
			object obj9 = ~obj8;
			if (obj9 != null)
			{
				num2 = _0024UKbGWK;
			}
			obj5._0024sNXEUP = num2;
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x20000B8")]
	private sealed class _0024aADbGR
	{
		[Token(Token = "0x4000678")]
		[FieldOffset(Offset = "0x10")]
		public _0024lkNyNv _0024qIqkxK;

		[Token(Token = "0x4000679")]
		[FieldOffset(Offset = "0x18")]
		public LobbySearch _0024bCBIFm;

		[Token(Token = "0x400067A")]
		[FieldOffset(Offset = "0x20")]
		public string _0024eNwMRL;

		[Token(Token = "0x400067B")]
		[FieldOffset(Offset = "0x28")]
		public string _0024pEpNff;

		[Token(Token = "0x400067C")]
		[FieldOffset(Offset = "0x30")]
		public Action<string, List<string>> _0024BbpzJf;

		[Token(Token = "0x400067D")]
		[FieldOffset(Offset = "0x38")]
		public Action _0024INLnIz;

		[Token(Token = "0x600051D")]
		[Address(RVA = "0x1AB91D0", Offset = "0x1AB51D0", Length = "0x8")]
		public _0024aADbGR()
		{
		}

		[Token(Token = "0x600051E")]
		[Address(RVA = "0x1AB91D8", Offset = "0x1AB51D8", Length = "0xFC")]
		internal void _0024qQCUxI(ref LobbySearchFindCallbackInfo _1)
		{
			bool flag = _1.ResultCode__BackingField == Result.Success;
			object obj = !flag;
			if (obj == null && (bool)_0024qIqkxK && _0024qIqkxK.isActiveAndEnabled)
			{
				IEnumerator routine = _0024qIqkxK._0024pVhymJ(_0024bCBIFm, _0024eNwMRL, _0024pEpNff, _0024BbpzJf, _0024INLnIz);
				Coroutine coroutine = _0024qIqkxK.StartCoroutine(routine);
			}
			else
			{
				_0024lkNyNv obj2 = _0024qIqkxK;
				bool flag2 = ((HashSet<System.__Canon>)(object)obj2._0024fBaelb).Remove((System.__Canon)(object)_0024eNwMRL);
				_0024bCBIFm.Release();
			}
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x20000B9")]
	private sealed class _0024LezSFD : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400067E")]
		[FieldOffset(Offset = "0x10")]
		private int _0024lOlcpa;

		[Token(Token = "0x400067F")]
		[FieldOffset(Offset = "0x18")]
		private object _0024UXrqDj;

		[Token(Token = "0x4000680")]
		[FieldOffset(Offset = "0x20")]
		public LobbySearch _0024EpbVHR;

		[Token(Token = "0x4000681")]
		[FieldOffset(Offset = "0x28")]
		public string _0024vouwQK;

		[Token(Token = "0x4000682")]
		[FieldOffset(Offset = "0x30")]
		public Action<string, List<string>> _0024BbOGsb;

		[Token(Token = "0x4000683")]
		[FieldOffset(Offset = "0x38")]
		public _0024lkNyNv _0024sIwiZV;

		[Token(Token = "0x4000684")]
		[FieldOffset(Offset = "0x40")]
		public string _0024ajAQpA;

		[Token(Token = "0x4000685")]
		[FieldOffset(Offset = "0x48")]
		public Action _0024EbMqFr;

		[Token(Token = "0x4000686")]
		[FieldOffset(Offset = "0x50")]
		private uint _0024KBDAyM;

		[Token(Token = "0x4000687")]
		[FieldOffset(Offset = "0x54")]
		private uint _0024vtEiEu;

		[Token(Token = "0x170000B5")]
		private object _0024ZMneaX
		{
			[DebuggerHidden]
			[Token(Token = "0x6000522")]
			[Address(RVA = "0x1AB9520", Offset = "0x1AB5520", Length = "0x8")]
			get
			{
				return _0024UXrqDj;
			}
		}

		[Token(Token = "0x170000B6")]
		private object _0024TuhcKq
		{
			[DebuggerHidden]
			[Token(Token = "0x6000524")]
			[Address(RVA = "0x1AB9560", Offset = "0x1AB5560", Length = "0x8")]
			get
			{
				return _0024UXrqDj;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x600051F")]
		[Address(RVA = "0x1AB92D4", Offset = "0x1AB52D4", Length = "0x28")]
		public _0024LezSFD(int _1)
		{
			_0024lOlcpa = _1;
		}

		[DebuggerHidden]
		[Token(Token = "0x6000520")]
		[Address(RVA = "0x1AB92FC", Offset = "0x1AB52FC", Length = "0x4")]
		private void _0024MXjQcm()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $MXjQcm
			this._0024MXjQcm();
		}

		[Token(Token = "0x6000521")]
		[Address(RVA = "0x1AB9300", Offset = "0x1AB5300", Length = "0x220")]
		private unsafe bool MoveNext()
		{
			_0024lkNyNv obj = _0024sIwiZV;
			bool result;
			uint num;
			uint num2;
			if (_0024lOlcpa != 1)
			{
				bool flag = _0024lOlcpa == 0;
				object obj2 = !flag;
				result = false;
				if (obj2 != null)
				{
					goto IL_0404;
				}
				_0024lOlcpa = -1;
				if ((object)_0024EpbVHR != null)
				{
					LobbySearchGetSearchResultCountOptions options = default;
					num = (_0024KBDAyM = _0024EpbVHR.GetSearchResultCount(ref options));
					_0024vtEiEu = 0u;
					string text = null;
					num2 = 0u;
					goto IL_0409;
				}
			}
			else
			{
				_0024lOlcpa = -1;
				if ((object)_0024EpbVHR != null)
				{
					LobbySearchCopySearchResultByIndexOptions options2 = default;
					Result result2 = _0024EpbVHR.CopySearchResultByIndex(ref options2, out var outLobbyDetailsHandle);
					bool flag2 = result2 == Result.Success;
					object obj3 = !flag2;
					int num3 = 0;
					string text = (string)(&outLobbyDetailsHandle);
					if (obj3 == null)
					{
						string text2 = _0024OEJqCy(outLobbyDetailsHandle);
						bool flag3 = text2 == null;
						text = (string)(&outLobbyDetailsHandle);
						if (!flag3)
						{
							bool flag4 = text2 == _0024vouwQK;
							bool flag5 = !flag4;
							text = null;
							if (flag5)
							{
								string _ = _0024heeIMv._0024GSIWlx(292);
								string text3 = _0024heeIMv._0024GSIWlx(293);
								List<string> list = _0024NPWAms(outLobbyDetailsHandle, _, text3, 16);
								if ((object)outLobbyDetailsHandle != null)
								{
									outLobbyDetailsHandle.Release();
									if (list != null)
									{
										bool flag6 = list._size < 1;
										object obj4 = 0;
										num3 = 16;
										text = text3;
										if (!flag6)
										{
											Action<string, List<string>> action = _0024BbOGsb;
											if (_0024BbOGsb == null)
											{
												goto IL_03cd;
											}
											num3 = (int)(nint)((Delegate)action).method;
											// not recovered: Indirect call: v192.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
											obj4 = 0;
											text = (string)(object)list;
										}
										goto IL_0430;
									}
								}
								goto IL_03cd;
							}
						}
						if ((object)outLobbyDetailsHandle == null)
						{
							goto IL_03cd;
						}
						outLobbyDetailsHandle.Release();
						num3 = 0;
					}
					goto IL_0430;
				}
			}
			goto IL_03cd;
			IL_0409:
			bool flag7 = (int)num2 < (int)num;
			object obj5 = !flag7;
			if (obj5 == null)
			{
				object obj6 = this + 24;
				obj6 = 0;
				// not recovered: Method not found @1833880
				int num4 = 1;
				result = true;
				goto IL_0404;
			}
			if ((object)_0024EpbVHR != null)
			{
				_0024EpbVHR.Release();
				if ((object)_0024sIwiZV != null && obj._0024fBaelb != null)
				{
					// not recovered: Unmanaged memory load: [3CD7D40]
					object obj7 = 0;
					bool flag8 = ((HashSet<System.__Canon>)(object)obj._0024fBaelb).Remove((System.__Canon)(object)_0024ajAQpA);
					Action action2 = _0024EbMqFr;
					if (_0024EbMqFr != null)
					{
						// not recovered: Indirect call: v119.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
					}
					result = false;
					goto IL_0404;
				}
			}
			goto IL_03cd;
			IL_03cd:
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
			IL_0404:
			return result;
			IL_0430:
			num = _0024KBDAyM;
			num2 = ++_0024vtEiEu;
			goto IL_0409;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000523")]
		[Address(RVA = "0x1AB9528", Offset = "0x1AB5528", Length = "0x38")]
		private void _0024LRkTqC()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $LRkTqC
			this._0024LRkTqC();
		}
	}

	[Token(Token = "0x4000663")]
	private const string _0024lcofDi = "";

	[Token(Token = "0x4000664")]
	private const string _0024jcuAMt = "";

	[Token(Token = "0x4000665")]
	private const string _0024CCULLY = "";

	[Token(Token = "0x4000666")]
	private const int _0024nsBLvb = 16;

	[Token(Token = "0x4000667")]
	[FieldOffset(Offset = "0x20")]
	public int readReportsEvery;

	[Token(Token = "0x4000668")]
	[FieldOffset(Offset = "0x24")]
	public float carryEvery;

	[Token(Token = "0x4000669")]
	[FieldOffset(Offset = "0x28")]
	private string _0024MLmxXw;

	[Token(Token = "0x400066A")]
	[FieldOffset(Offset = "0x30")]
	private int _0024sNXEUP;

	[Token(Token = "0x400066B")]
	[FieldOffset(Offset = "0x38")]
	private string _0024cYZzeC;

	[Token(Token = "0x400066C")]
	[FieldOffset(Offset = "0x40")]
	private bool _0024pfEITz;

	[Token(Token = "0x400066D")]
	[FieldOffset(Offset = "0x44")]
	private float _0024UkzrLj;

	[Token(Token = "0x400066E")]
	[FieldOffset(Offset = "0x48")]
	private float _0024XhOLFe;

	[Token(Token = "0x400066F")]
	[FieldOffset(Offset = "0x4C")]
	private float _0024NpgdcJ;

	[Token(Token = "0x4000670")]
	[FieldOffset(Offset = "0x50")]
	private long _0024mdMezj;

	[Token(Token = "0x4000671")]
	[FieldOffset(Offset = "0x58")]
	private float _0024TRBqlv;

	[Token(Token = "0x4000672")]
	[FieldOffset(Offset = "0x60")]
	private readonly List<string> _0024nzUpwQ;

	[Token(Token = "0x4000673")]
	[FieldOffset(Offset = "0x68")]
	private readonly HashSet<string> _0024fBaelb;

	[Token(Token = "0x170000B3")]
	private static LobbyInterface _0024ZMneaX
	{
		[Token(Token = "0x6000505")]
		[Address(RVA = "0x1AB7594", Offset = "0x1AB3594", Length = "0x78")]
		get
		{
			LobbyInterface instance = (LobbyInterface)(object)EOSManager.Instance;
			if ((object)instance != null)
			{
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				if (instance2 != null)
				{
					return instance2.GetEOSLobbyInterface();
				}
				return (LobbyInterface)(object)new NullReferenceException();
			}
			return instance;
		}
	}

	[Token(Token = "0x170000B4")]
	private static ProductUserId _0024TuhcKq
	{
		[Token(Token = "0x6000506")]
		[Address(RVA = "0x1AB760C", Offset = "0x1AB360C", Length = "0xA4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4C08]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v48 @ X8_v7+98]
			object obj3 = 0;
			UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
			bool flag = (UnityEngine.Object)obj3;
			bool flag2 = !flag;
			ProductUserId result = null;
			if (!flag2)
			{
				if (obj3 == null)
				{
					return (ProductUserId)(object)new NullReferenceException();
				}
				// not recovered: Unmanaged memory load: [v51 @ X19_v4 (UnityEngine.Object)+90]
				result = (ProductUserId)0;
			}
			return result;
		}
	}

	[Token(Token = "0x6000507")]
	[Address(RVA = "0x1AB76B0", Offset = "0x1AB36B0", Length = "0x3BC")]
	private void Update()
	{
		ProductUserId productUserId = _0024TuhcKq;
		bool flag = productUserId == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		LobbyInterface lobbyInterface = _0024ZMneaX;
		bool flag3 = lobbyInterface == null;
		bool flag4 = !flag3;
		object obj2 = !flag4;
		if (obj2 != null)
		{
			return;
		}
		_0024lPEDlQ._0024GYqiPF();
		// not recovered: Unmanaged memory load: [3CD94E8]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v282 @ X8_v11+98]
		object obj5 = 0;
		UnityEngine.Object obj6 = (UnityEngine.Object)obj5;
		object obj7;
		if ((bool)(UnityEngine.Object)obj5)
		{
			// not recovered: Unmanaged memory load: [v286 @ X20_v5 (UnityEngine.Object)+50]
			obj7 = 0;
		}
		else
		{
			obj7 = 0;
		}
		float unscaledTime = Time.unscaledTime;
		if (~(_0024pfEITz ? 1u : 0u) == 0)
		{
			float num = unscaledTime - _0024UkzrLj;
			if (!((double)num > 20.0))
			{
				goto IL_00f5;
			}
			_0024pfEITz = false;
		}
		if (!(unscaledTime < _0024XhOLFe))
		{
			_0024kQvfbm();
		}
		goto IL_00f5;
		IL_00f5:
		object obj8;
		if ((bool)(UnityEngine.Object)obj5)
		{
			bool flag5 = ((SessionRules)obj5)._0024rBVOZE;
			obj8 = flag5;
		}
		else
		{
			obj8 = 0;
		}
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		DateTimeOffset dateTimeOffset = default;
		long num2 = dateTimeOffset.ToUnixTimeSeconds();
		int num3 = readReportsEvery;
		object obj9 = obj8 | obj7;
		object obj10 = readReportsEvery - 5;
		bool flag6 = (nint)obj10 < 0;
		bool flag7 = obj10 == null;
		int num4 = readReportsEvery ^ 5;
		int num5 = readReportsEvery ^ obj10;
		int num6 = num4 & num5;
		bool flag8 = num6 < 0;
		bool flag9 = flag6 == flag8;
		object obj11 = !flag7;
		object obj12 = flag9 & obj11;
		object obj13 = ~obj12;
		if (obj13 != null)
		{
			num3 = 5;
		}
		object obj15;
		if (obj9 != null)
		{
			long num7 = num2 / num3;
			if (num7 == _0024mdMezj)
			{
				bool flag10 = obj7 == null;
				object obj14 = !flag10;
				if (obj14 != null)
				{
					return;
				}
				obj15 = 0;
			}
			else
			{
				_0024mdMezj = num7;
				string _ = _0024heeIMv._0024GSIWlx(291);
				// not recovered: Unmanaged memory load: [3CD9F20]
				object obj16 = 0;
				object obj17 = default;
				Action<System.__Canon, System.__Canon> _2 = new Action<System.__Canon, System.__Canon>(null, (IntPtr)obj17);
				// not recovered: Unmanaged memory load: [3CD9F28]
				obj17 = 0;
				_0024zOzOXS(_, (Action<string, List<string>>)_2);
				bool flag11 = obj7 == null;
				object obj18 = !flag11;
				obj15 = 1;
				if (obj18 != null)
				{
					return;
				}
			}
		}
		else
		{
			obj15 = 0;
		}
		if (!(unscaledTime < _0024TRBqlv))
		{
			float num8 = carryEvery;
			// not recovered: Unmanaged memory load: [A1D960]
			float minInclusive = num8 * 0f;
			float num9 = carryEvery;
			// not recovered: Unmanaged memory load: [A1DE3C]
			float maxInclusive = num9 * 0f;
			float num10 = UnityEngine.Random.Range(minInclusive, maxInclusive);
			float num11 = unscaledTime + num10;
			List<string> list = _0024nzUpwQ;
			_0024TRBqlv = num11;
			int version = list._version + 1;
			list._size = 0;
			list._version = version;
			if (list._size >= 1)
			{
				Array.Clear(list._items, 0, list._size);
			}
			bool flag12 = obj15 == null;
			object obj19 = !flag12;
			if (obj19 == null)
			{
			}
			string _3 = _0024heeIMv._0024GSIWlx(291);
			// not recovered: Unmanaged memory load: [3CD9F20]
			object obj20 = 0;
			object obj21 = default;
			Action<System.__Canon, System.__Canon> _4 = new Action<System.__Canon, System.__Canon>(this, (IntPtr)obj21);
			// not recovered: Unmanaged memory load: [3CD9F30]
			obj21 = 0;
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj22 = 0;
			object obj23 = default;
			Action _5 = new Action(this, (IntPtr)obj23);
			// not recovered: Unmanaged memory load: [3CD9F38]
			obj23 = 0;
			_0024zOzOXS(_3, (Action<string, List<string>>)_4, _5);
		}
	}

	[Token(Token = "0x6000508")]
	[Address(RVA = "0x1AB7A6C", Offset = "0x1AB3A6C", Length = "0x304")]
	private void _0024kQvfbm()
	{
		// not recovered: Unmanaged memory load: [3CD6E20]
		object obj = 0;
		float unscaledTime = Time.unscaledTime;
		float num = unscaledTime + 3f;
		_0024XhOLFe = num;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v76 @ X0_v7+98]
		object obj3 = 0;
		ProductUserId productUserId = _0024TuhcKq;
		List<System.__Canon> list2;
		if ((object)productUserId != null)
		{
			nint num2 = (nint)productUserId;
			// not recovered: Indirect call: [v87 @ X8_v10 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
			// not recovered: Unmanaged memory load: [v78 @ X8_v7+80]
			string text = default;
			if ((string)0 != text)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD94E8]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v262 @ X8_v15+98]
			object obj6 = 0;
			UnityEngine.Object obj7 = (UnityEngine.Object)obj6;
			bool flag = _0024fEzwKg._0024ZMneaX;
			bool flag2 = !flag;
			object obj8 = !flag2;
			if (obj8 != null)
			{
				goto IL_010b;
			}
			if ((bool)(UnityEngine.Object)obj6)
			{
				if (obj6 == null)
				{
					goto IL_038d;
				}
				// not recovered: Unmanaged memory load: [v116 @ X20_v8 (UnityEngine.Object)+50]
				if ((nint)0 != 0)
				{
					goto IL_010b;
				}
			}
			List<string> list = _0024lPEDlQ._0024pNLqVo();
			bool flag3 = list == null;
			object obj9 = !flag3;
			list2 = (List<System.__Canon>)(object)list;
			if (obj9 != null)
			{
				goto IL_0152;
			}
		}
		goto IL_038d;
		IL_038d:
		throw new NullReferenceException();
		IL_0152:
		bool flag4 = list2._size < 17;
		object obj10 = 0;
		if (!flag4)
		{
			bool flag5;
			do
			{
				list2.RemoveAt(0);
				flag5 = list2._size > 16;
				obj10 = 0;
			}
			while (flag5);
		}
		object obj11 = this + 40;
		if (obj11 != null)
		{
			float unscaledTime2 = Time.unscaledTime;
			if (!(unscaledTime2 < _0024NpgdcJ))
			{
				float unscaledTime3 = Time.unscaledTime;
				float num3 = unscaledTime3 + 1.1107041E+09f;
				_0024NpgdcJ = num3;
				bool flag6 = _0024ThRJcX();
				bool flag7 = !flag6;
				object obj12 = !flag7;
				if (obj12 == null)
				{
					obj11 = 0;
					// not recovered: Method not found @1833880
				}
			}
		}
		string separator = _0024heeIMv._0024GSIWlx(139);
		string text2 = string.Join(separator, (IEnumerable<string>)list2);
		if (obj11 != null)
		{
			if (list2._size > 0)
			{
				if (text2 != _0024cYZzeC)
				{
					_0024SOKrFX((List<string>)(object)list2, text2);
				}
			}
			else
			{
				_0024YZJHdR();
			}
		}
		else if (list2._size >= 1)
		{
			_0024kOnxjR();
		}
		return;
		IL_010b:
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj13 = 0;
		List<System.__Canon> list3 = new List<System.__Canon>();
		bool flag8 = list3 == null;
		list2 = list3;
		if (!flag8)
		{
			goto IL_0152;
		}
		goto IL_038d;
	}

	[Token(Token = "0x6000509")]
	[Address(RVA = "0x1AB8098", Offset = "0x1AB4098", Length = "0xD8")]
	private unsafe bool _0024ThRJcX()
	{
		Utf8String utf8String = _0024MLmxXw;
		// not recovered: Method not found @1833880
		ProductUserId productUserId = _0024TuhcKq;
		CopyLobbyDetailsHandleOptions copyLobbyDetailsHandleOptions = default;
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref copyLobbyDetailsHandleOptions, 8));
		// not recovered: Method not found @1833880
		LobbyInterface lobbyInterface = _0024ZMneaX;
		if ((object)lobbyInterface != null)
		{
			CopyLobbyDetailsHandleOptions options = default;
			Result result = lobbyInterface.CopyLobbyDetailsHandle(ref options, out var outLobbyDetailsHandle);
			bool flag = result == Result.Success;
			object obj2 = !flag;
			if (obj2 == null)
			{
				if ((object)outLobbyDetailsHandle == null)
				{
					goto IL_00eb;
				}
				outLobbyDetailsHandle.Release();
			}
			return result == Result.Success;
		}
		goto IL_00eb;
		IL_00eb:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x600050A")]
	[Address(RVA = "0x1AB87B8", Offset = "0x1AB47B8", Length = "0x24")]
	private void _0024bOlvpT()
	{
		_0024pfEITz = true;
		float unscaledTime = Time.unscaledTime;
		_0024UkzrLj = unscaledTime;
	}

	[Token(Token = "0x600050B")]
	[Address(RVA = "0x1AB8170", Offset = "0x1AB4170", Length = "0x1A4")]
	private unsafe void _0024kOnxjR()
	{
		_0024pfEITz = true;
		float unscaledTime = Time.unscaledTime;
		_0024UkzrLj = unscaledTime;
		ProductUserId productUserId = _0024TuhcKq;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD9920]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD9F50]
		object obj2 = 0;
		string text = _0024heeIMv._0024GSIWlx(291);
		Utf8String utf8String = text;
		ProductUserId productUserId2 = default;
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref productUserId2, 24));
		// not recovered: Method not found @1833880
		// not recovered: Method not found @3AE3D60
		LobbyInterface lobbyInterface = _0024ZMneaX;
		OnCreateLobbyCallback completionDelegate = new OnCreateLobbyCallback(this, (IntPtr)obj2);
		CreateLobbyOptions options = default;
		lobbyInterface.CreateLobby(ref options, null, completionDelegate);
	}

	[Token(Token = "0x600050C")]
	[Address(RVA = "0x1AB847C", Offset = "0x1AB447C", Length = "0x33C")]
	private unsafe void _0024SOKrFX(List<string> _1, string _2)
	{
		// not recovered: Unmanaged memory load: [3CD9F60]
		object obj = 0;
		_0024SYWaHw obj2 = new _0024SYWaHw();
		object obj3 = obj2 + 24;
		obj3 = this;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 32;
		obj4 = _2;
		// not recovered: Method not found @1833880
		object obj5 = this + 40;
		Utf8String utf8String = (string)obj5;
		UpdateLobbyModificationOptions updateLobbyModificationOptions = default;
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref updateLobbyModificationOptions, 8));
		// not recovered: Method not found @1833880
		ProductUserId productUserId = _0024TuhcKq;
		// not recovered: Method not found @1833880
		LobbyInterface lobbyInterface = _0024ZMneaX;
		UpdateLobbyModificationOptions options = default;
		if (lobbyInterface.UpdateLobbyModification(ref options, out *(LobbyModification*)(obj2 + 16)) != Result.Success)
		{
			_0024MLmxXw = null;
			// not recovered: Method not found @1833880
			float unscaledTime = Time.unscaledTime;
			float num = unscaledTime + 10f;
			_0024XhOLFe = num;
			return;
		}
		_0024pfEITz = true;
		float unscaledTime2 = Time.unscaledTime;
		_0024UkzrLj = unscaledTime2;
		object obj7 = _1._size - _0024sNXEUP;
		bool flag = (nint)obj7 < 0;
		bool flag2 = obj7 == null;
		int num2 = _1._size ^ _0024sNXEUP;
		int num3 = _1._size ^ obj7;
		int num4 = num2 & num3;
		bool flag3 = num4 < 0;
		bool flag4 = flag == flag3;
		object obj8 = !flag2;
		object obj9 = flag4 & obj8;
		object obj10 = ~obj9;
		int num5 = ((obj10 != null) ? _0024sNXEUP : _1._size);
		if (num5 >= 1)
		{
			object obj11 = 0;
			int num6 = default;
			int num7;
			object obj14;
			do
			{
				bool flag5 = obj11 == null;
				object obj12 = !flag5;
				if (obj12 == null)
				{
					obj11 = 1;
				}
				string text = _0024heeIMv._0024GSIWlx(292);
				string text2 = num6.ToString();
				string _3 = text + text2;
				string _4;
				if (num6 < _1._size)
				{
					System.__Canon _Canon = ((List<System.__Canon>)(object)_1)[num6];
					_4 = (string)(object)_Canon;
				}
				else
				{
					_4 = _0024heeIMv._0024GSIWlx(146);
				}
				_0024EELJEg(obj2._0024YggZrO, _3, _4);
				num7 = _1._size;
				object obj13 = _1._size - _0024sNXEUP;
				bool flag6 = (nint)obj13 < 0;
				bool flag7 = obj13 == null;
				int num8 = _1._size ^ _0024sNXEUP;
				int num9 = _1._size ^ obj13;
				int num10 = num8 & num9;
				bool flag8 = num10 < 0;
				obj14 = num6 + 1;
				bool flag9 = flag6 == flag8;
				object obj15 = !flag7;
				object obj16 = flag9 & obj15;
				object obj17 = ~obj16;
				if (obj17 != null)
				{
					num7 = _0024sNXEUP;
				}
			}
			while ((nint)obj14 < num7);
		}
		if (num5 <= 0)
		{
		}
		string _5 = _0024heeIMv._0024GSIWlx(293);
		int num11 = default;
		string _6 = num11.ToString();
		_0024EELJEg(obj2._0024YggZrO, _5, _6);
		obj2._0024UKbGWK = _1._size;
		// not recovered: Method not found @1833880
		LobbyInterface lobbyInterface2 = _0024ZMneaX;
		// not recovered: Unmanaged memory load: [3CD9940]
		object obj18 = 0;
		object obj19 = default;
		OnUpdateLobbyCallback completionDelegate = new OnUpdateLobbyCallback(obj2, (IntPtr)obj19);
		// not recovered: Unmanaged memory load: [3CD9F68]
		obj19 = 0;
		UpdateLobbyOptions options2 = default;
		lobbyInterface2.UpdateLobby(ref options2, null, completionDelegate);
	}

	[Token(Token = "0x600050D")]
	[Address(RVA = "0x1AB87DC", Offset = "0x1AB47DC", Length = "0x158")]
	private unsafe static void _0024EELJEg(LobbyModification _1, string _2, string _3)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		_ = 0;
		_ = 0;
		_ = 0;
		Utf8String utf8String = _2;
		// not recovered: Method not found @1833880
		AttributeDataValue attributeDataValue = _3;
		object obj4 = default;
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj4, 48));
		// not recovered: Unmanaged memory load: [v26 @ X22_v1+10]
		_ = 0;
		// not recovered: Unmanaged memory load: [v26 @ X22_v1+20]
		_ = 0;
		// not recovered: Method not found @1833880
		object obj5 = default;
		AttributeData? attributeData = (AttributeData)(&obj5);
		// not recovered: Method not found @3AE3D60
		object obj7 = default;
		object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj7, 8));
		// not recovered: Method not found @1833880
		// not recovered: Method not found @3AE3D60
		LobbyModificationAddAttributeOptions options = default;
		Result result = _1.AddAttribute(ref options);
	}

	[Token(Token = "0x600050E")]
	[Address(RVA = "0x1AB8314", Offset = "0x1AB4314", Length = "0x168")]
	private unsafe void _0024YZJHdR()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD98D8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD9F58]
		object obj3 = 0;
		_0024pfEITz = true;
		float unscaledTime = Time.unscaledTime;
		object obj4 = this + 40;
		Utf8String utf8String = (string)obj4;
		DestroyLobbyOptions destroyLobbyOptions = default;
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref destroyLobbyOptions, 8));
		// not recovered: Method not found @1833880
		ProductUserId productUserId = _0024TuhcKq;
		// not recovered: Method not found @1833880
		_0024MLmxXw = null;
		// not recovered: Method not found @1833880
		object obj6 = this + 56;
		obj6 = obj;
		// not recovered: Method not found @1833880
		LobbyInterface lobbyInterface = _0024ZMneaX;
		OnDestroyLobbyCallback completionDelegate = new OnDestroyLobbyCallback(this, (IntPtr)obj3);
		DestroyLobbyOptions options = default;
		lobbyInterface.DestroyLobby(ref options, null, completionDelegate);
	}

	[Token(Token = "0x600050F")]
	[Address(RVA = "0x1AB8934", Offset = "0x1AB4934", Length = "0x4C")]
	private void OnApplicationQuit()
	{
		if (_0024MLmxXw == null)
		{
			return;
		}
		ProductUserId productUserId = _0024TuhcKq;
		if (productUserId != null)
		{
			LobbyInterface lobbyInterface = _0024ZMneaX;
			if (lobbyInterface != null)
			{
				_0024YZJHdR();
			}
		}
	}

	[Token(Token = "0x6000510")]
	[Address(RVA = "0x1AB7D70", Offset = "0x1AB3D70", Length = "0x328")]
	private unsafe void _0024zOzOXS(string _1, Action<string, List<string>> _2, Action _3 = null)
	{
		// not recovered: Unmanaged memory load: [3CD9F40]
		object obj = 0;
		_0024aADbGR obj2 = new _0024aADbGR();
		object obj3 = obj2 + 16;
		obj3 = this;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 32;
		obj4 = _1;
		// not recovered: Method not found @1833880
		object obj5 = obj2 + 48;
		obj5 = _2;
		// not recovered: Method not found @1833880
		object obj6 = obj2 + 56;
		obj6 = _3;
		// not recovered: Method not found @1833880
		bool flag = ((HashSet<System.__Canon>)(object)_0024fBaelb).Contains((System.__Canon)obj4);
		bool flag2 = !flag;
		object obj7 = !flag2;
		if (obj7 == null)
		{
			LobbyInterface lobbyInterface = _0024ZMneaX;
			CreateLobbySearchOptions options = default;
			Result result = lobbyInterface.CreateLobbySearch(ref options, out *(LobbySearch*)(obj2 + 24));
			bool flag3 = result == Result.Success;
			object obj8 = !flag3;
			if (obj8 == null)
			{
				object obj10 = default;
				object obj9 = (object)(&obj10);
				_ = 0;
				_ = 0;
				_ = 0;
				string text = _0024heeIMv._0024GSIWlx(294);
				Utf8String utf8String = text;
				// not recovered: Method not found @1833880
				AttributeDataValue attributeDataValue = (string)obj4;
				object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj10, 48));
				// not recovered: Method not found @1833880
				object obj12 = default;
				AttributeData? attributeData = (AttributeData)(&obj12);
				// not recovered: Method not found @3AE3D60
				object obj14 = default;
				object obj13 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj14, 8));
				// not recovered: Method not found @1833880
				// not recovered: Method not found @3AE3D60
				LobbySearchSetParameterOptions options2 = default;
				Result result2 = obj2._0024bCBIFm.SetParameter(ref options2);
				ProductUserId productUserId = _0024TuhcKq;
				nint num = (nint)productUserId;
				// not recovered: Indirect call: [v347 @ X8_v16 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
				object obj15 = obj2 + 40;
				object obj16 = default;
				obj15 = obj16;
				// not recovered: Method not found @1833880
				ProductUserId productUserId2 = _0024TuhcKq;
				// not recovered: Method not found @1833880
				bool flag4 = ((HashSet<System.__Canon>)(object)_0024fBaelb).Add((System.__Canon)(object)obj2._0024eNwMRL);
				// not recovered: Unmanaged memory load: [3CD9970]
				object obj17 = 0;
				object obj18 = default;
				LobbySearchOnFindCallback completionDelegate = new LobbySearchOnFindCallback(obj2, (IntPtr)obj18);
				// not recovered: Unmanaged memory load: [3CD9F48]
				obj18 = 0;
				LobbySearchFindOptions options3 = default;
				obj2._0024bCBIFm.Find(ref options3, null, completionDelegate);
			}
		}
	}

	[IteratorStateMachine(typeof(_0024LezSFD))]
	[Token(Token = "0x6000511")]
	[Address(RVA = "0x1AB8980", Offset = "0x1AB4980", Length = "0xF0")]
	private IEnumerator _0024pVhymJ(LobbySearch _1, string _2, string _3, Action<string, List<string>> _4, Action _5)
	{
		// not recovered: Unmanaged memory load: [3CD9F70]
		object obj = 0;
		_0024LezSFD obj2 = new _0024LezSFD(0);
		if (obj2 != null)
		{
			object obj3 = obj2 + 56;
			obj3 = this;
			// not recovered: Method not found @1833880
			object obj4 = obj2 + 32;
			obj4 = _1;
			// not recovered: Method not found @1833880
			object obj5 = obj2 + 64;
			obj5 = _2;
			// not recovered: Method not found @1833880
			object obj6 = obj2 + 40;
			obj6 = _3;
			// not recovered: Method not found @1833880
			object obj7 = obj2 + 48;
			obj7 = _4;
			// not recovered: Method not found @1833880
			object obj8 = obj2 + 72;
			obj8 = _5;
			// not recovered: Method not found @1833880
			return obj2;
		}
		return (IEnumerator)new NullReferenceException();
	}

	[Token(Token = "0x6000512")]
	[Address(RVA = "0x1AB8A70", Offset = "0x1AB4A70", Length = "0x2C")]
	private void OnDisable()
	{
		StopAllCoroutines();
		// not recovered: Method not found @29106C8
	}

	[Token(Token = "0x6000513")]
	[Address(RVA = "0x1AB8A9C", Offset = "0x1AB4A9C", Length = "0xA0")]
	private static string _0024OEJqCy(LobbyDetails _1)
	{
		if ((object)_1 != null)
		{
			LobbyDetailsCopyInfoOptions options = default;
			Result result = _1.CopyInfo(ref options, out var outLobbyDetailsInfo);
			bool flag = result == Result.Success;
			object obj = !flag;
			string result2 = null;
			if (obj == null)
			{
				bool flag2 = (LobbyDetailsInfo)outLobbyDetailsInfo == (LobbyDetailsInfo)(object)0;
				result2 = null;
				if (!flag2)
				{
					LobbyDetailsInfo value = outLobbyDetailsInfo.Value;
					Handle handle = default;
					bool flag3 = handle == null;
					bool flag4 = !flag3;
					object obj2 = !flag4;
					result2 = null;
					if (obj2 == null)
					{
						LobbyDetailsInfo value2 = outLobbyDetailsInfo.Value;
						if ((object)handle == null)
						{
							goto IL_010f;
						}
						nint num = (nint)handle;
						// not recovered: Indirect call: [v53 @ X8_v8 (Il2CppClass<Epic.OnlineServices.Handle>)+160] (should have been resolved before IL gen)
					}
				}
			}
			return result2;
		}
		goto IL_010f;
		IL_010f:
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000514")]
	[Address(RVA = "0x1AB8B3C", Offset = "0x1AB4B3C", Length = "0x190")]
	private static List<string> _0024NPWAms(LobbyDetails _1, string _2, string _3, int _4)
	{
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		string s = _0024ZOeGXk(_1, _3);
		if (int.TryParse(s, out var result))
		{
			object obj2 = result - _4;
			bool flag = (nint)obj2 < 0;
			int num = result ^ _4;
			int num2 = result ^ obj2;
			int num3 = num & num2;
			bool flag2 = num3 < 0;
			bool flag3 = flag == flag2;
			object obj3 = !flag3;
			object obj4 = ~obj3;
			int num4 = ((obj4 != null) ? _4 : result);
			if (num4 >= 1)
			{
				int num5 = default;
				object obj10;
				int num9;
				do
				{
					string text = num5.ToString();
					string _5 = _2 + text;
					string text2 = _0024ZOeGXk(_1, _5);
					if (text2 == null)
					{
						goto IL_023b;
					}
					if (list != null)
					{
						System.__Canon[] items = list._items;
						int version = list._version + 1;
						list._version = version;
						if (list._items != null)
						{
							bool flag4 = list._size < items.Length;
							object obj5 = !flag4;
							if (obj5 == null)
							{
								int size = list._size + 1;
								list._size = size;
								bool flag5 = list._size < items.Length;
								object obj6 = !flag5;
								if (obj6 != null)
								{
									goto IL_02f8;
								}
								object obj7 = list._items + list._size;
								object obj8 = obj7 + 32;
								obj8 = text2;
								// not recovered: Method not found @1833880
							}
							else
							{
								list.AddWithResize((System.__Canon)(object)text2);
							}
							goto IL_023b;
						}
					}
					NullReferenceException ex = new NullReferenceException();
					goto IL_02f8;
					IL_02f8:
					return (List<string>)(object)new IndexOutOfRangeException();
					IL_023b:
					object obj9 = result - _4;
					bool flag6 = (nint)obj9 < 0;
					int num6 = result ^ _4;
					int num7 = result ^ obj9;
					int num8 = num6 & num7;
					bool flag7 = num8 < 0;
					obj10 = num5 + 1;
					bool flag8 = flag6 == flag7;
					object obj11 = !flag8;
					object obj12 = ~obj11;
					num9 = ((obj12 != null) ? _4 : result);
				}
				while ((nint)obj10 < num9);
			}
		}
		return (List<string>)(object)list;
	}

	[Token(Token = "0x6000515")]
	[Address(RVA = "0x1AB8CCC", Offset = "0x1AB4CCC", Length = "0x1B0")]
	private unsafe static string _0024ZOeGXk(LobbyDetails _1, string _2)
	{
		Utf8String utf8String = _2;
		// not recovered: Method not found @1833880
		if ((object)_1 != null)
		{
			LobbyDetailsCopyAttributeByKeyOptions options = default;
			Result result = _1.CopyAttributeByKey(ref options, out var outAttribute);
			bool flag = result == Result.Success;
			object obj = !flag;
			string result2 = null;
			if (obj == null)
			{
				bool flag2 = (Epic.OnlineServices.Lobby.Attribute)outAttribute == (Epic.OnlineServices.Lobby.Attribute)(object)0;
				result2 = null;
				if (!flag2)
				{
					Epic.OnlineServices.Lobby.Attribute value = outAttribute.Value;
					// not recovered: Method not found @3AE3D60
					AttributeData? attributeData = default;
					if ((AttributeData)attributeData != (AttributeData)(object)0)
					{
						AttributeDataValue attributeDataValue = default;
						object obj2 = (object)(&attributeDataValue);
						AttributeData value2 = attributeData.Value;
						AttributeDataValue attributeDataValue2 = default;
						Utf8String asUtf = attributeDataValue2.AsUtf8;
						bool flag3 = asUtf != null;
						bool flag4 = !flag3;
						result2 = null;
						if (!flag4)
						{
							if ((object)asUtf == null)
							{
								goto IL_01a3;
							}
							nint num = (nint)asUtf;
							// not recovered: Indirect call: [v165 @ X8_v15 (Il2CppClass<Epic.OnlineServices.Utf8String>)+160] (should have been resolved before IL gen)
						}
					}
					else
					{
						bool flag5 = (Utf8String)null != (Utf8String)null;
						bool flag6 = !flag5;
						object obj3 = !flag6;
						result2 = null;
						if (obj3 != null)
						{
							goto IL_01a3;
						}
					}
				}
			}
			return result2;
		}
		goto IL_01a3;
		IL_01a3:
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000516")]
	[Address(RVA = "0x1AB8E7C", Offset = "0x1AB4E7C", Length = "0x114")]
	public _0024lkNyNv()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD7DD0]
		object obj3 = 0;
		readReportsEvery = 30;
		object obj4 = this + 56;
		obj4 = obj;
		// not recovered: Method not found @1833880
		_0024TRBqlv = 20f;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj5 = this + 96;
		obj5 = list;
		// not recovered: Method not found @1833880
		HashSet<System.__Canon> hashSet = new HashSet<System.__Canon>();
		object obj6 = this + 104;
		obj6 = hashSet;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
