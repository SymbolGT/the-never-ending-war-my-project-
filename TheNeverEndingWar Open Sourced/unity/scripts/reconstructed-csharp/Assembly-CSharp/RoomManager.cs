using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using Epic.OnlineServices;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.Lobby;
using PlayEveryWare.EpicOnlineServices;
using UnityEngine;

[Token(Token = "0x2000112")]
public class RoomManager : MonoBehaviour
{
	[Token(Token = "0x2000113")]
	public class _0024MSbhlf
	{
		[Token(Token = "0x40009E9")]
		[FieldOffset(Offset = "0x10")]
		public string _0024Ereyso;

		[Token(Token = "0x40009EA")]
		[FieldOffset(Offset = "0x18")]
		public string _0024dimbue;

		[Token(Token = "0x40009EB")]
		[FieldOffset(Offset = "0x20")]
		public bool _0024aVTkrm;

		[Token(Token = "0x40009EC")]
		[FieldOffset(Offset = "0x21")]
		public bool _0024XGzfsu;

		[Token(Token = "0x40009ED")]
		[FieldOffset(Offset = "0x24")]
		public int _0024fZswoz;

		[Token(Token = "0x40009EE")]
		[FieldOffset(Offset = "0x28")]
		public int _0024ZAvdOq;

		[Token(Token = "0x6000831")]
		[Address(RVA = "0x1B029E4", Offset = "0x1AFE9E4", Length = "0x8")]
		public _0024MSbhlf()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000115")]
	private sealed class _0024kEeQAd
	{
		[Token(Token = "0x40009F4")]
		[FieldOffset(Offset = "0x10")]
		public RoomManager _0024GovaiG;

		[Token(Token = "0x40009F5")]
		[FieldOffset(Offset = "0x18")]
		public string _0024akbuzd;

		[Token(Token = "0x6000838")]
		[Address(RVA = "0x1B02B04", Offset = "0x1AFEB04", Length = "0x8")]
		public _0024kEeQAd()
		{
		}

		[Token(Token = "0x6000839")]
		[Address(RVA = "0x1B02B0C", Offset = "0x1AFEB0C", Length = "0x3C")]
		internal void _0024Fliggv(bool _1)
		{
			RoomManager roomManager = _0024GovaiG;
			roomManager._0024kiikBD = false;
			bool flag = !_1;
			object obj = !flag;
			if (obj == null)
			{
				RoomManager roomManager2 = _0024GovaiG;
				float time = Time.time;
				float num = time + 6f;
				roomManager2._0024RicGkI = num;
			}
		}

		[Token(Token = "0x600083A")]
		[Address(RVA = "0x1B02B48", Offset = "0x1AFEB48", Length = "0xB0")]
		internal void _0024CTkaUH(LoginCallbackInfo _1)
		{
			RoomManager roomManager = _0024GovaiG;
			roomManager._0024kiikBD = false;
			RoomManager roomManager2 = _0024GovaiG;
			if (_1.ResultCode__BackingField != Result.Success)
			{
				float time = Time.time;
				float num = time + 6f;
				roomManager2._0024RicGkI = num;
				if (_1.ResultCode__BackingField == Result.NotFound || _1.ResultCode__BackingField == Result.InvalidUser)
				{
					_0024GovaiG.Login();
				}
			}
			else
			{
				object obj = _0024GovaiG + 144;
				obj = _1.LocalUserId__BackingField;
				// not recovered: Method not found @1833880
				RoomManager roomManager3 = _0024GovaiG;
				object obj2 = _0024GovaiG + 280;
				roomManager3._0024sAesNg = _0024akbuzd;
				// not recovered: Method not found @1833880
			}
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000116")]
	private sealed class _0024DUDvGS
	{
		[Token(Token = "0x40009F6")]
		[FieldOffset(Offset = "0x10")]
		public string _0024jtegQP;

		[Token(Token = "0x600083B")]
		[Address(RVA = "0x1B02BF8", Offset = "0x1AFEBF8", Length = "0x8")]
		public _0024DUDvGS()
		{
		}

		[Token(Token = "0x600083C")]
		[Address(RVA = "0x1B02C00", Offset = "0x1AFEC00", Length = "0x58")]
		internal bool _0024JDSAgL(KeyValuePair<string, float> _1)
		{
			if ((string)_1 == _0024jtegQP)
			{
				return true;
			}
			float time = Time.time;
			IntPtr intPtr = default;
			float num = time - (float)(nint)intPtr;
			float num2 = num - 1.1422925E+09f;
			bool flag = num2 < 0f;
			bool flag2 = num2 == 0f;
			object obj = num ^ 0x44160000;
			object obj2 = num ^ num2;
			object obj3 = obj & obj2;
			bool flag3 = (nint)obj3 < 0;
			bool flag4 = flag == flag3;
			object obj4 = !flag2;
			return (byte)((flag4 & obj4) ? 1 : 0) != 0;
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000117")]
	private sealed class _0024TXSvXR
	{
		[Token(Token = "0x40009F7")]
		[FieldOffset(Offset = "0x10")]
		public RoomManager _0024gRVmQY;

		[Token(Token = "0x40009F8")]
		[FieldOffset(Offset = "0x18")]
		public int _0024BcaPPG;

		[Token(Token = "0x40009F9")]
		[FieldOffset(Offset = "0x20")]
		public Action<List<LobbyDetails>> _0024cqhJzJ;

		[Token(Token = "0x600083D")]
		[Address(RVA = "0x1B02C58", Offset = "0x1AFEC58", Length = "0x8")]
		public _0024TXSvXR()
		{
		}

		[Token(Token = "0x600083E")]
		[Address(RVA = "0x1B02C60", Offset = "0x1AFEC60", Length = "0xD0")]
		internal void _0024NmDHsX()
		{
			// not recovered: Unmanaged memory load: [3CDB0F0]
			object _ = 0;
			object obj = this + 32;
			Action<System.__Canon> _2 = (Action<System.__Canon>)obj;
			bool flag = obj == null;
			object obj2 = !flag;
			if (obj2 == null)
			{
				// not recovered: Unmanaged memory load: [3CDB008]
				object obj3 = 0;
				object obj4 = default;
				Action<System.__Canon> action = new Action<System.__Canon>(this, (IntPtr)obj4);
				// not recovered: Unmanaged memory load: [3CDB468]
				obj4 = 0;
				_0024cqhJzJ = (Action<List<LobbyDetails>>)action;
				// not recovered: Method not found @1833880
				_2 = action;
			}
			// not recovered: Unmanaged memory load: [v45 @ X23_v2-10]
			((RoomManager)0)._0024CLgepg((string)_, 1, 1u, (Action<List<LobbyDetails>>)_2);
		}

		[Token(Token = "0x600083F")]
		[Address(RVA = "0x1B02D30", Offset = "0x1AFED30", Length = "0x10C")]
		internal void _0024dYJHuH(List<LobbyDetails> _1)
		{
			RoomManager roomManager = _0024gRVmQY;
			if (_0024BcaPPG == roomManager._0024uaUlGp)
			{
				LobbyDetails lobbyDetails = roomManager._0024hAJfTE(_1, null);
				if (lobbyDetails != null)
				{
					string _2 = _0024gRVmQY._0024PWnMLr(lobbyDetails);
					_0024gRVmQY._0024RlHEAn(lobbyDetails, _2, _3: false, _4: false, _5: true);
				}
				else if (!_0024gRVmQY._0024QWfNAw(_1: true))
				{
					string _3 = _0024gRVmQY._0024UVaRuM();
					_0024gRVmQY._0024NTliDE(_3, _2: false, _3: true);
				}
			}
			else
			{
				_0024XfEIdA(_1);
			}
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000118")]
	private sealed class _0024CDjgnh
	{
		[Token(Token = "0x40009FA")]
		[FieldOffset(Offset = "0x10")]
		public int _0024EMaUkU;

		[Token(Token = "0x40009FB")]
		[FieldOffset(Offset = "0x18")]
		public RoomManager _0024akxNvh;

		[Token(Token = "0x6000840")]
		[Address(RVA = "0x1B02E3C", Offset = "0x1AFEE3C", Length = "0x8")]
		public _0024CDjgnh()
		{
		}

		[Token(Token = "0x6000841")]
		[Address(RVA = "0x1B02E44", Offset = "0x1AFEE44", Length = "0x50")]
		internal void _0024ZkxOMI(ref CreateDeviceIdCallbackInfo _1)
		{
			RoomManager roomManager = _0024akxNvh;
			if (_0024EMaUkU == roomManager._0024bmFZlz)
			{
				if (_1.ResultCode__BackingField == Result.Success || _1.ResultCode__BackingField == Result.DuplicateNotAllowed)
				{
					roomManager._0024LrlLmm(_0024EMaUkU);
				}
				else
				{
					roomManager._0024fGgbaN(_1.ResultCode__BackingField);
				}
			}
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000119")]
	private sealed class _0024olycII
	{
		[Token(Token = "0x40009FC")]
		[FieldOffset(Offset = "0x10")]
		public RoomManager _0024fTvbod;

		[Token(Token = "0x40009FD")]
		[FieldOffset(Offset = "0x18")]
		public int _0024FzUErO;

		[Token(Token = "0x40009FE")]
		[FieldOffset(Offset = "0x20")]
		public EOSManager.OnCreateConnectUserCallback _0024NgUpLa;

		[Token(Token = "0x6000842")]
		[Address(RVA = "0x1B02E94", Offset = "0x1AFEE94", Length = "0x8")]
		public _0024olycII()
		{
		}

		[Token(Token = "0x6000843")]
		[Address(RVA = "0x1B02E9C", Offset = "0x1AFEE9C", Length = "0x20C")]
		internal void _0024TOtzou(LoginCallbackInfo _1)
		{
			RoomManager roomManager = _0024fTvbod;
			if (_1.ResultCode__BackingField != Result.Success)
			{
				if (_0024FzUErO != roomManager._0024bmFZlz)
				{
					return;
				}
				if (_1.ResultCode__BackingField == Result.InvalidUser)
				{
					if (_1.ContinuanceToken__BackingField != null)
					{
						EOSManager.EOSSingleton instance = EOSManager.Instance;
						object obj = this + 32;
						EOSManager.OnCreateConnectUserCallback onCreateUserCallback = (EOSManager.OnCreateConnectUserCallback)obj;
						bool flag = obj == null;
						object obj2 = !flag;
						if (obj2 == null)
						{
							// not recovered: Unmanaged memory load: [3CD8810]
							object obj3 = 0;
							object obj4 = default;
							EOSManager.OnCreateConnectUserCallback onCreateConnectUserCallback = new EOSManager.OnCreateConnectUserCallback(this, (IntPtr)obj4);
							// not recovered: Unmanaged memory load: [3CDB470]
							obj4 = 0;
							_0024NgUpLa = onCreateConnectUserCallback;
							// not recovered: Method not found @1833880
							onCreateUserCallback = onCreateConnectUserCallback;
						}
						instance.CreateConnectUserWithContinuanceToken(_1.ContinuanceToken__BackingField, onCreateUserCallback);
						return;
					}
					roomManager = _0024fTvbod;
				}
				roomManager._0024fGgbaN(_1.ResultCode__BackingField);
				return;
			}
			if (_0024fTvbod._0024yOjqiO)
			{
				// not recovered: Unmanaged memory load: [3CD7478]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v150 @ X0_v18+98]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v261 @ X8_v13+2A]
				if ((nint)0 != 0)
				{
					return;
				}
			}
			object obj8 = _0024fTvbod + 144;
			obj8 = _1.LocalUserId__BackingField;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD7488]
			object obj9 = 0;
			object obj10 = _0024fTvbod + 72;
			obj10 = obj9;
			// not recovered: Method not found @1833880
		}

		[Token(Token = "0x6000844")]
		[Address(RVA = "0x1B030A8", Offset = "0x1AFF0A8", Length = "0x48")]
		internal void _0024Vtrwyt(CreateUserCallbackInfo _1)
		{
			RoomManager roomManager = _0024fTvbod;
			if (_0024FzUErO == roomManager._0024bmFZlz)
			{
				if (_1.ResultCode__BackingField != Result.Success)
				{
					roomManager._0024fGgbaN(_1.ResultCode__BackingField);
				}
				else
				{
					roomManager._0024LrlLmm(_0024FzUErO);
				}
			}
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200011A")]
	private sealed class _0024efMEvJ
	{
		[Token(Token = "0x40009FF")]
		[FieldOffset(Offset = "0x10")]
		public RoomManager _0024SwuwRQ;

		[Token(Token = "0x4000A00")]
		[FieldOffset(Offset = "0x18")]
		public int _0024HmRoiT;

		[Token(Token = "0x4000A01")]
		[FieldOffset(Offset = "0x20")]
		public Action<List<LobbyDetails>> _0024YSadKC;

		[Token(Token = "0x6000845")]
		[Address(RVA = "0x1B030F0", Offset = "0x1AFF0F0", Length = "0x8")]
		public _0024efMEvJ()
		{
		}

		[Token(Token = "0x6000846")]
		[Address(RVA = "0x1B030F8", Offset = "0x1AFF0F8", Length = "0xDC")]
		internal void _0024wxqpXj()
		{
			RoomManager roomManager = _0024SwuwRQ;
			// not recovered: Unmanaged memory load: [3CDB0E8]
			object _ = 0;
			object obj = this + 32;
			Action<System.__Canon> _2 = (Action<System.__Canon>)obj;
			bool flag = obj == null;
			object obj2 = !flag;
			if (obj2 == null)
			{
				// not recovered: Unmanaged memory load: [3CDB008]
				object obj3 = 0;
				object obj4 = default;
				Action<System.__Canon> action = new Action<System.__Canon>(this, (IntPtr)obj4);
				// not recovered: Unmanaged memory load: [3CDB478]
				obj4 = 0;
				_0024YSadKC = (Action<List<LobbyDetails>>)action;
				// not recovered: Method not found @1833880
				_2 = action;
			}
			uint _3 = (uint)(roomManager.spareSlots + 1);
			roomManager._0024CLgepg((string)_, 4, _3, (Action<List<LobbyDetails>>)_2);
		}

		[Token(Token = "0x6000847")]
		[Address(RVA = "0x1B031D4", Offset = "0x1AFF1D4", Length = "0x10C")]
		internal void _0024pVGwmw(List<LobbyDetails> _1)
		{
			RoomManager roomManager = _0024SwuwRQ;
			if (_0024HmRoiT == roomManager._0024uaUlGp)
			{
				LobbyDetails lobbyDetails = roomManager._0024hAJfTE(_1, null, (uint)roomManager.spareSlots);
				if (lobbyDetails != null)
				{
					string _2 = _0024SwuwRQ._0024PWnMLr(lobbyDetails);
					_0024SwuwRQ._0024RlHEAn(lobbyDetails, _2, _3: true);
				}
				else if (!_0024SwuwRQ._0024QWfNAw(_1: false))
				{
					string _3 = _0024SwuwRQ._0024UVaRuM();
					_0024SwuwRQ._0024NTliDE(_3, _2: true);
				}
			}
			else
			{
				_0024XfEIdA(_1);
			}
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200011B")]
	private sealed class _0024KGRdym
	{
		[Token(Token = "0x4000A02")]
		[FieldOffset(Offset = "0x10")]
		public RoomManager _0024pdBxAm;

		[Token(Token = "0x4000A03")]
		[FieldOffset(Offset = "0x18")]
		public Action<List<LobbyDetails>> _0024CpTZoP;

		[Token(Token = "0x4000A04")]
		[FieldOffset(Offset = "0x20")]
		public string _0024gBrNlB;

		[Token(Token = "0x4000A05")]
		[FieldOffset(Offset = "0x28")]
		public Predicate<LobbyDetails> _0024XgYQXT;

		[Token(Token = "0x6000848")]
		[Address(RVA = "0x1B032E0", Offset = "0x1AFF2E0", Length = "0x8")]
		public _0024KGRdym()
		{
		}

		[Token(Token = "0x6000849")]
		[Address(RVA = "0x1B032E8", Offset = "0x1AFF2E8", Length = "0x110")]
		internal void _0024XTkKxp(List<LobbyDetails> _1)
		{
			object obj = this + 40;
			Predicate<System.__Canon> match = (Predicate<System.__Canon>)obj;
			bool flag = obj == null;
			object obj2 = !flag;
			if (obj2 == null)
			{
				// not recovered: Unmanaged memory load: [3CDB2F8]
				object obj3 = 0;
				object obj4 = default;
				Predicate<System.__Canon> predicate = new Predicate<System.__Canon>(this, (IntPtr)obj4);
				// not recovered: Unmanaged memory load: [3CDB480]
				obj4 = 0;
				_0024XgYQXT = (Predicate<LobbyDetails>)predicate;
				// not recovered: Method not found @1833880
				match = predicate;
			}
			int num = ((List<System.__Canon>)(object)_1).RemoveAll(match);
			if (_1._size >= 1)
			{
				Action<List<LobbyDetails>> action = _0024CpTZoP;
				IntPtr method_code = ((Delegate)action).method_code;
				IntPtr method = ((Delegate)action).method;
				IntPtr invoke_impl = ((Delegate)action).invoke_impl;
				// not recovered: Indirect jump: v137 @ X3_v3 (System.IntPtr) (should have been resolved before IL gen)
			}
			// not recovered: Unmanaged memory load: [3CDB0E0]
			object _2 = 0;
			_0024pdBxAm._0024gHRXSN((string)_2, _0024gBrNlB, _3: true, _0024CpTZoP);
		}

		[Token(Token = "0x600084A")]
		[Address(RVA = "0x1B033F8", Offset = "0x1AFF3F8", Length = "0x70")]
		internal bool _0024ZpYtMT(LobbyDetails _1)
		{
			if ((object)_0024pdBxAm != null)
			{
				if (_0024pdBxAm._0024pGVUht(_1, out var _2) != 0)
				{
					if ((object)_0024pdBxAm == null)
					{
						goto IL_00e4;
					}
					if (!_0024pdBxAm._0024eGGBEG(_2))
					{
						return false;
					}
				}
				if ((object)_1 != null)
				{
					_1.Release();
					return true;
				}
			}
			goto IL_00e4;
			IL_00e4:
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200011C")]
	private sealed class _0024JuRrLn
	{
		[Token(Token = "0x4000A06")]
		[FieldOffset(Offset = "0x10")]
		public RoomManager _0024lugBig;

		[Token(Token = "0x4000A07")]
		[FieldOffset(Offset = "0x18")]
		public int _0024BzbLRL;

		[Token(Token = "0x4000A08")]
		[FieldOffset(Offset = "0x20")]
		public string _0024DdVxdx;

		[Token(Token = "0x600084B")]
		[Address(RVA = "0x1B03468", Offset = "0x1AFF468", Length = "0x8")]
		public _0024JuRrLn()
		{
		}

		[Token(Token = "0x600084C")]
		[Address(RVA = "0x1B03470", Offset = "0x1AFF470", Length = "0x4CC")]
		internal unsafe void _0024LjWGrx(List<LobbyDetails> _1)
		{
			bool flag = _1 == null;
			string _2 = null;
			nint num = default;
			Array array = (Array)num;
			LobbyDetails lobbyDetails2 = default;
			LobbyDetails lobbyDetails = lobbyDetails2;
			List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
			string text = (string)(object)_1;
			List<LobbyDetails> list = _1;
			if (flag)
			{
				goto IL_0a01;
			}
			// not recovered: Unmanaged memory load: [3CDB1D0]
			object _3 = 0;
			// not recovered: Unmanaged memory load: [3CDB0E0]
			object _4 = 0;
			// not recovered: Unmanaged memory load: [3CDB0E8]
			object obj = 0;
			List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_1).GetEnumerator();
			_2 = null;
			float num2 = 0f;
			List<System.__Canon>.Enumerator enumerator4 = default;
			List<System.__Canon>.Enumerator enumerator3 = enumerator4;
			list = null;
			object obj4 = default;
			NullReferenceException ex3 = default;
			while (enumerator.MoveNext())
			{
				RoomManager roomManager;
				LobbyDetails lobbyDetails3;
				bool flag3;
				float num6;
				int num8;
				string text2;
				int num4;
				if ((object)_0024lugBig != null)
				{
					uint num3 = _0024lugBig._0024pGVUht(lobbyDetails2, out _2);
					roomManager = _0024lugBig;
					bool flag2 = (object)_0024lugBig == null;
					num4 = 0;
					num = (nint)(&_2);
					lobbyDetails3 = lobbyDetails2;
					if (!flag2)
					{
						string _5 = _0024lugBig._0024IGntYT(lobbyDetails2, (string)_3);
						flag3 = _0024RcWYHz(_5);
						int num5 = _0024EUsahb((int)num3, _0024BzbLRL, (int)roomManager.maxPlayers, roomManager.spareSlots, (int)roomManager.comfyPlayers, flag3);
						bool flag4 = num5 <= 0;
						num6 = num5;
						if (!flag4)
						{
							float num7 = UnityEngine.Random.Range(0f, 8f);
							num6 = num7 + (float)num5;
							enumerator3 = (List<System.__Canon>.Enumerator)num7;
						}
						if ((int)num3 > _0024BzbLRL)
						{
							num8 = (int)roomManager.maxPlayers;
							text2 = (string)_0024BzbLRL;
							goto IL_0287;
						}
						bool flag5 = num3 != (uint)_0024BzbLRL;
						num4 = roomManager.spareSlots;
						num = (int)roomManager.maxPlayers;
						lobbyDetails3 = (LobbyDetails)_0024BzbLRL;
						if (!flag5)
						{
							text2 = _0024DdVxdx;
							int num9 = string.CompareOrdinal(_2, _0024DdVxdx);
							int num10 = num9 >> 31;
							bool flag6 = num10 == 0;
							num8 = 0;
							num4 = roomManager.spareSlots;
							num = unchecked((nint)null);
							lobbyDetails3 = (LobbyDetails)(object)_0024DdVxdx;
							if (!flag6)
							{
								goto IL_0287;
							}
						}
						goto IL_0bb5;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
					lobbyDetails3 = null;
				}
				NullReferenceException ex2 = new NullReferenceException();
				goto IL_09a9;
				IL_0287:
				bool flag7 = !(num6 > num2);
				num4 = roomManager.spareSlots;
				num = num8;
				lobbyDetails3 = (LobbyDetails)(object)text2;
				object obj2;
				int comfyPlayers;
				bool flag11;
				if (!flag7)
				{
					bool flag8 = _2 != _0024DdVxdx;
					bool flag9 = !flag8;
					num4 = roomManager.spareSlots;
					num = unchecked((nint)null);
					lobbyDetails3 = (LobbyDetails)(object)_0024DdVxdx;
					if (!flag9)
					{
						bool flag10 = (object)_0024lugBig == null;
						obj2 = 0;
						comfyPlayers = (int)roomManager.comfyPlayers;
						flag11 = flag3;
						num4 = roomManager.spareSlots;
						num = unchecked((nint)null);
						lobbyDetails3 = (LobbyDetails)(object)_0024DdVxdx;
						if (flag10)
						{
							goto IL_09b7;
						}
						bool flag12 = _0024lugBig._0024eGGBEG(_2);
						bool flag13 = !flag12;
						object obj3 = !flag13;
						num4 = roomManager.spareSlots;
						num = unchecked((nint)null);
						lobbyDetails3 = (LobbyDetails)(object)_2;
						if (obj3 == null)
						{
							bool flag14 = (object)_0024lugBig == null;
							obj2 = 0;
							comfyPlayers = (int)roomManager.comfyPlayers;
							flag11 = flag3;
							num4 = roomManager.spareSlots;
							array = null;
							text = _2;
							if (flag14)
							{
								goto IL_09d5;
							}
							string text3 = _0024lugBig._0024IGntYT(lobbyDetails2, (string)_4);
							text = (string)obj;
							bool flag15 = text3 == (string)obj;
							bool flag16 = !flag15;
							num4 = 0;
							num = unchecked((nint)null);
							lobbyDetails3 = (LobbyDetails)obj;
							if (!flag16)
							{
								bool flag17 = (object)_0024lugBig == null;
								obj2 = 0;
								comfyPlayers = (int)roomManager.comfyPlayers;
								flag11 = flag3;
								num4 = 0;
								array = null;
								lobbyDetails = null;
								enumerator = enumerator4;
								obj4 = 0;
								ex3 = (NullReferenceException)(&enumerator);
								if (flag17)
								{
									goto IL_0a0f;
								}
								string text4 = _0024lugBig._0024PWnMLr(lobbyDetails2);
								num4 = 0;
								num = unchecked((nint)null);
								num2 = num6;
								lobbyDetails3 = lobbyDetails2;
								list = (List<LobbyDetails>)(object)text4;
							}
						}
					}
				}
				goto IL_0bb5;
				IL_09a9:
				NullReferenceException ex4 = new NullReferenceException();
				goto IL_09b7;
				IL_09b7:
				NullReferenceException ex5 = new NullReferenceException();
				array = (Array)num;
				text = (string)(object)lobbyDetails3;
				goto IL_09d5;
				IL_09d5:
				NullReferenceException ex6 = new NullReferenceException();
				lobbyDetails = null;
				enumerator = enumerator4;
				obj4 = 0;
				ex3 = (NullReferenceException)(&enumerator);
				goto IL_0a01;
				IL_0bb5:
				bool flag18 = (object)lobbyDetails2 == null;
				obj2 = 0;
				comfyPlayers = (int)roomManager.comfyPlayers;
				flag11 = flag3;
				if (!flag18)
				{
					lobbyDetails2.Release();
					obj2 = 0;
					comfyPlayers = (int)roomManager.comfyPlayers;
					flag11 = flag3;
					continue;
				}
				goto IL_09a9;
			}
			// not recovered: Method not found @277284C
			array = (Array)num;
			lobbyDetails = null;
			enumerator = enumerator4;
			obj4 = 0;
			text = null;
			ex3 = (NullReferenceException)(&enumerator);
			NullReferenceException ex7 = (NullReferenceException)(&enumerator);
			object obj5 = 9;
			goto IL_0c3d;
			IL_0c3d:
			bool flag19 = (object)lobbyDetails == null;
			object obj6 = !flag19;
			if (obj6 == null)
			{
				if ((nint)obj5 != 9)
				{
					bool flag20 = obj5 == null;
					object obj7 = !flag20;
					if (obj7 != null)
					{
						return;
					}
				}
				if (!_0024EbBQxN((string)(object)list))
				{
					return;
				}
				RoomManager roomManager2 = _0024lugBig;
				bool flag21 = (object)_0024lugBig == null;
				text = null;
				if (!flag21)
				{
					text = _0024DdVxdx;
					bool flag22 = roomManager2._0024zmtAXF != _0024DdVxdx;
					bool flag23 = !flag22;
					object obj8 = !flag23;
					if (obj8 != null)
					{
						return;
					}
					RoomManager roomManager3 = _0024lugBig;
					bool flag24 = (object)_0024lugBig == null;
					array = null;
					if (!flag24)
					{
						bool flag25 = (byte)(~(roomManager3._0024EeLtfN ? 1u : 0u)) != 0;
						object obj9 = !flag25;
						if (obj9 != null || !_0024lugBig._0024jOehAC)
						{
							return;
						}
						RoomManager roomManager4 = _0024lugBig;
						bool flag26 = (object)_0024lugBig == null;
						array = null;
						text = null;
						if (!flag26)
						{
							if (roomManager4._0024XAnCoK > roomManager4.smallRoom)
							{
								return;
							}
							// not recovered: Method not found @1A18DE4
							UnityEngine.Object obj10 = default;
							if (!obj10)
							{
								return;
							}
							Encoding aSCII = Encoding.ASCII;
							bool flag27 = aSCII == null;
							array = null;
							text = null;
							if (!flag27)
							{
								nint num11 = (nint)aSCII;
								// not recovered: Unmanaged memory load: [v248 @ X8_v15 (Il2CppClass<System.Text.Encoding>)+248]
								array = (Array)0;
								// not recovered: Indirect call: [v248 @ X8_v15 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
								Array array2 = default;
								bool flag28 = array2 == null;
								text = (string)(object)list;
								if (!flag28)
								{
									// not recovered: Unmanaged memory load: [3CD48C8]
									object obj11 = 0;
									// not recovered: Unmanaged memory load: [v229 @ X0_v19 (System.Array)+18]
									text = (string)((nint)0 + (nint)1);
									// not recovered: Unknown call target operand: "SzArrayNew"
									Array array3 = default;
									if (array3 != null)
									{
										// not recovered: Unmanaged memory load: [v230 @ X0_v21 (System.Array)+18]
										if ((nint)0 == 0)
										{
											goto IL_0a2c;
										}
										_ = 54;
										// not recovered: Unmanaged memory load: [v229 @ X0_v19 (System.Array)+18]
										int comfyPlayers = 0;
										// not recovered: Unmanaged memory load: [v229 @ X0_v19 (System.Array)+18]
										Buffer.BlockCopy(array2, 0, array3, 1, 0);
										bool flag29 = (object)obj10 == null;
										bool flag11 = false;
										int num4 = 1;
										array = array3;
										text = null;
										if (!flag29)
										{
											// not recovered: Unmanaged memory load: [v230 @ X0_v21 (System.Array)+18]
											((PlayerNetwork)obj10)._0024JyIUcS((byte[])array3, 0, true);
											bool flag30 = (object)_0024lugBig == null;
											comfyPlayers = 0;
											flag11 = false;
											num4 = 1;
											// not recovered: Unmanaged memory load: [v230 @ X0_v21 (System.Array)+18]
											array = (Array)0;
											text = (string)(object)array3;
											if (!flag30)
											{
												_0024lugBig._0024CyxDCr((string)(object)list, 1f);
												return;
											}
										}
									}
								}
							}
						}
					}
				}
				goto IL_0a01;
			}
			goto IL_0a1d;
			IL_0a1d:
			// not recovered: Method not found @186C100
			goto IL_0a2c;
			IL_0a2c:
			IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
			object obj12;
			IndexOutOfRangeException ex9;
			if ((nint)text == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				lobbyDetails = (LobbyDetails)1;
				obj12 = obj4;
			}
			else
			{
				bool flag31 = (nint)text != 1;
				ex9 = ex8;
				if (flag31)
				{
					goto IL_0c1a;
				}
				// not recovered: Method not found @3AE3D70
				object obj13 = default;
				obj12 = obj13;
				// not recovered: Method not found @3AE3D80
				obj4 = obj13;
			}
			// not recovered: Method not found @277284C
			bool flag32 = obj12 == null;
			object obj14 = !flag32;
			if (obj14 == null)
			{
				text = null;
				ex7 = ex3;
				obj5 = 0;
				goto IL_0c3d;
			}
			OutOfMemoryException ex10 = new OutOfMemoryException();
			text = null;
			ex9 = (IndexOutOfRangeException)(object)ex10;
			goto IL_0c1a;
			IL_0a01:
			NullReferenceException ex11 = new NullReferenceException();
			goto IL_0a0f;
			IL_0c1a:
			// not recovered: Method not found @15D4A5C
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0a0f:
			ex7 = new NullReferenceException();
			goto IL_0a1d;
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200011D")]
	private sealed class _0024tVPlZM
	{
		[Token(Token = "0x4000A09")]
		[FieldOffset(Offset = "0x10")]
		public int _0024lgsGxK;

		[Token(Token = "0x4000A0A")]
		[FieldOffset(Offset = "0x18")]
		public RoomManager _0024XNztQK;

		[Token(Token = "0x4000A0B")]
		[FieldOffset(Offset = "0x20")]
		public string _0024vcjdTS;

		[Token(Token = "0x4000A0C")]
		[FieldOffset(Offset = "0x28")]
		public string _0024YRJEHg;

		[Token(Token = "0x600084D")]
		[Address(RVA = "0x1B0393C", Offset = "0x1AFF93C", Length = "0x8")]
		public _0024tVPlZM()
		{
		}

		[Token(Token = "0x600084E")]
		[Address(RVA = "0x1B03944", Offset = "0x1AFF944", Length = "0x310")]
		internal unsafe void _0024juDyiX(List<LobbyDetails> _1)
		{
			// not recovered: Unmanaged memory load: [3CDB488]
			object obj = 0;
			object obj2 = new object();
			bool flag = obj2 == null;
			LobbyDetails lobbyDetails2 = default;
			LobbyDetails lobbyDetails = lobbyDetails2;
			List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
			_0024tVPlZM obj3 = null;
			_0024tVPlZM obj4 = this;
			Action action = (Action)66646016;
			object obj8 = default;
			NullReferenceException ex3 = default;
			object obj9;
			NullReferenceException ex4;
			if (!flag)
			{
				object obj5 = obj2 + 24;
				obj5 = this;
				// not recovered: Method not found @1833880
				RoomManager roomManager = _0024XNztQK;
				bool flag2 = (object)_0024XNztQK == null;
				lobbyDetails = lobbyDetails2;
				enumerator = (List<System.__Canon>.Enumerator)0;
				obj3 = this;
				obj4 = this;
				action = (Action)66646016;
				if (!flag2)
				{
					if (_0024lgsGxK != roomManager._0024uaUlGp)
					{
						_0024XfEIdA(_1);
						return;
					}
					action = (Action)(obj2 + 16);
					action = (Action)0;
					// not recovered: Method not found @1833880
					bool flag3 = _1 == null;
					lobbyDetails = lobbyDetails2;
					enumerator = (List<System.__Canon>.Enumerator)0;
					obj3 = null;
					obj4 = this;
					if (!flag3)
					{
						List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_1).GetEnumerator();
						// not recovered: Unmanaged memory load: [3CDB0E0]
						object _2 = 0;
						// not recovered: Unmanaged memory load: [3CDB0E8]
						object obj6 = 0;
						List<System.__Canon>.Enumerator enumerator3 = default;
						List<System.__Canon>.Enumerator enumerator4;
						while (enumerator.MoveNext())
						{
							bool flag4 = (Handle)(object)action == null;
							bool flag5 = !flag4;
							nint num = unchecked((nint)null);
							Handle handle = null;
							if (!flag5)
							{
								bool flag6 = (object)_0024XNztQK == null;
								num = unchecked((nint)null);
								obj3 = null;
								if (flag6)
								{
									goto IL_0441;
								}
								string text = _0024XNztQK._0024IGntYT(lobbyDetails2, (string)_2);
								bool flag7 = text == (string)obj6;
								bool flag8 = !flag7;
								object obj7 = 0;
								num = unchecked((nint)null);
								handle = (Handle)obj6;
								if (!flag8)
								{
									action = (Action)(object)lobbyDetails2;
									// not recovered: Method not found @1833880
									obj7 = 0;
									num = unchecked((nint)null);
									continue;
								}
							}
							if ((object)lobbyDetails2 != null)
							{
								lobbyDetails2.Release();
								continue;
							}
							NullReferenceException ex = new NullReferenceException();
							obj3 = (_0024tVPlZM)(object)handle;
							goto IL_0441;
							IL_0441:
							NullReferenceException ex2 = new NullReferenceException();
							lobbyDetails = null;
							obj8 = 0;
							enumerator = enumerator3;
							enumerator4 = enumerator3;
							ex3 = (NullReferenceException)(&enumerator);
							obj4 = this;
							goto IL_047a;
						}
						// not recovered: Method not found @277284C
						lobbyDetails = null;
						obj8 = 0;
						enumerator = enumerator3;
						enumerator4 = enumerator3;
						ex3 = (NullReferenceException)(&enumerator);
						obj3 = null;
						ex4 = (NullReferenceException)(&enumerator);
						obj4 = this;
						obj9 = 6;
						goto IL_063e;
					}
				}
			}
			goto IL_047a;
			IL_047a:
			ex4 = new NullReferenceException();
			goto IL_0488;
			IL_063e:
			bool flag9 = (object)lobbyDetails == null;
			object obj10 = !flag9;
			if (obj10 == null)
			{
				if ((nint)obj9 != 6)
				{
					bool flag10 = obj9 == null;
					object obj11 = !flag10;
					if (obj11 != null)
					{
						return;
					}
				}
				if ((Handle)(object)action == null)
				{
					bool flag11 = (object)obj4._0024XNztQK == null;
					nint num = unchecked((nint)null);
					obj3 = null;
					if (!flag11)
					{
						obj4._0024XNztQK._0024rLgniB(obj4._0024vcjdTS);
						return;
					}
				}
				else
				{
					bool flag12 = (object)obj4._0024XNztQK == null;
					nint num = unchecked((nint)null);
					obj3 = null;
					if (!flag12)
					{
						obj4._0024XNztQK._0024SiVBHT();
						// not recovered: Unmanaged memory load: [3CD4898]
						object obj12 = 0;
						obj4 = (_0024tVPlZM)(object)obj4._0024XNztQK;
						object obj13 = default;
						Action action2 = new Action(obj2, (IntPtr)obj13);
						// not recovered: Unmanaged memory load: [3CDB490]
						obj13 = 0;
						bool flag13 = (object)obj4._0024XNztQK == null;
						object obj7 = 0;
						num = (nint)obj13;
						obj3 = (_0024tVPlZM)obj2;
						action = action2;
						if (!flag13)
						{
							obj4._0024XNztQK._0024YSeaJC(action2);
							return;
						}
					}
				}
				goto IL_047a;
			}
			goto IL_0488;
			IL_061b:
			// not recovered: Method not found @15D4A5C
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0488:
			// not recovered: Method not found @186C100
			object obj14;
			OutOfMemoryException ex5;
			if ((nint)obj3 == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				lobbyDetails = (LobbyDetails)1;
				obj14 = obj8;
			}
			else
			{
				bool flag14 = (nint)obj3 != 1;
				OutOfMemoryException ex6 = default;
				ex5 = ex6;
				if (flag14)
				{
					goto IL_061b;
				}
				// not recovered: Method not found @3AE3D70
				object obj15 = default;
				obj14 = obj15;
				// not recovered: Method not found @3AE3D80
				obj8 = obj15;
			}
			// not recovered: Method not found @277284C
			bool flag15 = obj14 == null;
			object obj16 = !flag15;
			if (obj16 == null)
			{
				obj3 = null;
				ex4 = ex3;
				obj9 = 0;
				goto IL_063e;
			}
			OutOfMemoryException ex7 = new OutOfMemoryException();
			obj3 = null;
			ex5 = ex7;
			goto IL_061b;
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200011F")]
	private sealed class _0024GmKCYC
	{
		[Token(Token = "0x4000A0F")]
		[FieldOffset(Offset = "0x10")]
		public int _0024kEaIKW;

		[Token(Token = "0x4000A10")]
		[FieldOffset(Offset = "0x18")]
		public RoomManager _0024TmZZhn;

		[Token(Token = "0x4000A11")]
		[FieldOffset(Offset = "0x20")]
		public string _0024kBaPHD;

		[Token(Token = "0x4000A12")]
		[FieldOffset(Offset = "0x28")]
		public bool _0024JUebkH;

		[Token(Token = "0x4000A13")]
		[FieldOffset(Offset = "0x30")]
		public string _0024vgjxzG;

		[Token(Token = "0x4000A14")]
		[FieldOffset(Offset = "0x38")]
		public string _0024YSNPPe;

		[Token(Token = "0x4000A15")]
		[FieldOffset(Offset = "0x40")]
		public bool _0024arCvAG;

		[Token(Token = "0x6000851")]
		[Address(RVA = "0x1B03CAC", Offset = "0x1AFFCAC", Length = "0x8")]
		public _0024GmKCYC()
		{
		}

		[Token(Token = "0x6000852")]
		[Address(RVA = "0x1B03CB4", Offset = "0x1AFFCB4", Length = "0x538")]
		internal unsafe void _0024UtVmpV(List<LobbyDetails> _1)
		{
			// not recovered: Unmanaged memory load: [3CDB498]
			object obj = 0;
			object obj2 = new object();
			bool flag = obj2 == null;
			string _2 = null;
			LobbyDetails lobbyDetails2 = default;
			LobbyDetails lobbyDetails = lobbyDetails2;
			List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
			_0024GmKCYC obj3 = null;
			_0024GmKCYC obj4 = this;
			Action action = (Action)66646016;
			object obj7 = default;
			NullReferenceException ex = default;
			NullReferenceException ex5;
			if (!flag)
			{
				object obj5 = obj2 + 32;
				obj5 = this;
				// not recovered: Method not found @1833880
				RoomManager roomManager = _0024TmZZhn;
				bool flag2 = (object)_0024TmZZhn == null;
				_2 = null;
				lobbyDetails = lobbyDetails2;
				enumerator = (List<System.__Canon>.Enumerator)0;
				obj3 = this;
				obj4 = this;
				action = (Action)66646016;
				if (!flag2)
				{
					int num = roomManager._0024uaUlGp;
					if (_0024kEaIKW == roomManager._0024uaUlGp)
					{
						bool flag3 = roomManager._0024zmtAXF != _0024kBaPHD;
						bool flag4 = !flag3;
						nint num2 = unchecked((nint)null);
						if (flag4)
						{
							action = (Action)(obj2 + 16);
							action = (Action)0;
							// not recovered: Method not found @1833880
							bool flag5 = _1 == null;
							_2 = null;
							lobbyDetails = lobbyDetails2;
							enumerator = (List<System.__Canon>.Enumerator)0;
							num2 = unchecked((nint)null);
							obj3 = null;
							obj4 = this;
							if (!flag5)
							{
								List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_1).GetEnumerator();
								// not recovered: Unmanaged memory load: [3CDB1D0]
								object _3 = 0;
								_2 = null;
								num2 = unchecked((nint)null);
								uint num3 = 0u;
								List<System.__Canon>.Enumerator enumerator3 = default;
								List<System.__Canon>.Enumerator enumerator4;
								while (enumerator.MoveNext())
								{
									if ((object)_0024TmZZhn != null)
									{
										uint num4 = _0024TmZZhn._0024pGVUht(lobbyDetails2, out _2);
										int num5;
										LobbyDetails lobbyDetails3;
										if ((int)num4 > 1)
										{
											num5 = 1;
											num2 = (nint)(&_2);
											lobbyDetails3 = lobbyDetails2;
										}
										else if (num4 == 1)
										{
											int num6 = string.CompareOrdinal(_2, _0024kBaPHD);
											num5 = num6 >> 31;
											num2 = unchecked((nint)null);
											lobbyDetails3 = (LobbyDetails)(object)_0024kBaPHD;
										}
										else
										{
											num5 = 0;
											num2 = (nint)(&_2);
											lobbyDetails3 = lobbyDetails2;
										}
										bool flag6 = (byte)(~(_0024JUebkH ? 1u : 0u)) != 0;
										int num7 = 0;
										int num8 = (int)num2;
										int num9 = (int)lobbyDetails3;
										uint num10 = num4;
										if (!flag6)
										{
											RoomManager roomManager2 = _0024TmZZhn;
											bool flag7 = (object)_0024TmZZhn == null;
											num7 = 0;
											obj3 = (_0024GmKCYC)(object)lobbyDetails3;
											if (flag7)
											{
												goto IL_0a38;
											}
											string _4 = _0024TmZZhn._0024IGntYT(lobbyDetails2, (string)_3);
											bool _5 = _0024RcWYHz(_4);
											int num11 = _0024EUsahb((int)num4, 1, (int)roomManager2.maxPlayers, roomManager2.spareSlots, (int)roomManager2.comfyPlayers, _5);
											num7 = roomManager2.spareSlots;
											num8 = (int)roomManager2.maxPlayers;
											num9 = 1;
											num10 = (uint)num11;
										}
										bool flag8 = num5 == 0;
										num2 = num8;
										string text = (string)num9;
										if (!flag8)
										{
											bool flag9 = (int)num10 <= (int)num3;
											num2 = num8;
											text = (string)num9;
											if (!flag9)
											{
												text = _0024kBaPHD;
												bool flag10 = _2 == _0024kBaPHD;
												bool flag11 = !flag10;
												object obj6 = !flag11;
												num2 = unchecked((nint)null);
												if (obj6 == null)
												{
													bool flag12 = (object)_0024TmZZhn == null;
													lobbyDetails = null;
													enumerator = enumerator3;
													obj7 = 0;
													enumerator4 = enumerator3;
													ex = (NullReferenceException)(&enumerator);
													num2 = unchecked((nint)null);
													obj3 = (_0024GmKCYC)(object)_0024kBaPHD;
													obj4 = this;
													if (flag12)
													{
														goto IL_0a80;
													}
													bool flag13 = _0024TmZZhn._0024eGGBEG(_2);
													bool flag14 = !flag13;
													object obj8 = !flag14;
													num2 = unchecked((nint)null);
													text = _2;
													if (obj8 == null)
													{
														bool flag15 = (object)_0024TmZZhn == null;
														lobbyDetails = null;
														enumerator = enumerator3;
														obj7 = 0;
														enumerator4 = enumerator3;
														ex = (NullReferenceException)(&enumerator);
														num2 = unchecked((nint)null);
														obj3 = (_0024GmKCYC)(object)_2;
														obj4 = this;
														if (flag15)
														{
															goto IL_0a8e;
														}
														// not recovered: Unmanaged memory load: [3CDB0E0]
														object _6 = 0;
														string text2 = _0024TmZZhn._0024IGntYT(lobbyDetails2, (string)_6);
														text = _0024vgjxzG;
														bool flag16 = text2 != _0024vgjxzG;
														bool flag17 = !flag16;
														num7 = 0;
														num2 = unchecked((nint)null);
														if (flag17)
														{
															if ((Handle)(object)action != null)
															{
																bool flag18 = action == null;
																num7 = 0;
																lobbyDetails = null;
																enumerator = enumerator3;
																obj7 = 0;
																enumerator4 = enumerator3;
																ex = (NullReferenceException)(&enumerator);
																num2 = unchecked((nint)null);
																obj3 = null;
																obj4 = this;
																if (flag18)
																{
																	goto IL_0aab;
																}
																((LobbyDetails)(object)action).Release();
															}
															action = (Action)(object)lobbyDetails2;
															// not recovered: Method not found @1833880
															num7 = 0;
															num2 = unchecked((nint)null);
															num3 = num10;
															continue;
														}
													}
												}
											}
										}
										bool flag19 = (object)lobbyDetails2 == null;
										obj3 = (_0024GmKCYC)(object)text;
										if (!flag19)
										{
											lobbyDetails2.Release();
											continue;
										}
									}
									else
									{
										NullReferenceException ex2 = new NullReferenceException();
										obj3 = null;
									}
									NullReferenceException ex3 = new NullReferenceException();
									goto IL_0a38;
									IL_0a38:
									NullReferenceException ex4 = new NullReferenceException();
									lobbyDetails = null;
									enumerator = enumerator3;
									obj7 = 0;
									enumerator4 = enumerator3;
									ex = (NullReferenceException)(&enumerator);
									obj4 = this;
									goto IL_0a72;
								}
								// not recovered: Method not found @277284C
								lobbyDetails = null;
								enumerator = enumerator3;
								obj7 = 0;
								enumerator4 = enumerator3;
								ex = (NullReferenceException)(&enumerator);
								obj3 = null;
								ex5 = (NullReferenceException)(&enumerator);
								obj4 = this;
								goto IL_071b;
							}
							goto IL_0a72;
						}
					}
					_0024XfEIdA(_1);
					obj4 = (_0024GmKCYC)(object)_0024TmZZhn;
					bool flag20 = (object)_0024TmZZhn == null;
					_2 = null;
					lobbyDetails = lobbyDetails2;
					enumerator = (List<System.__Canon>.Enumerator)0;
					obj3 = null;
					action = (Action)66646016;
					if (!flag20)
					{
						bool flag21 = _0024TmZZhn._0024WGppCI;
						bool flag22 = !flag21;
						object obj9 = !flag22;
						object obj10 = ~obj9;
						object _7;
						if (obj10 == null)
						{
							// not recovered: Unmanaged memory load: [3CDB0D8]
							_7 = 0;
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD7488]
							_7 = 0;
						}
						((RoomManager)(object)obj4)._0024rLgniB((string)_7);
						return;
					}
				}
			}
			goto IL_0a72;
			IL_0a72:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_0a80;
			IL_0a9c:
			// not recovered: Method not found @186C100
			goto IL_0aab;
			IL_0a80:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_0a8e;
			IL_071b:
			bool flag23 = (object)lobbyDetails == null;
			object obj11 = !flag23;
			if (obj11 == null)
			{
				if ((Handle)(object)action == null)
				{
					bool flag24 = (object)obj4._0024TmZZhn == null;
					nint num2 = unchecked((nint)null);
					obj3 = null;
					if (!flag24)
					{
						obj4._0024TmZZhn._0024rLgniB(obj4._0024YSNPPe);
						return;
					}
				}
				else
				{
					bool flag25 = (object)obj4._0024TmZZhn == null;
					nint num2 = unchecked((nint)null);
					obj3 = null;
					if (!flag25)
					{
						RoomManager roomManager3 = obj4._0024TmZZhn;
						// not recovered: Unmanaged memory load: [v61 @ X0_v3 (System.Object)+10]
						string text3 = roomManager3._0024PWnMLr((LobbyDetails)0);
						action = (Action)(obj2 + 24);
						action = (Action)(object)text3;
						// not recovered: Method not found @1833880
						bool flag26 = (object)obj4._0024TmZZhn == null;
						num2 = unchecked((nint)null);
						obj3 = (_0024GmKCYC)(object)text3;
						if (!flag26)
						{
							obj4._0024TmZZhn._0024SiVBHT();
							// not recovered: Unmanaged memory load: [3CDB2D8]
							object obj12 = 0;
							string text4 = (string)obj12 + (string)(object)action;
							bool flag27 = (object)obj4._0024TmZZhn == null;
							num2 = unchecked((nint)null);
							obj3 = (_0024GmKCYC)(object)action;
							if (!flag27)
							{
								object obj13 = obj4._0024TmZZhn + 72;
								obj13 = text4;
								// not recovered: Method not found @1833880
								RoomManager roomManager4 = obj4._0024TmZZhn;
								bool flag28 = (object)obj4._0024TmZZhn == null;
								num2 = unchecked((nint)null);
								obj3 = (_0024GmKCYC)(object)text4;
								if (!flag28)
								{
									roomManager4._0024WnHxMn = obj4._0024JUebkH;
									RoomManager roomManager5 = obj4._0024TmZZhn;
									bool flag29 = (object)obj4._0024TmZZhn == null;
									num2 = unchecked((nint)null);
									obj3 = (_0024GmKCYC)(object)text4;
									if (!flag29)
									{
										// not recovered: Unmanaged memory load: [3CD4898]
										int num = 0;
										roomManager5._0024KsxFcP = obj4._0024arCvAG;
										obj4 = (_0024GmKCYC)(object)obj4._0024TmZZhn;
										object obj14 = default;
										Action action2 = new Action(obj2, (IntPtr)obj14);
										// not recovered: Unmanaged memory load: [3CDB4A0]
										obj14 = 0;
										bool flag30 = (object)obj4._0024TmZZhn == null;
										int num7 = 0;
										num2 = (nint)obj14;
										obj3 = (_0024GmKCYC)obj2;
										action = action2;
										if (!flag30)
										{
											obj4._0024TmZZhn._0024YSeaJC(action2);
											return;
										}
									}
								}
							}
						}
					}
				}
				goto IL_0a72;
			}
			goto IL_0a9c;
			IL_0c71:
			// not recovered: Method not found @15D4A5C
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0aab:
			NullReferenceException ex8 = new NullReferenceException();
			object obj15;
			NullReferenceException ex9;
			if ((nint)obj3 == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				lobbyDetails = (LobbyDetails)1;
				obj15 = obj7;
			}
			else
			{
				bool flag31 = (nint)obj3 != 1;
				ex9 = ex8;
				if (flag31)
				{
					goto IL_0c71;
				}
				// not recovered: Method not found @3AE3D70
				object obj16 = default;
				obj15 = obj16;
				// not recovered: Method not found @3AE3D80
				obj7 = obj16;
			}
			// not recovered: Method not found @277284C
			bool flag32 = obj15 == null;
			obj3 = null;
			ex5 = ex;
			if (flag32)
			{
				goto IL_071b;
			}
			OutOfMemoryException ex10 = new OutOfMemoryException();
			obj3 = null;
			ex9 = (NullReferenceException)(object)ex10;
			goto IL_0c71;
			IL_0a8e:
			ex5 = new NullReferenceException();
			goto IL_0a9c;
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000121")]
	private sealed class _0024MMQNiL
	{
		[Token(Token = "0x4000A19")]
		[FieldOffset(Offset = "0x10")]
		public RoomManager _0024jAuSue;

		[Token(Token = "0x4000A1A")]
		[FieldOffset(Offset = "0x18")]
		public uint _0024ZYTqWZ;

		[Token(Token = "0x6000855")]
		[Address(RVA = "0x1B04248", Offset = "0x1B00248", Length = "0x8")]
		public _0024MMQNiL()
		{
		}

		[Token(Token = "0x6000856")]
		[Address(RVA = "0x1B04250", Offset = "0x1B00250", Length = "0x20")]
		internal bool _0024ASpCKe(LobbyDetails _1)
		{
			if ((object)_0024jAuSue != null)
			{
				return _0024jAuSue._0024wbznoE(_1, _0024ZYTqWZ);
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}

		[Token(Token = "0x6000857")]
		[Address(RVA = "0x1B04270", Offset = "0x1B00270", Length = "0x54")]
		internal bool _0024MyeRkG(LobbyDetails _1)
		{
			if ((object)_0024jAuSue != null)
			{
				bool flag = _0024jAuSue._0024wbznoE(_1, _0024ZYTqWZ);
				bool flag2 = !flag;
				object obj = !flag2;
				if (obj == null)
				{
					if ((object)_1 == null)
					{
						goto IL_00a9;
					}
					_1.Release();
				}
				object obj2 = !flag;
				return (byte)(1 & obj2) != 0;
			}
			goto IL_00a9;
			IL_00a9:
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000122")]
	private sealed class _0024jDHXVI
	{
		[Token(Token = "0x4000A1B")]
		[FieldOffset(Offset = "0x10")]
		public RoomManager _0024FyGboV;

		[Token(Token = "0x4000A1C")]
		[FieldOffset(Offset = "0x18")]
		public string _0024UdZMbb;

		[Token(Token = "0x4000A1D")]
		[FieldOffset(Offset = "0x20")]
		public int _0024GsQJAD;

		[Token(Token = "0x6000858")]
		[Address(RVA = "0x1B042C4", Offset = "0x1B002C4", Length = "0x8")]
		public _0024jDHXVI()
		{
		}

		[Token(Token = "0x6000859")]
		[Address(RVA = "0x1B042CC", Offset = "0x1B002CC", Length = "0x28")]
		internal void _0024KBiAkr()
		{
			_0024FyGboV._0024UDDZPD(_0024UdZMbb, _0024GsQJAD, 1);
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000123")]
	private sealed class _0024DVwybK
	{
		[Token(Token = "0x4000A1E")]
		[FieldOffset(Offset = "0x10")]
		public int _0024gJjATG;

		[Token(Token = "0x4000A1F")]
		[FieldOffset(Offset = "0x18")]
		public RoomManager _0024SECsbI;

		[Token(Token = "0x4000A20")]
		[FieldOffset(Offset = "0x20")]
		public string _0024NCNYIT;

		[Token(Token = "0x4000A21")]
		[FieldOffset(Offset = "0x28")]
		public int _0024jwuUnv;

		[Token(Token = "0x4000A22")]
		[FieldOffset(Offset = "0x30")]
		public Action _0024SxnTUh;

		[Token(Token = "0x600085A")]
		[Address(RVA = "0x1B042F4", Offset = "0x1B002F4", Length = "0x8")]
		public _0024DVwybK()
		{
		}

		[Token(Token = "0x600085B")]
		[Address(RVA = "0x1B042FC", Offset = "0x1B002FC", Length = "0x594")]
		internal unsafe void _0024zjbSvB(List<LobbyDetails> _1)
		{
			RoomManager roomManager = _0024SECsbI;
			bool flag = (object)_0024SECsbI == null;
			LobbyDetails lobbyDetails2 = default;
			LobbyDetails lobbyDetails = lobbyDetails2;
			List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			Handle handle = default;
			object obj22 = default;
			NullReferenceException ex = default;
			bool flag20 = default;
			object obj23;
			Handle handle2;
			List<LobbyDetails> list = default;
			NullReferenceException ex6;
			if (!flag)
			{
				if (_0024gJjATG != roomManager._0024uaUlGp)
				{
					_0024XfEIdA(list);
					return;
				}
				bool flag2 = list == null;
				lobbyDetails = lobbyDetails2;
				enumerator = (List<System.__Canon>.Enumerator)0;
				if (!flag2)
				{
					List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)list).GetEnumerator();
					// not recovered: Unmanaged memory load: [3CDB1C8]
					object _2 = 0;
					obj = 0;
					obj2 = 0;
					obj3 = 0;
					uint num = 0u;
					LobbyDetails lobbyDetails3 = null;
					List<System.__Canon>.Enumerator enumerator3 = default;
					List<System.__Canon>.Enumerator enumerator4;
					while (enumerator.MoveNext())
					{
						bool flag3 = (object)_0024SECsbI == null;
						LobbyDetails lobbyDetails4 = null;
						if (!flag3)
						{
							uint num2 = _0024SECsbI._0024pGVUht(lobbyDetails2, out var _3);
							bool flag4 = (object)_0024SECsbI == null;
							int num3 = 0;
							nint num4 = (nint)(&_3);
							lobbyDetails4 = lobbyDetails2;
							if (flag4)
							{
								goto IL_09a3;
							}
							string text = _0024SECsbI._0024IGntYT(lobbyDetails2, (string)_2);
							string text2 = _0024nlBMfZ;
							bool flag5;
							string text3;
							if (text == text2)
							{
								flag5 = true;
								num4 = unchecked((nint)null);
								text3 = text2;
							}
							else
							{
								string text4 = _0024dYERMN;
								bool flag6 = text == text4;
								flag5 = flag6;
								num4 = unchecked((nint)null);
								text3 = text4;
							}
							if ((object)_0024SECsbI != null)
							{
								uint num5 = _0024SECsbI._0024QQePkO(lobbyDetails2);
								bool flag7 = num2 == 0;
								object obj4 = (flag5 ? 1 : 0) ^ 1;
								object obj5 = obj4 | obj2;
								object obj6 = flag7 | flag5;
								if (num2 != 0)
								{
									obj2 = obj5;
								}
								object obj7 = obj6 & 1;
								bool flag8 = obj7 == null;
								object obj8 = !flag8;
								num4 = unchecked((nint)null);
								list = (List<LobbyDetails>)(object)lobbyDetails2;
								if (obj8 == null)
								{
									bool flag9 = text == null;
									num4 = unchecked((nint)null);
									list = (List<LobbyDetails>)(object)lobbyDetails2;
									if (!flag9)
									{
										string text5 = _0024nlBMfZ;
										bool flag10 = _0024MpQrlz(text, text5);
										obj3 = flag10 | obj3;
										num4 = unchecked((nint)null);
										list = (List<LobbyDetails>)(object)text5;
									}
								}
								bool flag11 = num2 == 0;
								object obj9 = !flag11;
								bool flag12 = num5 == 0;
								object obj10 = obj9 & flag5;
								object obj11 = !flag12;
								object obj12 = ~obj11;
								if (obj12 == null)
								{
									obj10 = 0;
								}
								bool flag13 = (int)num2 < (int)num;
								object obj13 = !flag13;
								object obj14 = num2 - num;
								bool flag14 = obj14 == null;
								object obj15 = ~obj13;
								object obj16 = obj15 | flag14;
								obj = obj10 | obj;
								object obj17 = !flag5;
								object obj18 = obj16 | obj17;
								object obj19 = obj18 & 1;
								bool flag15 = obj19 == null;
								object obj20 = !flag15;
								Action action;
								if (obj20 == null)
								{
									bool flag16 = num5 == 0;
									object obj21 = !flag16;
									if (obj21 != null)
									{
										bool flag17 = lobbyDetails3 != null;
										bool flag18 = !flag17;
										action = (Action)num5;
										num3 = 0;
										num4 = unchecked((nint)null);
										num = num2;
										lobbyDetails3 = lobbyDetails2;
										if (flag18)
										{
											continue;
										}
										bool flag19 = (object)lobbyDetails2 == null;
										handle = lobbyDetails2;
										action = (Action)num5;
										num3 = 0;
										num4 = unchecked((nint)null);
										lobbyDetails = null;
										obj22 = 0;
										enumerator = enumerator3;
										enumerator4 = enumerator3;
										ex = (NullReferenceException)(&enumerator);
										flag20 = roomManager._0024iuNxbH;
										list = null;
										if (!flag19)
										{
											lobbyDetails2.Release();
											action = (Action)num5;
											num3 = 0;
											num4 = unchecked((nint)null);
											num = num2;
											lobbyDetails3 = lobbyDetails2;
											continue;
										}
										goto IL_0a1f;
									}
								}
								bool flag21 = (object)lobbyDetails2 == null;
								action = (Action)num5;
								num3 = 0;
								if (!flag21)
								{
									lobbyDetails2.Release();
									action = (Action)num5;
									num3 = 0;
									continue;
								}
								goto IL_09b9;
							}
							NullReferenceException ex2 = new NullReferenceException();
							num3 = 0;
							lobbyDetails4 = (LobbyDetails)(object)text3;
						}
						NullReferenceException ex3 = new NullReferenceException();
						goto IL_09a3;
						IL_09b9:
						NullReferenceException ex4 = new NullReferenceException();
						handle = lobbyDetails3;
						lobbyDetails = null;
						obj22 = 0;
						enumerator = enumerator3;
						enumerator4 = enumerator3;
						ex = (NullReferenceException)(&enumerator);
						flag20 = roomManager._0024iuNxbH;
						goto IL_0a02;
						IL_09a3:
						NullReferenceException ex5 = new NullReferenceException();
						list = (List<LobbyDetails>)(object)lobbyDetails4;
						goto IL_09b9;
					}
					// not recovered: Method not found @277284C
					handle = lobbyDetails3;
					lobbyDetails = null;
					obj22 = 0;
					enumerator = enumerator3;
					enumerator4 = enumerator3;
					ex = (NullReferenceException)(&enumerator);
					flag20 = roomManager._0024iuNxbH;
					list = null;
					ex6 = (NullReferenceException)(&enumerator);
					obj23 = 12;
					handle2 = lobbyDetails3;
					goto IL_0d4a;
				}
			}
			goto IL_0a02;
			IL_0d4a:
			bool flag22 = (object)lobbyDetails == null;
			object obj24 = !flag22;
			RoomManager roomManager2;
			object _7;
			if (obj24 == null)
			{
				if ((nint)obj23 != 12)
				{
					bool flag23 = obj23 == null;
					object obj25 = !flag23;
					if (obj25 != null)
					{
						return;
					}
				}
				if (handle2 != null)
				{
					bool flag24 = (object)_0024SECsbI == null;
					nint num4 = unchecked((nint)null);
					list = null;
					if (!flag24)
					{
						// not recovered: Unmanaged memory load: [3CDB0E0]
						object _4 = 0;
						string text6 = _0024SECsbI._0024IGntYT((LobbyDetails)handle2, (string)_4);
						// not recovered: Unmanaged memory load: [3CDB0E8]
						object obj26 = 0;
						bool _5 = text6 == (string)obj26;
						// not recovered: Unmanaged memory load: [3CDB0F0]
						object obj27 = 0;
						bool _6 = text6 == (string)obj27;
						object _2 = this + 48;
						Action action = (Action)_2;
						bool flag25 = _2 == null;
						object obj28 = !flag25;
						int num3 = 0;
						num4 = unchecked((nint)null);
						list = (List<LobbyDetails>)obj27;
						if (obj28 == null)
						{
							// not recovered: Unmanaged memory load: [3CD4898]
							object obj29 = 0;
							object obj30 = default;
							Action action2 = new Action(this, (IntPtr)obj30);
							// not recovered: Unmanaged memory load: [3CDB4A8]
							obj30 = 0;
							_0024SxnTUh = action2;
							// not recovered: Method not found @1833880
							action = action2;
							num3 = 0;
							num4 = (nint)obj30;
							list = (List<LobbyDetails>)(object)action2;
						}
						if ((object)_0024SECsbI != null)
						{
							_0024SECsbI._0024RlHEAn((LobbyDetails)handle2, _0024NCNYIT, _5, _4: true, _6, _6: false, action);
							return;
						}
					}
				}
				else
				{
					object obj31 = obj & 1;
					if (obj31 != null)
					{
						roomManager2 = _0024SECsbI;
						bool flag26 = (object)_0024SECsbI == null;
						nint num4 = unchecked((nint)null);
						list = null;
						if (!flag26)
						{
							// not recovered: Unmanaged memory load: [3CDB3B0]
							_7 = 0;
							goto IL_0cc3;
						}
					}
					else
					{
						bool flag27 = !flag20;
						object obj32 = !flag27;
						if (obj32 == null)
						{
							object obj33 = obj2 ^ 1;
							object obj34 = obj33 & 1;
							bool flag28 = obj34 == null;
							object obj35 = !flag28;
							if (obj35 == null)
							{
								roomManager2 = _0024SECsbI;
								bool flag29 = (object)_0024SECsbI == null;
								nint num4 = unchecked((nint)null);
								list = null;
								if (flag29)
								{
									goto IL_0a02;
								}
								object obj36 = obj3 & 1;
								bool flag30 = obj36 == null;
								// not recovered: Unmanaged memory load: [3CDB4B8]
								_7 = 0;
								object obj37 = !flag30;
								object obj38 = ~obj37;
								if (obj38 != null)
								{
									// not recovered: Unmanaged memory load: [3CDB4B0]
									_7 = 0;
								}
								goto IL_0cc3;
							}
						}
						int num3 = _0024jwuUnv;
						roomManager2 = _0024SECsbI;
						bool flag31 = !flag20;
						object obj39 = !flag31;
						if (obj39 == null && _0024jwuUnv == 1)
						{
							bool flag32 = (object)_0024SECsbI == null;
							nint num4 = unchecked((nint)null);
							list = null;
							if (!flag32)
							{
								_0024SECsbI._0024CyKblJ(_0024NCNYIT, _0024gJjATG, 1);
								return;
							}
						}
						else
						{
							bool flag33 = (object)roomManager2 == null;
							nint num4 = unchecked((nint)null);
							list = null;
							if (!flag33)
							{
								if (num3 < roomManager2.codeTries)
								{
									roomManager2._0024DVvDxY(_0024NCNYIT, _0024gJjATG, num3);
									return;
								}
								if (flag20)
								{
									// not recovered: Unmanaged memory load: [3CDB4C0]
									_7 = 0;
									goto IL_0cc3;
								}
								roomManager2._0024NTliDE(_0024NCNYIT, _2: false);
								return;
							}
						}
					}
				}
				goto IL_0a02;
			}
			goto IL_0a10;
			IL_0cc3:
			roomManager2._0024rLgniB((string)_7);
			return;
			IL_0a1f:
			NullReferenceException ex7 = new NullReferenceException();
			object obj40;
			NullReferenceException ex8;
			if ((nint)list == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				lobbyDetails = (LobbyDetails)1;
				handle2 = handle;
				obj40 = obj22;
			}
			else
			{
				bool flag34 = (nint)list != 1;
				ex8 = ex7;
				if (flag34)
				{
					goto IL_0d27;
				}
				// not recovered: Method not found @3AE3D70
				object obj41 = default;
				obj40 = obj41;
				// not recovered: Method not found @3AE3D80
				obj22 = obj41;
				handle2 = handle;
			}
			// not recovered: Method not found @277284C
			bool flag35 = obj40 == null;
			object obj42 = !flag35;
			if (obj42 == null)
			{
				list = null;
				ex6 = ex;
				obj23 = 0;
				goto IL_0d4a;
			}
			OutOfMemoryException ex9 = new OutOfMemoryException();
			list = null;
			ex8 = (NullReferenceException)(object)ex9;
			goto IL_0d27;
			IL_0a10:
			// not recovered: Method not found @186C100
			goto IL_0a1f;
			IL_0d27:
			// not recovered: Method not found @15D4A5C
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0a02:
			ex6 = new NullReferenceException();
			goto IL_0a10;
		}

		[Token(Token = "0x600085C")]
		[Address(RVA = "0x1B04890", Offset = "0x1B00890", Length = "0x28")]
		internal void _0024DmGBxu()
		{
			_0024SECsbI._0024DVvDxY(_0024NCNYIT, _0024gJjATG, _0024jwuUnv);
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000124")]
	private sealed class _0024ByhpHZ
	{
		[Token(Token = "0x4000A23")]
		[FieldOffset(Offset = "0x10")]
		public int _0024wluAmX;

		[Token(Token = "0x4000A24")]
		[FieldOffset(Offset = "0x18")]
		public RoomManager _0024RnRgqh;

		[Token(Token = "0x4000A25")]
		[FieldOffset(Offset = "0x20")]
		public string _0024JRIPJg;

		[Token(Token = "0x4000A26")]
		[FieldOffset(Offset = "0x28")]
		public int _0024DGxZtE;

		[Token(Token = "0x600085D")]
		[Address(RVA = "0x1B048B8", Offset = "0x1B008B8", Length = "0x8")]
		public _0024ByhpHZ()
		{
		}

		[Token(Token = "0x600085E")]
		[Address(RVA = "0x1B048C0", Offset = "0x1B008C0", Length = "0x3C")]
		internal void _0024PzaZyA()
		{
			RoomManager roomManager = _0024RnRgqh;
			if (_0024wluAmX == roomManager._0024uaUlGp)
			{
				int _ = _0024DGxZtE + 1;
				roomManager._0024UDDZPD(_0024JRIPJg, _0024wluAmX, _);
			}
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000125")]
	private sealed class _0024KziTlg
	{
		[Token(Token = "0x4000A27")]
		[FieldOffset(Offset = "0x10")]
		public int _0024VuaIjd;

		[Token(Token = "0x4000A28")]
		[FieldOffset(Offset = "0x18")]
		public RoomManager _0024wjSFIF;

		[Token(Token = "0x4000A29")]
		[FieldOffset(Offset = "0x20")]
		public string _0024sbKbcR;

		[Token(Token = "0x4000A2A")]
		[FieldOffset(Offset = "0x28")]
		public int _0024kFLhKS;

		[Token(Token = "0x4000A2B")]
		[FieldOffset(Offset = "0x30")]
		public Action _0024fluIAw;

		[Token(Token = "0x600085F")]
		[Address(RVA = "0x1B048FC", Offset = "0x1B008FC", Length = "0x8")]
		public _0024KziTlg()
		{
		}

		[Token(Token = "0x6000860")]
		[Address(RVA = "0x1B04904", Offset = "0x1B00904", Length = "0x180")]
		internal void _0024awgdRr(List<LobbyDetails> _1)
		{
			RoomManager roomManager = _0024wjSFIF;
			if (_0024VuaIjd == roomManager._0024uaUlGp)
			{
				LobbyDetails lobbyDetails = roomManager._0024hAJfTE(_1, null);
				if (lobbyDetails != null)
				{
					string _2 = _0024wjSFIF._0024PWnMLr(lobbyDetails);
					object obj = this + 48;
					Action _3 = (Action)obj;
					bool flag = obj == null;
					object obj2 = !flag;
					if (obj2 == null)
					{
						// not recovered: Unmanaged memory load: [3CD4898]
						object obj3 = 0;
						object obj4 = default;
						Action action = new Action(this, (IntPtr)obj4);
						// not recovered: Unmanaged memory load: [3CDB4C8]
						obj4 = 0;
						_0024fluIAw = action;
						// not recovered: Method not found @1833880
						_3 = action;
					}
					_0024wjSFIF._0024RlHEAn(lobbyDetails, _2, _3: true, _4: true, _5: false, _6: false, _3);
				}
				else
				{
					_0024wjSFIF._0024DVvDxY(_0024sbKbcR, _0024VuaIjd, _0024kFLhKS);
				}
			}
			else
			{
				_0024XfEIdA(_1);
			}
		}

		[Token(Token = "0x6000861")]
		[Address(RVA = "0x1B04A84", Offset = "0x1B00A84", Length = "0x28")]
		internal void _0024BWvfPy()
		{
			_0024wjSFIF._0024DVvDxY(_0024sbKbcR, _0024VuaIjd, _0024kFLhKS);
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000126")]
	private sealed class _0024FsnTZb
	{
		[Token(Token = "0x4000A2C")]
		[FieldOffset(Offset = "0x10")]
		public int _0024dupwuD;

		[Token(Token = "0x4000A2D")]
		[FieldOffset(Offset = "0x18")]
		public Action<int> _0024EQNKxJ;

		[Token(Token = "0x4000A2E")]
		[FieldOffset(Offset = "0x20")]
		public int _0024sCLTGK;

		[Token(Token = "0x4000A2F")]
		[FieldOffset(Offset = "0x28")]
		public RoomManager _0024SBITTe;

		[Token(Token = "0x4000A30")]
		[FieldOffset(Offset = "0x30")]
		public Action _0024mfgVva;

		[Token(Token = "0x6000862")]
		[Address(RVA = "0x1B04AAC", Offset = "0x1B00AAC", Length = "0x8")]
		public _0024FsnTZb()
		{
		}

		[Token(Token = "0x6000863")]
		[Address(RVA = "0x1B04AB4", Offset = "0x1B00AB4", Length = "0x38")]
		internal void _0024NEAsBt()
		{
			int num = _0024dupwuD - 1;
			bool flag = num == 1;
			_0024dupwuD = num;
			if (!flag)
			{
				return;
			}
			Action<int> action = _0024EQNKxJ;
			int num2 = _0024sCLTGK;
			// not recovered: Unmanaged memory load: [v12 @ X8_v3 (System.Action`1<System.Int32>)+40]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v12 @ X8_v3 (System.Action`1<System.Int32>)+28]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v12 @ X8_v3 (System.Action`1<System.Int32>)+18]
			object obj3 = 0;
			// not recovered: Indirect jump: v19 @ X3_v1 (should have been resolved before IL gen)
			/*Error: End of method reached without returning.*/;
		}

		[Token(Token = "0x6000864")]
		[Address(RVA = "0x1B04AEC", Offset = "0x1B00AEC", Length = "0x180")]
		internal unsafe void _0024dcsKEQ(string _1)
		{
			// not recovered: Unmanaged memory load: [3CDB4D0]
			object obj = 0;
			object obj2 = new object();
			object obj3 = obj2 + 24;
			obj3 = this;
			// not recovered: Method not found @1833880
			LobbyInterface lobbyInterface = _0024SBITTe._0024PrXNTc;
			CreateLobbySearchOptions options = default;
			if (lobbyInterface.CreateLobbySearch(ref options, out *(LobbySearch*)(obj2 + 16)) != Result.Success)
			{
				Action action = _0024mfgVva;
				// not recovered: Indirect call: v103.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
				return;
			}
			// not recovered: Unmanaged memory load: [3CD9990]
			object _2 = 0;
			RoomManager roomManager = _0024SBITTe;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3 (System.Object)+10]
			roomManager._0024AVVkug((LobbySearch)0, (string)_2, _1);
			RoomManager roomManager2 = _0024SBITTe;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD9970]
			object obj4 = 0;
			object obj5 = default;
			LobbySearchOnFindCallback completionDelegate = new LobbySearchOnFindCallback(obj2, (IntPtr)obj5);
			// not recovered: Unmanaged memory load: [3CDB4D8]
			obj5 = 0;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3 (System.Object)+10]
			LobbySearchFindOptions options2 = default;
			((LobbySearch)0).Find(ref options2, null, completionDelegate);
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000128")]
	private sealed class _0024RPkEar
	{
		[Token(Token = "0x4000A33")]
		[FieldOffset(Offset = "0x10")]
		public LobbySearch _0024HzxQsj;

		[Token(Token = "0x4000A34")]
		[FieldOffset(Offset = "0x18")]
		public RoomManager _0024xtDVgV;

		[Token(Token = "0x4000A35")]
		[FieldOffset(Offset = "0x20")]
		public Action<string, int> _0024FSEhaq;

		[Token(Token = "0x6000867")]
		[Address(RVA = "0x1B04D74", Offset = "0x1B00D74", Length = "0x8")]
		public _0024RPkEar()
		{
		}

		[Token(Token = "0x6000868")]
		[Address(RVA = "0x1B04D7C", Offset = "0x1B00D7C", Length = "0x170")]
		internal void _0024Kutwax(ref LobbySearchFindCallbackInfo _1)
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj = 0;
			string text = (string)obj;
			uint num3;
			if (_1.ResultCode__BackingField == Result.Success)
			{
				LobbySearchGetSearchResultCountOptions options = default;
				uint searchResultCount = _0024HzxQsj.GetSearchResultCount(ref options);
				if (searchResultCount != 0)
				{
					// not recovered: Unmanaged memory load: [3CDB0D0]
					object _2 = 0;
					LobbySearchCopySearchResultByIndexOptions lobbySearchCopySearchResultByIndexOptions = (LobbySearchCopySearchResultByIndexOptions)0;
					string text2 = (string)obj;
					uint num = 0u;
					LobbySearchCopySearchResultByIndexOptions options2 = default;
					bool flag4;
					do
					{
						Result result = _0024HzxQsj.CopySearchResultByIndex(ref options2, out var outLobbyDetailsHandle);
						bool flag = result == Result.Success;
						object obj2 = !flag;
						if (obj2 == null)
						{
							string text3 = _0024xtDVgV._0024IGntYT(outLobbyDetailsHandle, (string)_2);
							bool flag2 = string.IsNullOrEmpty(text3);
							bool flag3 = !flag2;
							object obj3 = !flag3;
							if (obj3 == null)
							{
								uint num2 = _0024xtDVgV._0024pGVUht(outLobbyDetailsHandle, out var _);
								text2 = text3;
								num = num2;
							}
							outLobbyDetailsHandle.Release();
						}
						lobbySearchCopySearchResultByIndexOptions = (LobbySearchCopySearchResultByIndexOptions)(lobbySearchCopySearchResultByIndexOptions + 1);
						flag4 = (object)searchResultCount != (object)lobbySearchCopySearchResultByIndexOptions;
						text = text2;
						num3 = num;
					}
					while (flag4);
					goto IL_0189;
				}
			}
			num3 = 0u;
			goto IL_0189;
			IL_0189:
			_0024HzxQsj.Release();
			Action<string, int> action = _0024FSEhaq;
			// not recovered: Indirect call: [v182 @ X8_v5 (System.Action`2<System.String, System.Int32>)+18] (should have been resolved before IL gen)
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000129")]
	private sealed class _0024DPAmUm
	{
		[Token(Token = "0x4000A36")]
		[FieldOffset(Offset = "0x10")]
		public LobbySearch _0024MekUZw;

		[Token(Token = "0x4000A37")]
		[FieldOffset(Offset = "0x18")]
		public bool _0024iMDzoc;

		[Token(Token = "0x4000A38")]
		[FieldOffset(Offset = "0x20")]
		public RoomManager _0024YSVofW;

		[Token(Token = "0x4000A39")]
		[FieldOffset(Offset = "0x28")]
		public List<LobbyDetails> _0024sjBZFZ;

		[Token(Token = "0x4000A3A")]
		[FieldOffset(Offset = "0x30")]
		public Action<List<LobbyDetails>> _0024mHpeLX;

		[Token(Token = "0x6000869")]
		[Address(RVA = "0x1B04EEC", Offset = "0x1B00EEC", Length = "0x8")]
		public _0024DPAmUm()
		{
		}

		[Token(Token = "0x600086A")]
		[Address(RVA = "0x1B04EF4", Offset = "0x1B00EF4", Length = "0x1A8")]
		internal unsafe void _0024sbWjta(ref LobbySearchFindCallbackInfo _1)
		{
			if (_1.ResultCode__BackingField == Result.Success)
			{
				if ((object)_0024MekUZw != null)
				{
					LobbySearchGetSearchResultCountOptions options = default;
					uint searchResultCount = _0024MekUZw.GetSearchResultCount(ref options);
					if (searchResultCount == 0)
					{
						goto IL_0005;
					}
					LobbySearchCopySearchResultByIndexOptions lobbySearchCopySearchResultByIndexOptions = (LobbySearchCopySearchResultByIndexOptions)0;
					LobbySearchCopySearchResultByIndexOptions options2 = default;
					while ((object)_0024MekUZw != null)
					{
						if (_0024MekUZw.CopySearchResultByIndex(ref options2, out var outLobbyDetailsHandle) == Result.Success)
						{
							bool flag = !_0024iMDzoc;
							object obj = (object)(&outLobbyDetailsHandle);
							if (!flag)
							{
								if ((object)_0024YSVofW == null)
								{
									break;
								}
								uint num = _0024YSVofW._0024QQePkO(outLobbyDetailsHandle);
								bool flag2 = num == 0;
								obj = 0;
								if (flag2)
								{
									if ((object)outLobbyDetailsHandle == null)
									{
										break;
									}
									outLobbyDetailsHandle.Release();
									goto IL_0160;
								}
							}
							List<System.__Canon> list = (List<System.__Canon>)(object)_0024sjBZFZ;
							if (_0024sjBZFZ == null)
							{
								break;
							}
							System.__Canon[] items = list._items;
							int version = list._version + 1;
							list._version = version;
							if (list._items == null)
							{
								break;
							}
							bool flag3 = list._size < items.Length;
							object obj2 = !flag3;
							if (obj2 == null)
							{
								int size = list._size + 1;
								list._size = size;
								bool flag4 = list._size < items.Length;
								object obj3 = !flag4;
								if (obj3 != null)
								{
									goto IL_0393;
								}
								object obj4 = list._items + list._size;
								object obj5 = obj4 + 32;
								obj5 = outLobbyDetailsHandle;
								// not recovered: Method not found @1833880
							}
							else
							{
								((List<System.__Canon>)(object)_0024sjBZFZ).AddWithResize((System.__Canon)(object)outLobbyDetailsHandle);
							}
						}
						goto IL_0160;
						IL_0160:
						lobbySearchCopySearchResultByIndexOptions = (LobbySearchCopySearchResultByIndexOptions)(lobbySearchCopySearchResultByIndexOptions + 1);
						if ((object)searchResultCount != (object)lobbySearchCopySearchResultByIndexOptions)
						{
							continue;
						}
						goto IL_0005;
					}
				}
				goto IL_0385;
			}
			goto IL_0005;
			IL_0385:
			NullReferenceException ex = new NullReferenceException();
			goto IL_0393;
			IL_0005:
			if ((object)_0024MekUZw != null)
			{
				_0024MekUZw.Release();
				RoomManager roomManager = _0024YSVofW;
				if ((object)_0024YSVofW != null)
				{
					bool flag5 = _1.ResultCode__BackingField == Result.Success;
					object obj6 = !flag5;
					object obj7 = ~obj6;
					bool flag6;
					if (obj7 == null)
					{
						object obj8 = _1.ResultCode__BackingField - 18;
						flag6 = obj8 == null;
					}
					else
					{
						flag6 = true;
					}
					bool flag7 = !flag6;
					roomManager._0024iuNxbH = flag7;
					Action<List<LobbyDetails>> action = _0024mHpeLX;
					if (_0024mHpeLX != null)
					{
						// not recovered: Indirect call: v192.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
						return;
					}
				}
			}
			goto IL_0385;
			IL_0393:
			throw new IndexOutOfRangeException();
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200012A")]
	private sealed class _0024vwthzC
	{
		[Token(Token = "0x4000A3B")]
		[FieldOffset(Offset = "0x10")]
		public RoomManager _0024mosVas;

		[Token(Token = "0x4000A3C")]
		[FieldOffset(Offset = "0x18")]
		public bool _0024napNkl;

		[Token(Token = "0x4000A3D")]
		[FieldOffset(Offset = "0x19")]
		public bool _0024yOQOcO;

		[Token(Token = "0x4000A3E")]
		[FieldOffset(Offset = "0x20")]
		public string _0024WPzQBP;

		[Token(Token = "0x600086B")]
		[Address(RVA = "0x1B0509C", Offset = "0x1B0109C", Length = "0x8")]
		public _0024vwthzC()
		{
		}

		[Token(Token = "0x600086C")]
		[Address(RVA = "0x1B050A4", Offset = "0x1B010A4", Length = "0x48C")]
		internal unsafe void _0024zTbegf(ref CreateLobbyCallbackInfo _1)
		{
			RoomManager roomManager = _0024mosVas;
			List<KeyValuePair<System.__Canon, float>>.Enumerator enumerator;
			string text;
			IntPtr intPtr = default;
			_0024vwthzC obj;
			RoomManager roomManager17;
			string text3;
			double num6;
			double num7 = default;
			object obj9 = default;
			NullReferenceException ex = default;
			object obj10;
			NullReferenceException ex2;
			ref CreateLobbyCallbackInfo reference = default;
			if (reference.ResultCode__BackingField != Result.Success)
			{
				bool flag = (object)roomManager == null;
				enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
				float num = 0f;
				text = (string)(nint)intPtr;
				obj = this;
				if (!flag)
				{
					// not recovered: Unmanaged memory load: [3CDB4E8]
					object obj2 = 0;
					roomManager._0024rLgniB((string)obj2);
					RoomManager roomManager2 = _0024mosVas;
					bool flag2 = (object)_0024mosVas == null;
					enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
					num = 0f;
					reference = ref *(CreateLobbyCallbackInfo*)obj2;
					text = null;
					obj = this;
					if (!flag2)
					{
						roomManager2._0024TBOPSW = _0024napNkl;
						RoomManager roomManager3 = _0024mosVas;
						bool flag3 = (object)_0024mosVas == null;
						enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
						num = 0f;
						reference = ref *(CreateLobbyCallbackInfo*)obj2;
						text = null;
						obj = this;
						if (!flag3)
						{
							roomManager3._0024NBXgcl = _0024yOQOcO;
							obj = (_0024vwthzC)(object)_0024mosVas;
							num = Time.time;
							bool flag4 = (object)_0024mosVas == null;
							enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
							reference = ref *(CreateLobbyCallbackInfo*)obj2;
							text = null;
							if (!flag4)
							{
								float num2 = num + 5f;
								return;
							}
						}
					}
				}
			}
			else
			{
				string text2 = reference.LobbyId__BackingField;
				bool flag5 = (object)_0024mosVas == null;
				enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
				float num = 0f;
				reference = ref *(CreateLobbyCallbackInfo*)null;
				text = (string)(nint)intPtr;
				obj = this;
				if (!flag5)
				{
					roomManager = (RoomManager)(roomManager + 160);
					roomManager = (RoomManager)(object)text2;
					// not recovered: Method not found @1833880
					RoomManager roomManager4 = _0024mosVas;
					bool flag6 = (object)_0024mosVas == null;
					enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
					num = 0f;
					reference = ref *(CreateLobbyCallbackInfo*)text2;
					text = (string)(nint)intPtr;
					obj = this;
					if (!flag6)
					{
						_0024mgHCdO._0024BqaEbo(roomManager4._0024zmtAXF);
						bool flag7 = (object)_0024mosVas == null;
						enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
						num = 0f;
						reference = ref *(CreateLobbyCallbackInfo*)null;
						text = (string)(nint)intPtr;
						obj = this;
						if (!flag7)
						{
							reference = ref *(CreateLobbyCallbackInfo*)_0024WPzQBP;
							object obj3 = _0024mosVas + 80;
							obj3 = _0024WPzQBP;
							// not recovered: Method not found @1833880
							RoomManager roomManager5 = _0024mosVas;
							bool flag8 = (object)_0024mosVas == null;
							enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
							num = 0f;
							text = (string)(nint)intPtr;
							obj = this;
							if (!flag8)
							{
								roomManager5._0024XAnCoK = 1;
								RoomManager roomManager6 = _0024mosVas;
								bool flag9 = (object)_0024mosVas == null;
								enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
								num = 0f;
								text = (string)(nint)intPtr;
								obj = this;
								if (!flag9)
								{
									roomManager6._0024gFSvdO = _0024napNkl;
									RoomManager roomManager7 = _0024mosVas;
									bool flag10 = (object)_0024mosVas == null;
									enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
									num = 0f;
									text = (string)(nint)intPtr;
									obj = this;
									if (!flag10)
									{
										roomManager7._0024TqSyLa = _0024yOQOcO;
										RoomManager roomManager8 = _0024mosVas;
										bool flag11 = (object)_0024mosVas == null;
										enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
										num = 0f;
										text = (string)(nint)intPtr;
										obj = this;
										if (!flag11)
										{
											ProductUserId productUserId = roomManager8._0024RMAdzb;
											bool flag12 = (object)roomManager8._0024RMAdzb == null;
											enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
											num = 0f;
											text = (string)(nint)intPtr;
											obj = this;
											if (!flag12)
											{
												nint num3 = (nint)productUserId;
												// not recovered: Indirect call: [v579 @ X8_v37 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
												ref CreateLobbyCallbackInfo reference2 = default;
												roomManager8._0024PbNFSr = (string)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2);
												object obj4 = _0024mosVas + 328;
												// not recovered: Method not found @1833880
												RoomManager roomManager9 = _0024mosVas;
												bool flag13 = (object)_0024mosVas == null;
												enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
												num = 0f;
												reference = ref reference2;
												text = (string)(nint)intPtr;
												obj = this;
												if (!flag13)
												{
													object obj5 = _0024mosVas + 432;
													// not recovered: Unmanaged memory load: [3CD4A78]
													object obj6 = 0;
													reference = ref *(CreateLobbyCallbackInfo*)obj6;
													roomManager9._0024zIdTaq = (string)obj6;
													// not recovered: Method not found @1833880
													RoomManager roomManager10 = _0024mosVas;
													bool flag14 = (object)_0024mosVas == null;
													enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
													num = 0f;
													text = (string)(nint)intPtr;
													obj = this;
													if (!flag14)
													{
														reference = ref *(CreateLobbyCallbackInfo*)obj6;
														object obj7 = _0024mosVas + 336;
														roomManager10._0024TYOrEK = (string)obj6;
														// not recovered: Method not found @1833880
														RoomManager roomManager11 = _0024mosVas;
														num = Time.time;
														bool flag15 = (object)_0024mosVas == null;
														enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
														text = (string)(nint)intPtr;
														obj = this;
														if (!flag15)
														{
															num += 1.5f;
															roomManager11._0024FaNDBv = num;
															RoomManager roomManager12 = _0024mosVas;
															bool flag16 = (object)_0024mosVas == null;
															enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
															double num4 = 1.5;
															text = (string)(nint)intPtr;
															obj = this;
															if (!flag16)
															{
																roomManager12._0024SwHrQB = false;
																RoomManager roomManager13 = _0024mosVas;
																num = Time.time;
																RoomManager roomManager14 = _0024mosVas;
																bool flag17 = (object)_0024mosVas == null;
																enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
																num4 = 1.5;
																text = (string)(nint)intPtr;
																obj = this;
																if (!flag17)
																{
																	bool flag18 = (object)_0024mosVas == null;
																	enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
																	num4 = 1.5;
																	text = (string)(nint)intPtr;
																	obj = this;
																	if (!flag18)
																	{
																		num4 = roomManager14.mergeInterval;
																		float num5 = num + roomManager14.mergeInterval;
																		roomManager13._0024ozfznm = num5;
																		RoomManager roomManager15 = _0024mosVas;
																		num = Time.time;
																		bool flag19 = (object)_0024mosVas == null;
																		enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
																		text = (string)(nint)intPtr;
																		obj = this;
																		if (!flag19)
																		{
																			roomManager15._0024GtdcWU = num;
																			RoomManager roomManager16 = _0024mosVas;
																			bool flag20 = (object)_0024mosVas == null;
																			enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
																			text = (string)(nint)intPtr;
																			obj = this;
																			if (!flag20)
																			{
																				bool flag21 = roomManager16._0024bStCri == null;
																				enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
																				text = (string)(nint)intPtr;
																				obj = this;
																				if (!flag21)
																				{
																					// not recovered: Method not found @29106C8
																					roomManager17 = _0024mosVas;
																					if (~(_0024napNkl ? 1u : 0u) != 0)
																					{
																						text3 = _0024WPzQBP;
																						num6 = num7;
																						enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
																						obj = this;
																						goto IL_0dfa;
																					}
																					bool flag22 = (object)_0024mosVas == null;
																					enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
																					reference = ref *(CreateLobbyCallbackInfo*)null;
																					text = (string)(nint)intPtr;
																					obj = this;
																					if (!flag22)
																					{
																						bool flag23 = roomManager17._0024zZyQmL == null;
																						enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)0;
																						reference = ref *(CreateLobbyCallbackInfo*)null;
																						text = (string)(nint)intPtr;
																						obj = this;
																						if (!flag23)
																						{
																							List<KeyValuePair<System.__Canon, float>>.Enumerator enumerator2 = ((List<KeyValuePair<System.__Canon, float>>)(object)roomManager17._0024zZyQmL).GetEnumerator();
																							// not recovered: Unmanaged memory load: [3CD7D38]
																							object obj8 = 0;
																							text = (string)(nint)intPtr;
																							float num8 = default;
																							while (enumerator.MoveNext())
																							{
																								RoomManager roomManager18 = _0024mosVas;
																								bool flag24 = (object)_0024mosVas == null;
																								num6 = 0.0;
																								enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)num8;
																								obj9 = 0;
																								ex = (NullReferenceException)(&enumerator);
																								num4 = num7;
																								num = num8;
																								reference = ref *(CreateLobbyCallbackInfo*)null;
																								obj = this;
																								if (flag24)
																								{
																									goto IL_0c6b;
																								}
																								bool flag25 = roomManager18._0024bStCri == null;
																								num6 = 0.0;
																								enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)num8;
																								obj9 = 0;
																								ex = (NullReferenceException)(&enumerator);
																								num4 = num7;
																								num = num8;
																								reference = ref *(CreateLobbyCallbackInfo*)null;
																								obj = this;
																								if (!flag25)
																								{
																									text = (string)obj8;
																									bool flag26 = ((HashSet<System.__Canon>)(object)roomManager18._0024bStCri).Add((System.__Canon)num7);
																									continue;
																								}
																								goto IL_0c79;
																							}
																							// not recovered: Method not found @277284C
																							num6 = 0.0;
																							enumerator = (List<KeyValuePair<System.__Canon, float>>.Enumerator)num8;
																							obj9 = 0;
																							ex = (NullReferenceException)(&enumerator);
																							num4 = num7;
																							num = num8;
																							reference = ref *(CreateLobbyCallbackInfo*)null;
																							ex2 = (NullReferenceException)(&enumerator);
																							obj10 = 3;
																							obj = this;
																							goto IL_0eaa;
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			goto IL_0c55;
			IL_0bff:
			object _2;
			obj._0024mosVas._0024rLgniB((string)_2);
			return;
			IL_0e0e:
			bool flag27 = (object)roomManager17 == null;
			num7 = num6;
			reference = ref *(CreateLobbyCallbackInfo*)text3;
			object obj11;
			if (!flag27)
			{
				text = (string)obj11;
				roomManager17._0024LUBddn(text3, (string)obj11);
				bool flag28 = (object)obj._0024mosVas == null;
				object obj12 = 0;
				int num9 = 1;
				num7 = num6;
				reference = ref *(CreateLobbyCallbackInfo*)text3;
				if (!flag28)
				{
					obj._0024mosVas._0024vAKMLI();
					if (~(obj._0024napNkl ? 1u : 0u) == 0)
					{
						// not recovered: Unmanaged memory load: [3CDB0D8]
						_2 = 0;
						bool flag29 = (object)obj._0024mosVas == null;
						obj12 = 0;
						num9 = 1;
						num7 = num6;
						reference = ref *(CreateLobbyCallbackInfo*)null;
						if (!flag29)
						{
							goto IL_0bff;
						}
					}
					else
					{
						if (!obj._0024yOQOcO)
						{
							// not recovered: Unmanaged memory load: [3CDB4F0]
							_2 = 0;
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD49F0]
							_2 = 0;
						}
						bool flag30 = (object)obj._0024mosVas == null;
						object obj13 = !flag30;
						obj12 = 0;
						num9 = 1;
						num7 = num6;
						reference = ref *(CreateLobbyCallbackInfo*)null;
						if (obj13 != null)
						{
							goto IL_0bff;
						}
					}
				}
			}
			goto IL_0c55;
			IL_0dfa:
			if (!obj._0024yOQOcO)
			{
				text = text;
				// not recovered: Unmanaged memory load: [3CDB178]
				obj11 = 0;
			}
			else
			{
				text = text;
				// not recovered: Unmanaged memory load: [3CDB0F0]
				obj11 = 0;
			}
			goto IL_0e0e;
			IL_0c55:
			NullReferenceException ex3 = new NullReferenceException();
			num6 = num7;
			goto IL_0c6b;
			IL_0c79:
			ex2 = new NullReferenceException();
			goto IL_0c87;
			IL_0c6b:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_0c79;
			IL_0c87:
			// not recovered: Method not found @186C100
			object obj14;
			OutOfMemoryException ex5;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) == (void*)2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				num6 = 1.0;
				obj14 = obj9;
			}
			else
			{
				bool flag31 = System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != (void*)1;
				OutOfMemoryException ex6 = default;
				ex5 = ex6;
				if (flag31)
				{
					goto IL_0e87;
				}
				// not recovered: Method not found @3AE3D70
				object obj15 = default;
				obj14 = obj15;
				// not recovered: Method not found @3AE3D80
				obj9 = obj15;
			}
			// not recovered: Method not found @277284C
			bool flag32 = obj14 == null;
			object obj16 = !flag32;
			if (obj16 == null)
			{
				reference = ref *(CreateLobbyCallbackInfo*)null;
				ex2 = ex;
				obj10 = 0;
				goto IL_0eaa;
			}
			OutOfMemoryException ex7 = new OutOfMemoryException();
			reference = ref *(CreateLobbyCallbackInfo*)null;
			ex5 = ex7;
			goto IL_0e87;
			IL_0e87:
			// not recovered: Method not found @15D4A5C
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0eaa:
			bool flag33 = num6 == 0.0;
			object obj17 = !flag33;
			if (obj17 != null)
			{
				goto IL_0c87;
			}
			if ((nint)obj10 != 3)
			{
				bool flag34 = obj10 == null;
				object obj18 = !flag34;
				if (obj18 != null)
				{
					return;
				}
			}
			roomManager17 = obj._0024mosVas;
			text3 = obj._0024WPzQBP;
			if (~(obj._0024napNkl ? 1u : 0u) != 0)
			{
				goto IL_0dfa;
			}
			// not recovered: Unmanaged memory load: [3CDB0E8]
			obj11 = 0;
			goto IL_0e0e;
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200012B")]
	private sealed class _0024BMCZnw
	{
		[Token(Token = "0x4000A3F")]
		[FieldOffset(Offset = "0x10")]
		public LobbyModification _0024ZbVkDS;

		[Token(Token = "0x4000A40")]
		[FieldOffset(Offset = "0x18")]
		public int _0024tVfZFE;

		[Token(Token = "0x4000A41")]
		[FieldOffset(Offset = "0x20")]
		public RoomManager _0024ojipiM;

		[Token(Token = "0x4000A42")]
		[FieldOffset(Offset = "0x28")]
		public string _0024flsIum;

		[Token(Token = "0x4000A43")]
		[FieldOffset(Offset = "0x30")]
		public string _0024CPGheW;

		[Token(Token = "0x600086D")]
		[Address(RVA = "0x1B05530", Offset = "0x1B01530", Length = "0x8")]
		public _0024BMCZnw()
		{
		}

		[Token(Token = "0x600086E")]
		[Address(RVA = "0x1B05538", Offset = "0x1B01538", Length = "0x138")]
		internal void _0024uSdARk(ref UpdateLobbyCallbackInfo _1)
		{
			// not recovered: Unmanaged memory load: [3CDB4F8]
			object obj = 0;
			object obj2 = new object();
			object obj3 = obj2 + 24;
			obj3 = this;
			// not recovered: Method not found @1833880
			_0024ZbVkDS.Release();
			if (_1.ResultCode__BackingField != Result.Success && _1.ResultCode__BackingField != Result.NoChange && _0024tVfZFE <= 3)
			{
				RoomManager roomManager = _0024ojipiM;
				object obj4 = obj2 + 16;
				obj4 = roomManager._0024zmtAXF;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD4898]
				object obj5 = 0;
				object obj6 = default;
				Action _2 = new Action(obj2, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDB500]
				obj6 = 0;
				IEnumerator routine = _0024ojipiM._0024uMerNg(1.5f, _2);
				Coroutine coroutine = _0024ojipiM.StartCoroutine(routine);
			}
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200012D")]
	private sealed class _0024HuyNns
	{
		[Token(Token = "0x4000A46")]
		[FieldOffset(Offset = "0x10")]
		public RoomManager _0024hyCpkj;

		[Token(Token = "0x4000A47")]
		[FieldOffset(Offset = "0x18")]
		public LobbyDetails _0024WcZclz;

		[Token(Token = "0x4000A48")]
		[FieldOffset(Offset = "0x20")]
		public bool _0024VnQcCN;

		[Token(Token = "0x4000A49")]
		[FieldOffset(Offset = "0x28")]
		public string _0024ewLzkt;

		[Token(Token = "0x4000A4A")]
		[FieldOffset(Offset = "0x30")]
		public bool _0024XsRLtQ;

		[Token(Token = "0x4000A4B")]
		[FieldOffset(Offset = "0x38")]
		public string _0024drLKsr;

		[Token(Token = "0x4000A4C")]
		[FieldOffset(Offset = "0x40")]
		public bool _0024zBUgCG;

		[Token(Token = "0x4000A4D")]
		[FieldOffset(Offset = "0x41")]
		public bool _0024jlNafZ;

		[Token(Token = "0x4000A4E")]
		[FieldOffset(Offset = "0x48")]
		public Action _0024Lfpris;

		[Token(Token = "0x4000A4F")]
		[FieldOffset(Offset = "0x50")]
		public OnLeaveLobbyCallback _0024DMBbwc;

		[Token(Token = "0x6000871")]
		[Address(RVA = "0x1B05718", Offset = "0x1B01718", Length = "0x8")]
		public _0024HuyNns()
		{
		}

		[Token(Token = "0x6000872")]
		[Address(RVA = "0x1B05720", Offset = "0x1B01720", Length = "0x4C8")]
		internal unsafe void _0024XmTXDV(ref JoinLobbyCallbackInfo _1)
		{
			bool flag = _1.ResultCode__BackingField == Result.Success;
			object obj = !flag;
			IntPtr intPtr = default;
			string text = (string)(nint)intPtr;
			string text2 = null;
			if (obj == null)
			{
				// not recovered: Unmanaged memory load: [3CDAD18]
				object obj2 = 0;
				text = (string)obj2;
				string text3 = _0024hyCpkj._0024IGntYT(_0024WcZclz, (string)obj2);
				text2 = text3;
			}
			_0024WcZclz.Release();
			if (_1.ResultCode__BackingField != Result.Success)
			{
				goto IL_0070;
			}
			RoomManager roomManager = _0024hyCpkj;
			if (~(roomManager._0024PBLtFb ? 1u : 0u) != 0)
			{
				string _2 = _1.LobbyId__BackingField;
				uint num = roomManager._0024nuwynd(_2);
				roomManager = _0024hyCpkj;
				object obj3 = ((~(_0024VnQcCN ? 1u : 0u) != 0) ? ((object)(_0024hyCpkj + 40)) : ((object)(_0024hyCpkj + 360)));
				bool flag2 = (int)num < (nint)obj3;
				object obj4 = !flag2;
				object obj5 = num - obj3;
				bool flag3 = obj5 == null;
				object obj6 = ~obj4;
				object obj7 = obj6 | flag3;
				if (obj7 == null)
				{
					bool flag4 = _0024ewLzkt == null;
					string text4 = null;
					if (!flag4)
					{
						bool flag5 = (byte)(~(_0024XsRLtQ ? 1u : 0u)) != 0;
						object obj8 = !flag5;
						text4 = null;
						if (obj8 == null)
						{
							float time = Time.time;
							// not recovered: Unmanaged memory load: [3CD5128]
							object obj9 = 0;
							float value = time + 12f;
							text4 = (string)obj9;
							((Dictionary<System.__Canon, float>)(object)roomManager._0024DTSHYD)[(System.__Canon)(object)_0024ewLzkt] = value;
						}
					}
					object obj11 = default;
					object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj11, 8));
					// not recovered: Method not found @1833880
					RoomManager roomManager2 = _0024hyCpkj;
					// not recovered: Method not found @1833880
					LobbyInterface lobbyInterface = _0024hyCpkj._0024PrXNTc;
					object obj12 = this + 80;
					OnLeaveLobbyCallback completionDelegate = (OnLeaveLobbyCallback)obj12;
					bool flag6 = obj12 == null;
					object obj13 = !flag6;
					if (obj13 == null)
					{
						// not recovered: Unmanaged memory load: [3CD8908]
						object obj14 = 0;
						object obj15 = default;
						OnLeaveLobbyCallback onLeaveLobbyCallback = new OnLeaveLobbyCallback(this, (IntPtr)obj15);
						// not recovered: Unmanaged memory load: [3CDB508]
						obj15 = 0;
						_0024DMBbwc = onLeaveLobbyCallback;
						// not recovered: Method not found @1833880
						completionDelegate = onLeaveLobbyCallback;
					}
					LeaveLobbyOptions options = default;
					lobbyInterface.LeaveLobby(ref options, null, completionDelegate);
					return;
				}
				bool flag7 = _1.ResultCode__BackingField == Result.Success;
				object obj16 = !flag7;
				if (obj16 != null)
				{
					goto IL_0070;
				}
				text = null;
			}
			object obj17 = roomManager + 432;
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj18 = 0;
			string text5 = (string)((text2 != null) ? text2 : obj18);
			roomManager._0024zIdTaq = text5;
			// not recovered: Method not found @1833880
			RoomManager roomManager3 = _0024hyCpkj;
			object obj19 = _0024hyCpkj + 336;
			roomManager3._0024TYOrEK = (string)obj18;
			// not recovered: Method not found @1833880
			RoomManager roomManager4 = _0024hyCpkj;
			roomManager4._0024SwHrQB = _0024XsRLtQ;
			RoomManager roomManager5 = _0024hyCpkj;
			float time2 = Time.time;
			float num2 = time2 + 1.5f;
			roomManager5._0024FaNDBv = num2;
			if (~(roomManager._0024PBLtFb ? 1u : 0u) == 0)
			{
			}
			string text6 = _1.LobbyId__BackingField;
			object obj20 = _0024hyCpkj + 160;
			obj20 = text6;
			// not recovered: Method not found @1833880
			RoomManager roomManager6 = _0024hyCpkj;
			_0024mgHCdO._0024BqaEbo(roomManager6._0024zmtAXF);
			object obj21 = _0024hyCpkj + 80;
			obj21 = _0024drLKsr;
			// not recovered: Method not found @1833880
			RoomManager roomManager7 = _0024hyCpkj;
			roomManager7._0024gFSvdO = _0024zBUgCG;
			RoomManager roomManager8 = _0024hyCpkj;
			roomManager8._0024TqSyLa = _0024VnQcCN;
			RoomManager roomManager9 = _0024hyCpkj;
			float time3 = Time.time;
			RoomManager roomManager10 = _0024hyCpkj;
			float num3 = time3 + roomManager10.mergeInterval;
			roomManager9._0024ozfznm = num3;
			RoomManager roomManager11 = _0024hyCpkj;
			float time4 = Time.time;
			roomManager11._0024GtdcWU = time4;
			RoomManager roomManager12 = _0024hyCpkj;
			roomManager12._0024DbtWLS = 0;
			RoomManager roomManager13 = _0024hyCpkj;
			// not recovered: Method not found @29106C8
			RoomManager roomManager14 = _0024hyCpkj;
			bool flag8 = (byte)(~(_0024zBUgCG ? 1u : 0u)) != 0;
			float num4 = 0f;
			if (!flag8)
			{
				bool flag9 = (byte)(~(_0024XsRLtQ ? 1u : 0u)) != 0;
				object obj22 = !flag9;
				num4 = 0f;
				if (obj22 == null)
				{
					float time5 = Time.time;
					num4 = time5 + 9f;
				}
			}
			roomManager14._0024fTaSpu = num4;
			_0024hyCpkj._0024TslJIh();
			_0024hyCpkj._0024vAKMLI();
			// not recovered: Unmanaged memory load: [3CDB0D8]
			object _3 = 0;
			_0024hyCpkj._0024rLgniB((string)_3);
			return;
			IL_0070:
			if (_0024ewLzkt != null)
			{
				bool flag10 = (byte)(~(_0024XsRLtQ ? 1u : 0u)) != 0;
				object obj23 = !flag10;
				if (obj23 == null)
				{
					RoomManager roomManager15 = _0024hyCpkj;
					float time6 = Time.time;
					float value2 = time6 + 1.1107041E+09f;
					((Dictionary<System.__Canon, float>)(object)roomManager15._0024DTSHYD)[(System.__Canon)(object)_0024ewLzkt] = value2;
				}
			}
			_0024hyCpkj._0024UGLySj(_1.ResultCode__BackingField, _0024drLKsr, _0024zBUgCG, _0024XsRLtQ, _0024VnQcCN, _0024jlNafZ, _0024Lfpris);
		}

		[Token(Token = "0x6000873")]
		[Address(RVA = "0x1B05BE8", Offset = "0x1B01BE8", Length = "0x48")]
		internal void _0024BLcBKu(ref LeaveLobbyCallbackInfo _1)
		{
			_0024hyCpkj._0024UGLySj(Result.LobbyTooManyPlayers, _0024drLKsr, _0024zBUgCG, _0024XsRLtQ, _0024VnQcCN, _0024jlNafZ, _0024Lfpris);
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200012E")]
	private sealed class _0024FRlkeN
	{
		[Token(Token = "0x4000A50")]
		[FieldOffset(Offset = "0x10")]
		public Action _0024ZglABk;

		[Token(Token = "0x6000874")]
		[Address(RVA = "0x1B05C30", Offset = "0x1B01C30", Length = "0x8")]
		public _0024FRlkeN()
		{
		}

		[Token(Token = "0x6000875")]
		[Address(RVA = "0x1B05C38", Offset = "0x1B01C38", Length = "0x20")]
		internal void _0024dFEOyr(ref LeaveLobbyCallbackInfo _1)
		{
			// ILSpy could not decompile this member: Error decompiling @0600126F RoomManager.$FRlkeN.$dFEOyr: Index was outside the bounds of the array.
			// Please report the exception below,
			// along with the assembly it came from, at https://github.com/icsharpcode/ILSpy/issues/new
			// Error decompiling @0600126F RoomManager.$FRlkeN.$dFEOyr
			// in assembly "/var/tmp/dec-worker-8090/decompiler-jobs/59509df985dd300c873d7d6789b11921-1d3565ceb4a04ec9955fa6770573632c/unity-il2cpp-2680298988144339516/reconstructed/Assembly-CSharp.dll"
			//  ---> System.IndexOutOfRangeException: Index was outside the bounds of the array.
			//    at Internal.Runtime.CompilerHelpers.ThrowHelpers.ThrowIndexOutOfRangeException() in offset 5
			//    at ICSharpCode.Decompiler.Util.BitSet.get_Item(Int32 index) in BitSet.cs:line 65
			//    at ICSharpCode.Decompiler.IL.ILReader.ReadBlock(ImportedBlock block, CancellationToken cancellationToken) in ILReader.cs:line 567
			//    at ICSharpCode.Decompiler.IL.ILReader.ReadInstructions(CancellationToken cancellationToken) in ILReader.cs:line 506
			//    at ICSharpCode.Decompiler.IL.ILReader.ReadIL(MethodDefinitionHandle method, MethodBodyBlock body, GenericContext genericContext, ILFunctionKind kind, CancellationToken cancellationToken) in ILReader.cs:line 726
			//    at ICSharpCode.Decompiler.CSharp.CSharpDecompiler.DecompileBody(IMethod method, EntityDeclaration entityDecl, DecompileRun decompileRun, ITypeResolveContext decompilationContext, ExtensionInfo extensionInfo) in CSharpDecompiler.cs:line 2412
			// -- continuing with outer exception (ICSharpCode.Decompiler.DecompilerException) --
			// 
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200012F")]
	private sealed class _0024mYzEiw
	{
		[Token(Token = "0x4000A51")]
		[FieldOffset(Offset = "0x10")]
		public RoomManager _0024RlqScA;

		[Token(Token = "0x4000A52")]
		[FieldOffset(Offset = "0x18")]
		public LobbyModification _0024fqWWzO;

		[Token(Token = "0x4000A53")]
		[FieldOffset(Offset = "0x20")]
		public string _0024TQoILc;

		[Token(Token = "0x4000A54")]
		[FieldOffset(Offset = "0x28")]
		public string _0024kEXwfX;

		[Token(Token = "0x4000A55")]
		[FieldOffset(Offset = "0x30")]
		public string _0024MsAFNN;

		[Token(Token = "0x6000876")]
		[Address(RVA = "0x1B05C58", Offset = "0x1B01C58", Length = "0x8")]
		public _0024mYzEiw()
		{
		}

		[Token(Token = "0x6000877")]
		[Address(RVA = "0x1B05C60", Offset = "0x1B01C60", Length = "0xBC")]
		internal void _0024mxjuMH(ref UpdateLobbyCallbackInfo _1)
		{
			RoomManager roomManager = _0024RlqScA;
			roomManager._0024cVTbvV = false;
			_0024fqWWzO.Release();
			RoomManager roomManager2 = _0024RlqScA;
			bool flag = roomManager2._0024zmtAXF != _0024TQoILc;
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj != null)
			{
				return;
			}
			if (_1.ResultCode__BackingField != Result.NoChange)
			{
				bool flag3 = _1.ResultCode__BackingField == Result.Success;
				object obj2 = !flag3;
				if (obj2 != null)
				{
					RoomManager roomManager3 = _0024RlqScA;
					float time = Time.time;
					float num = time + 8f;
					roomManager3._0024FaNDBv = num;
					return;
				}
			}
			RoomManager roomManager4 = _0024RlqScA;
			object obj3 = _0024RlqScA + 432;
			roomManager4._0024zIdTaq = _0024kEXwfX;
			// not recovered: Method not found @1833880
			RoomManager roomManager5 = _0024RlqScA;
			object obj4 = _0024RlqScA + 336;
			roomManager5._0024TYOrEK = _0024MsAFNN;
			// not recovered: Method not found @1833880
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000130")]
	private sealed class _0024PEXLzt : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000A56")]
		[FieldOffset(Offset = "0x10")]
		private int _0024gzCbfs;

		[Token(Token = "0x4000A57")]
		[FieldOffset(Offset = "0x18")]
		private object _0024gXDBXN;

		[Token(Token = "0x4000A58")]
		[FieldOffset(Offset = "0x20")]
		public float _0024BdHIiW;

		[Token(Token = "0x4000A59")]
		[FieldOffset(Offset = "0x28")]
		public Action _0024YlChJQ;

		[Token(Token = "0x17000118")]
		private object _0024ZMneaX
		{
			[DebuggerHidden]
			[Token(Token = "0x600087B")]
			[Address(RVA = "0x1B05E0C", Offset = "0x1B01E0C", Length = "0x8")]
			get
			{
				return _0024gXDBXN;
			}
		}

		[Token(Token = "0x17000119")]
		private object _0024TuhcKq
		{
			[DebuggerHidden]
			[Token(Token = "0x600087D")]
			[Address(RVA = "0x1B05E4C", Offset = "0x1B01E4C", Length = "0x8")]
			get
			{
				return _0024gXDBXN;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6000878")]
		[Address(RVA = "0x1B05D1C", Offset = "0x1B01D1C", Length = "0x28")]
		public _0024PEXLzt(int _1)
		{
			_0024gzCbfs = _1;
		}

		[DebuggerHidden]
		[Token(Token = "0x6000879")]
		[Address(RVA = "0x1B05D44", Offset = "0x1B01D44", Length = "0x4")]
		private void _0024KruHaz()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $KruHaz
			this._0024KruHaz();
		}

		[Token(Token = "0x600087A")]
		[Address(RVA = "0x1B05D48", Offset = "0x1B01D48", Length = "0xC4")]
		private bool MoveNext()
		{
			if (_0024gzCbfs != 0)
			{
				if (_0024gzCbfs == 1)
				{
					Action action = _0024YlChJQ;
					_0024gzCbfs = -1;
					if (_0024YlChJQ == null)
					{
						NullReferenceException ex = new NullReferenceException();
						return (byte)(int)ex != 0;
					}
					// not recovered: Indirect call: v56.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4DC8]
				object obj = 0;
				_0024gzCbfs = -1;
				WaitForSeconds waitForSeconds = new WaitForSeconds(_0024BdHIiW);
				object obj2 = this + 24;
				obj2 = waitForSeconds;
				// not recovered: Method not found @1833880
				_0024gzCbfs = 1;
			}
			return _0024gzCbfs == 0;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600087C")]
		[Address(RVA = "0x1B05E14", Offset = "0x1B01E14", Length = "0x38")]
		private void _0024hNZldn()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $hNZldn
			this._0024hNZldn();
		}
	}

	[Token(Token = "0x2000131")]
	public class _0024RB
	{
	}

	[CompilerGenerated]
	[Token(Token = "0x4000983")]
	private static RoomManager _0024SyFQiE;

	[CompilerGenerated]
	[Token(Token = "0x4000984")]
	private static Action _0024SoBBha;

	[Token(Token = "0x4000985")]
	[FieldOffset(Offset = "0x20")]
	public string bucketId;

	[Token(Token = "0x4000986")]
	[FieldOffset(Offset = "0x28")]
	public uint maxPlayers;

	[Token(Token = "0x4000987")]
	[FieldOffset(Offset = "0x2C")]
	public int randomCodeLength;

	[Token(Token = "0x4000988")]
	[FieldOffset(Offset = "0x30")]
	public float refreshInterval;

	[Token(Token = "0x4000989")]
	[FieldOffset(Offset = "0x38")]
	public AudioClip joinClip;

	[Range(0f, 1f)]
	[Token(Token = "0x400098A")]
	[FieldOffset(Offset = "0x40")]
	public float joinVolume;

	[CompilerGenerated]
	[Token(Token = "0x400098B")]
	[FieldOffset(Offset = "0x48")]
	private string _0024CXcMXE;

	[CompilerGenerated]
	[Token(Token = "0x400098C")]
	[FieldOffset(Offset = "0x50")]
	private string _0024vxzzyN;

	[CompilerGenerated]
	[Token(Token = "0x400098D")]
	[FieldOffset(Offset = "0x58")]
	private int _0024XAnCoK;

	[CompilerGenerated]
	[Token(Token = "0x400098E")]
	[FieldOffset(Offset = "0x5C")]
	private bool _0024EeLtfN;

	[CompilerGenerated]
	[Token(Token = "0x400098F")]
	[FieldOffset(Offset = "0x60")]
	private string _0024LvZsCC;

	[CompilerGenerated]
	[Token(Token = "0x4000990")]
	[FieldOffset(Offset = "0x68")]
	private bool _0024gFSvdO;

	[CompilerGenerated]
	[Token(Token = "0x4000991")]
	[FieldOffset(Offset = "0x69")]
	private bool _0024TqSyLa;

	[Token(Token = "0x4000992")]
	[FieldOffset(Offset = "0x6C")]
	public float busyTimeout;

	[Token(Token = "0x4000993")]
	[FieldOffset(Offset = "0x70")]
	public float mergeInterval;

	[Token(Token = "0x4000994")]
	[FieldOffset(Offset = "0x74")]
	public float mergeWindow;

	[Token(Token = "0x4000995")]
	[FieldOffset(Offset = "0x78")]
	public float codeMergeWindow;

	[Token(Token = "0x4000996")]
	[FieldOffset(Offset = "0x7C")]
	public int codeTries;

	[Token(Token = "0x4000997")]
	[FieldOffset(Offset = "0x80")]
	public float versionCheckEvery;

	[CompilerGenerated]
	[Token(Token = "0x4000998")]
	[FieldOffset(Offset = "0x88")]
	private string _0024WYnFbH;

	[Token(Token = "0x4000999")]
	private const string _0024PsKpnu = "CODE";

	[Token(Token = "0x400099A")]
	private const string _0024bKAZuJ = "MODE";

	[Token(Token = "0x400099B")]
	private const string _0024EFIbuh = "VER";

	[Token(Token = "0x400099C")]
	private const string _0024guVmpC = "training";

	[Token(Token = "0x400099D")]
	private const string _0024pkwpuK = "WAS";

	[Token(Token = "0x400099E")]
	private const string _0024xeKTJi = "WAR";

	[Token(Token = "0x400099F")]
	private const string _0024iesUas = "TOP";

	[Token(Token = "0x40009A0")]
	public const byte _0024GLcmvc = 51;

	[Token(Token = "0x40009A1")]
	private const int _0024fTcOHi = 20;

	[Token(Token = "0x40009A2")]
	private const string _0024vqGurA = "ABCDEFGHJKLMNPQRSTUVWXYZ";

	[Token(Token = "0x40009A3")]
	[FieldOffset(Offset = "0x90")]
	private ProductUserId _0024RMAdzb;

	[Token(Token = "0x40009A4")]
	private const float _0024nYntJP = 20f;

	[Token(Token = "0x40009A5")]
	[FieldOffset(Offset = "0x98")]
	private int _0024bmFZlz;

	[Token(Token = "0x40009A6")]
	[FieldOffset(Offset = "0x9C")]
	private float _0024xsCeyd;

	[Token(Token = "0x40009A7")]
	[FieldOffset(Offset = "0xA0")]
	private string _0024zmtAXF;

	[Token(Token = "0x40009A8")]
	[FieldOffset(Offset = "0xA8")]
	private bool _0024VajFhv;

	[Token(Token = "0x40009A9")]
	[FieldOffset(Offset = "0xAC")]
	private float _0024aHQlUP;

	[Token(Token = "0x40009AA")]
	[FieldOffset(Offset = "0xB0")]
	private float _0024PLMAiI;

	[Token(Token = "0x40009AB")]
	[FieldOffset(Offset = "0xB4")]
	private float _0024ozfznm;

	[Token(Token = "0x40009AC")]
	[FieldOffset(Offset = "0xB8")]
	private bool _0024TBOPSW;

	[Token(Token = "0x40009AD")]
	[FieldOffset(Offset = "0xB9")]
	private bool _0024NBXgcl;

	[Token(Token = "0x40009AE")]
	[FieldOffset(Offset = "0xBA")]
	private bool _0024iydBtf;

	[Token(Token = "0x40009AF")]
	[FieldOffset(Offset = "0xBB")]
	private bool _0024WnHxMn;

	[Token(Token = "0x40009B0")]
	[FieldOffset(Offset = "0xBC")]
	private float _0024gUcrKj;

	[Token(Token = "0x40009B1")]
	[FieldOffset(Offset = "0xC0")]
	private int _0024uaUlGp;

	[Token(Token = "0x40009B2")]
	[FieldOffset(Offset = "0xC8")]
	private AudioSource _0024mktgnT;

	[Token(Token = "0x40009B3")]
	[FieldOffset(Offset = "0xD0")]
	private float _0024EntUVk;

	[Token(Token = "0x40009B4")]
	[FieldOffset(Offset = "0xD4")]
	private float _0024GtdcWU;

	[Token(Token = "0x40009B5")]
	[FieldOffset(Offset = "0xD8")]
	private bool _0024iuNxbH;

	[Token(Token = "0x40009B6")]
	[FieldOffset(Offset = "0xDC")]
	private int _0024xDLJts;

	[Token(Token = "0x40009B7")]
	[FieldOffset(Offset = "0xE0")]
	public float emptyRoomTime;

	[Token(Token = "0x40009B8")]
	[FieldOffset(Offset = "0xE4")]
	public float lostRoomTime;

	[Token(Token = "0x40009B9")]
	[FieldOffset(Offset = "0xE8")]
	private readonly Dictionary<string, float> _0024DTSHYD;

	[Token(Token = "0x40009BA")]
	[FieldOffset(Offset = "0xF0")]
	private readonly Dictionary<string, int> _0024vVEisL;

	[Token(Token = "0x40009BB")]
	[FieldOffset(Offset = "0xF8")]
	private float _0024TlDQxI;

	[Token(Token = "0x40009BC")]
	[FieldOffset(Offset = "0xFC")]
	private int _0024QKLKEn;

	[Token(Token = "0x40009BD")]
	[FieldOffset(Offset = "0x100")]
	private string _0024dOXRSV;

	[Token(Token = "0x40009BE")]
	[FieldOffset(Offset = "0x108")]
	private float _0024JhxKZv;

	[Token(Token = "0x40009BF")]
	[FieldOffset(Offset = "0x10C")]
	private bool _0024kiikBD;

	[Token(Token = "0x40009C0")]
	[FieldOffset(Offset = "0x110")]
	private float _0024iIayIR;

	[Token(Token = "0x40009C1")]
	[FieldOffset(Offset = "0x114")]
	private float _0024RicGkI;

	[Token(Token = "0x40009C2")]
	[FieldOffset(Offset = "0x118")]
	private string _0024sAesNg;

	[Token(Token = "0x40009C3")]
	[FieldOffset(Offset = "0x120")]
	private ulong _0024taQOss;

	[Token(Token = "0x40009C4")]
	[FieldOffset(Offset = "0x128")]
	private readonly List<KeyValuePair<string, float>> _0024zZyQmL;

	[Token(Token = "0x40009C5")]
	[FieldOffset(Offset = "0x130")]
	private readonly HashSet<string> _0024bStCri;

	[Token(Token = "0x40009C6")]
	[FieldOffset(Offset = "0x138")]
	private float _0024fTaSpu;

	[Token(Token = "0x40009C7")]
	[FieldOffset(Offset = "0x13C")]
	private float _0024HPmrJd;

	[Token(Token = "0x40009C8")]
	[FieldOffset(Offset = "0x140")]
	private float _0024jJGEpw;

	[Token(Token = "0x40009C9")]
	[FieldOffset(Offset = "0x148")]
	private string _0024PbNFSr;

	[Token(Token = "0x40009CA")]
	[FieldOffset(Offset = "0x150")]
	private string _0024TYOrEK;

	[Token(Token = "0x40009CB")]
	[FieldOffset(Offset = "0x158")]
	private float _0024FaNDBv;

	[Token(Token = "0x40009CC")]
	[FieldOffset(Offset = "0x15C")]
	private bool _0024cVTbvV;

	[Token(Token = "0x40009CD")]
	[FieldOffset(Offset = "0x15D")]
	private bool _0024SwHrQB;

	[Token(Token = "0x40009CE")]
	[FieldOffset(Offset = "0x160")]
	public int spareSlots;

	[Token(Token = "0x40009CF")]
	[FieldOffset(Offset = "0x164")]
	public uint staffSlots;

	[Token(Token = "0x40009D0")]
	[FieldOffset(Offset = "0x168")]
	public uint trainingPlayers;

	[Token(Token = "0x40009D1")]
	[FieldOffset(Offset = "0x16C")]
	public uint comfyPlayers;

	[Token(Token = "0x40009D2")]
	[FieldOffset(Offset = "0x170")]
	private bool _0024KsxFcP;

	[Token(Token = "0x40009D3")]
	private const string _0024HMkRiY = "ZONE";

	[Token(Token = "0x40009D4")]
	[FieldOffset(Offset = "0x171")]
	private bool _0024PBLtFb;

	[Token(Token = "0x40009D5")]
	public const byte _0024SWruRt = 54;

	[Token(Token = "0x40009D6")]
	[FieldOffset(Offset = "0x174")]
	public int smallRoom;

	[Token(Token = "0x40009D7")]
	[FieldOffset(Offset = "0x178")]
	public int tinyRoom;

	[Token(Token = "0x40009D8")]
	[FieldOffset(Offset = "0x17C")]
	public float gatherEvery;

	[Token(Token = "0x40009D9")]
	[FieldOffset(Offset = "0x180")]
	public float gatherAfter;

	[Token(Token = "0x40009DA")]
	[FieldOffset(Offset = "0x184")]
	public float gatherNotice;

	[Token(Token = "0x40009DB")]
	private const int _0024fsJbry = 4;

	[Token(Token = "0x40009DC")]
	private const int _0024dQSjCt = 4;

	[Token(Token = "0x40009DD")]
	[FieldOffset(Offset = "0x188")]
	private int _0024DbtWLS;

	[Token(Token = "0x40009DE")]
	[FieldOffset(Offset = "0x18C")]
	private float _0024ZkpfdI;

	[Token(Token = "0x40009DF")]
	[FieldOffset(Offset = "0x190")]
	private float _0024GSzxeE;

	[Token(Token = "0x40009E0")]
	[FieldOffset(Offset = "0x198")]
	private string _0024buwxHn;

	[Token(Token = "0x40009E1")]
	[FieldOffset(Offset = "0x1A0")]
	private string _0024FlAjnm;

	[Token(Token = "0x40009E2")]
	[FieldOffset(Offset = "0x1A8")]
	private float _0024qOOWXQ;

	[Token(Token = "0x40009E3")]
	[FieldOffset(Offset = "0x1AC")]
	public float codeRoomTime;

	[CompilerGenerated]
	[Token(Token = "0x40009E4")]
	[FieldOffset(Offset = "0x1B0")]
	private string _0024zIdTaq;

	[Token(Token = "0x40009E5")]
	[FieldOffset(Offset = "0x1B8")]
	public readonly List<_0024MSbhlf> Servers;

	[CompilerGenerated]
	[Token(Token = "0x40009E6")]
	[FieldOffset(Offset = "0x1C0")]
	private bool _0024YdsBBn;

	[Token(Token = "0x40009E7")]
	[FieldOffset(Offset = "0x1C4")]
	private float _0024bEPrUw;

	[Token(Token = "0x40009E8")]
	private const int _0024MGsXAQ = 3;

	[Token(Token = "0x170000FF")]
	public static RoomManager _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x60007B2")]
		[Address(RVA = "0x1AFA9E8", Offset = "0x1AF69E8", Length = "0x48")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4C08]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
			return (RoomManager)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007B3")]
		[Address(RVA = "0x1AFAA30", Offset = "0x1AF6A30", Length = "0x58")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD4C08]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000100")]
	public string _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x60007B6")]
		[Address(RVA = "0x1AFAC38", Offset = "0x1AF6C38", Length = "0x8")]
		get
		{
			return _0024CXcMXE;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007B7")]
		[Address(RVA = "0x1AFAC40", Offset = "0x1AF6C40", Length = "0x8")]
		private set
		{
			object obj = this + 72;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000101")]
	public string _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x60007B8")]
		[Address(RVA = "0x1AFAC48", Offset = "0x1AF6C48", Length = "0x8")]
		get
		{
			return _0024vxzzyN;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007B9")]
		[Address(RVA = "0x1AFAC50", Offset = "0x1AF6C50", Length = "0x8")]
		private set
		{
			object obj = this + 80;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000102")]
	public int _0024rBVOZE
	{
		[CompilerGenerated]
		[Token(Token = "0x60007BA")]
		[Address(RVA = "0x1AFAC58", Offset = "0x1AF6C58", Length = "0x8")]
		get
		{
			return _0024XAnCoK;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007BB")]
		[Address(RVA = "0x1AFAC60", Offset = "0x1AF6C60", Length = "0x8")]
		private set
		{
			_0024XAnCoK = value;
		}
	}

	[Token(Token = "0x17000103")]
	public bool _0024RDPaOs
	{
		[CompilerGenerated]
		[Token(Token = "0x60007BC")]
		[Address(RVA = "0x1AFAC68", Offset = "0x1AF6C68", Length = "0x8")]
		get
		{
			return _0024EeLtfN;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007BD")]
		[Address(RVA = "0x1AFAC70", Offset = "0x1AF6C70", Length = "0x8")]
		private set
		{
			_0024EeLtfN = value;
		}
	}

	[Token(Token = "0x17000104")]
	public bool _0024yOjqiO
	{
		[Token(Token = "0x60007BE")]
		[Address(RVA = "0x1AFAC78", Offset = "0x1AF6C78", Length = "0x10")]
		get
		{
			return _0024RMAdzb != null;
		}
	}

	[Token(Token = "0x17000105")]
	public bool _0024WGppCI
	{
		[Token(Token = "0x60007BF")]
		[Address(RVA = "0x1AF9788", Offset = "0x1AF5788", Length = "0x20")]
		get
		{
			bool flag = string.IsNullOrEmpty(_0024zmtAXF);
			object obj = !flag;
			return (byte)(1 & obj) != 0;
		}
	}

	[Token(Token = "0x17000106")]
	public string _0024OrCBuW
	{
		[CompilerGenerated]
		[Token(Token = "0x60007C0")]
		[Address(RVA = "0x1AFAC88", Offset = "0x1AF6C88", Length = "0x8")]
		get
		{
			return _0024LvZsCC;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007C1")]
		[Address(RVA = "0x1AFAC90", Offset = "0x1AF6C90", Length = "0x8")]
		private set
		{
			object obj = this + 96;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000107")]
	public ProductUserId _0024IVYkWz
	{
		[Token(Token = "0x60007C2")]
		[Address(RVA = "0x1AFAC98", Offset = "0x1AF6C98", Length = "0x8")]
		get
		{
			return _0024RMAdzb;
		}
	}

	[Token(Token = "0x17000108")]
	public bool _0024qpRVuG
	{
		[CompilerGenerated]
		[Token(Token = "0x60007C3")]
		[Address(RVA = "0x1AFACA0", Offset = "0x1AF6CA0", Length = "0x8")]
		get
		{
			return _0024gFSvdO;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007C4")]
		[Address(RVA = "0x1AFACA8", Offset = "0x1AF6CA8", Length = "0x8")]
		private set
		{
			_0024gFSvdO = value;
		}
	}

	[Token(Token = "0x17000109")]
	public bool _0024eBNpgR
	{
		[CompilerGenerated]
		[Token(Token = "0x60007C5")]
		[Address(RVA = "0x1AFACB0", Offset = "0x1AF6CB0", Length = "0x8")]
		get
		{
			return _0024TqSyLa;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007C6")]
		[Address(RVA = "0x1AFACB8", Offset = "0x1AF6CB8", Length = "0x8")]
		private set
		{
			_0024TqSyLa = value;
		}
	}

	[Token(Token = "0x1700010A")]
	public bool _0024vnTxuA
	{
		[Token(Token = "0x60007C7")]
		[Address(RVA = "0x1AFACC0", Offset = "0x1AF6CC0", Length = "0x3C")]
		get
		{
			bool flag = string.IsNullOrEmpty(_0024zmtAXF);
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj == null && ~(_0024gFSvdO ? 1u : 0u) == 0)
			{
				object obj2 = _0024XAnCoK - 2;
				bool flag3 = (nint)obj2 < 0;
				int num = _0024XAnCoK ^ 2;
				int num2 = _0024XAnCoK ^ obj2;
				int num3 = num & num2;
				bool flag4 = num3 < 0;
				bool flag5 = flag3 == flag4;
				return !flag5;
			}
			return false;
		}
	}

	[Token(Token = "0x1700010B")]
	public bool _0024lcpame
	{
		[Token(Token = "0x60007C8")]
		[Address(RVA = "0x1AFACFC", Offset = "0x1AF6CFC", Length = "0x6C")]
		get
		{
			if (~(_0024VajFhv ? 1u : 0u) == 0)
			{
				return true;
			}
			return _0024SQNFQT._0024lcpame;
		}
	}

	[Token(Token = "0x1700010C")]
	public string _0024FWzkhM
	{
		[Token(Token = "0x60007C9")]
		[Address(RVA = "0x1AFAD68", Offset = "0x1AF6D68", Length = "0x8")]
		get
		{
			return _0024zmtAXF;
		}
	}

	[Token(Token = "0x1700010D")]
	public string _0024rmOuMZ
	{
		[CompilerGenerated]
		[Token(Token = "0x60007CA")]
		[Address(RVA = "0x1AFAD70", Offset = "0x1AF6D70", Length = "0x8")]
		get
		{
			return _0024WYnFbH;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007CB")]
		[Address(RVA = "0x1AFAD78", Offset = "0x1AF6D78", Length = "0x8")]
		private set
		{
			object obj = this + 136;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700010E")]
	public static string _0024nlBMfZ
	{
		[Token(Token = "0x60007CC")]
		[Address(RVA = "0x1AEB458", Offset = "0x1AE7458", Length = "0x50")]
		get
		{
			return Application.version;
		}
	}

	[Token(Token = "0x1700010F")]
	private static string _0024dYERMN
	{
		[Token(Token = "0x60007CD")]
		[Address(RVA = "0x1AFAD80", Offset = "0x1AF6D80", Length = "0xA8")]
		get
		{
			bool isEditor = Application.isEditor;
			string text = _0024nlBMfZ;
			if (isEditor)
			{
				if (text != null)
				{
					string text2 = text.Replace('.', '-');
					// not recovered: Unmanaged memory load: [3CDB0A0]
					object obj = 0;
					return (string)obj + text2;
				}
				return (string)(object)new NullReferenceException();
			}
			return text;
		}
	}

	[Token(Token = "0x17000110")]
	public string _0024nYEpEC
	{
		[CompilerGenerated]
		[Token(Token = "0x60007CE")]
		[Address(RVA = "0x1AFAE28", Offset = "0x1AF6E28", Length = "0x8")]
		get
		{
			return _0024zIdTaq;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007CF")]
		[Address(RVA = "0x1AFAE30", Offset = "0x1AF6E30", Length = "0x10")]
		private set
		{
			object obj = this + 432;
			_0024zIdTaq = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000111")]
	public string _0024COwAOF
	{
		[Token(Token = "0x60007D0")]
		[Address(RVA = "0x1AFAE40", Offset = "0x1AF6E40", Length = "0x2C")]
		get
		{
			bool flag = string.IsNullOrEmpty(_0024zmtAXF);
			bool flag2 = !flag;
			object obj = !flag2;
			string result = null;
			if (obj == null)
			{
				result = _0024PbNFSr;
			}
			return result;
		}
	}

	[Token(Token = "0x17000112")]
	public uint _0024JUAOow
	{
		[Token(Token = "0x60007D1")]
		[Address(RVA = "0x1AF990C", Offset = "0x1AF590C", Length = "0x1C")]
		get
		{
			if (!_0024TqSyLa)
			{
				object obj = 40;
			}
			else
			{
				object obj = 360;
			}
			// not recovered: Unmanaged memory load: [this @ X0 (RoomManager)+v16 @ X8_v2]
			return 0u;
		}
	}

	[Token(Token = "0x17000113")]
	public string _0024BJlIFZ
	{
		[Token(Token = "0x60007D2")]
		[Address(RVA = "0x1AF9860", Offset = "0x1AF5860", Length = "0xAC")]
		get
		{
			if (string.IsNullOrEmpty(_0024zmtAXF))
			{
				// not recovered: Unmanaged memory load: [3CD4A78]
				return (string)0;
			}
			if (~(_0024TqSyLa ? 1u : 0u) == 0)
			{
				// not recovered: Unmanaged memory load: [3CDAFF8]
				return (string)0;
			}
			if (!_0024gFSvdO)
			{
				// not recovered: Unmanaged memory load: [3CDAFF0]
				return (string)0;
			}
			// not recovered: Unmanaged memory load: [3CDB000]
			return (string)0;
		}
	}

	[Token(Token = "0x17000114")]
	public bool _0024jOehAC
	{
		[Token(Token = "0x60007D3")]
		[Address(RVA = "0x1AFAE6C", Offset = "0x1AF6E6C", Length = "0x68")]
		get
		{
			bool flag = string.IsNullOrEmpty(_0024zmtAXF);
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj == null && _0024RMAdzb != null)
			{
				ProductUserId productUserId = _0024RMAdzb;
				if ((object)_0024RMAdzb != null)
				{
					nint num = (nint)productUserId;
					// not recovered: Indirect call: [v32 @ X8_v1 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
					string text = default;
					return _0024PbNFSr == text;
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			return false;
		}
	}

	[Token(Token = "0x17000115")]
	private LobbyInterface _0024PrXNTc
	{
		[Token(Token = "0x60007D4")]
		[Address(RVA = "0x1AFAED4", Offset = "0x1AF6ED4", Length = "0x60")]
		get
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			if (instance != null)
			{
				return instance.GetEOSLobbyInterface();
			}
			return (LobbyInterface)(object)new NullReferenceException();
		}
	}

	[Token(Token = "0x17000116")]
	private static int _0024GIXhmU
	{
		[Token(Token = "0x60007FA")]
		[Address(RVA = "0x1AFF63C", Offset = "0x1AFB63C", Length = "0x158")]
		get
		{
			DateTimeOffset now = DateTimeOffset.Now;
			DateTimeOffset dateTimeOffset = default;
			TimeSpan offset = dateTimeOffset.Offset;
			TimeSpan timeSpan = default;
			double totalHours = timeSpan.TotalHours;
			// not recovered: Method not found @3AE3D50
			double num;
			double num2;
			double num3 = default;
			if (totalHours < 0.0)
			{
				if (totalHours == -0.5)
				{
					num = -1.0;
					num2 = num3;
					goto IL_0140;
				}
				num2 = totalHours + -0.5;
				// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
			}
			else
			{
				if (totalHours == 0.5)
				{
					num = 1.0;
					num2 = num3;
					goto IL_0140;
				}
				num2 = totalHours + 0.5;
				// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			}
			goto IL_018a;
			IL_0140:
			double num4 = num2 + num;
			object obj = num2 & 1;
			bool flag = obj == null;
			object obj2 = !flag;
			if (obj2 != null)
			{
				num2 = num4;
			}
			goto IL_018a;
			IL_018a:
			return (int)num2;
		}
	}

	[Token(Token = "0x17000117")]
	public bool _0024HjHnKL
	{
		[CompilerGenerated]
		[Token(Token = "0x600081F")]
		[Address(RVA = "0x1B015FC", Offset = "0x1AFD5FC", Length = "0x8")]
		get
		{
			return _0024YdsBBn;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000820")]
		[Address(RVA = "0x1B01604", Offset = "0x1AFD604", Length = "0x8")]
		private set
		{
			_0024YdsBBn = value;
		}
	}

	[Token(Token = "0x14000002")]
	public static event Action _0024OzKTqy
	{
		[CompilerGenerated]
		[Token(Token = "0x60007B4")]
		[Address(RVA = "0x1AFAA88", Offset = "0x1AF6A88", Length = "0xD8")]
		add
		{
			// not recovered: Unmanaged memory load: [3CD4C08]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v45 @ X8_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v47 @ X8_v4+8]
			Delegate obj5 = (Delegate)0;
			Delegate obj10 = default;
			while (true)
			{
				Delegate obj6 = Delegate.Combine(obj5, value);
				if ((object)obj6 != null && obj6 != obj4)
				{
					break;
				}
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v90 @ X9_v3+98]
				object obj8 = (nint)0 + (nint)8;
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj9 = (((object)obj10 != obj5) ? obj10 : obj5);
				// not recovered: Unmanaged memory load: [v90 @ X9_v3+98]
				object obj11 = (nint)0 + (nint)8;
				// not recovered: Method not found @1835088
				bool flag = (object)obj9 != obj5;
				obj5 = obj9;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
		[CompilerGenerated]
		[Token(Token = "0x60007B5")]
		[Address(RVA = "0x1AFAB60", Offset = "0x1AF6B60", Length = "0xD8")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CD4C08]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v45 @ X8_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v47 @ X8_v4+8]
			Delegate obj5 = (Delegate)0;
			Delegate obj10 = default;
			while (true)
			{
				Delegate obj6 = Delegate.Remove(obj5, value);
				if ((object)obj6 != null && obj6 != obj4)
				{
					break;
				}
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v90 @ X9_v3+98]
				object obj8 = (nint)0 + (nint)8;
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj9 = (((object)obj10 != obj5) ? obj10 : obj5);
				// not recovered: Unmanaged memory load: [v90 @ X9_v3+98]
				object obj11 = (nint)0 + (nint)8;
				// not recovered: Method not found @1835088
				bool flag = (object)obj9 != obj5;
				obj5 = obj9;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
	}

	[Token(Token = "0x60007D5")]
	[Address(RVA = "0x1AFAF34", Offset = "0x1AF6F34", Length = "0x128")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v5+98]
		object obj3 = 0;
		bool flag = (UnityEngine.Object)obj3 != null;
		bool flag2 = !flag;
		object obj4 = 0;
		if (!flag2)
		{
			object obj5 = obj;
			// not recovered: Unmanaged memory load: [v90 @ X8_v16+98]
			object obj6 = 0;
			bool flag3 = (UnityEngine.Object)obj6 != this;
			bool flag4 = !flag3;
			obj4 = 0;
			if (!flag4)
			{
				UnityEngine.Object.Destroy(this);
				return;
			}
		}
		object obj7 = obj;
		// not recovered: Unmanaged memory load: [v98 @ X8_v10+98]
		object obj8 = 0;
		obj8 = this;
		object obj9 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60007D6")]
	[Address(RVA = "0x1AFB05C", Offset = "0x1AF705C", Length = "0xD4")]
	private void Start()
	{
		GameObject gameObject = base.gameObject;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj = 0;
		// not recovered: Method not found @1E8AC94
		object obj2 = this + 200;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		((AudioSource)obj2).spatialBlend = 0f;
		((AudioSource)obj2).playOnAwake = false;
		Loudness._0024bXEbpR((AudioSource)obj2);
		Login();
	}

	[Token(Token = "0x60007D7")]
	[Address(RVA = "0x1AFB3CC", Offset = "0x1AF73CC", Length = "0x7A8")]
	private void Update()
	{
		if (~(_0024EeLtfN ? 1u : 0u) == 0)
		{
			float time = Time.time;
			float num = time - _0024PLMAiI;
			double num2 = busyTimeout;
			if (num > busyTimeout)
			{
				int num3 = _0024uaUlGp + 1;
				_0024uaUlGp = num3;
				if (~(_0024WnHxMn ? 1u : 0u) == 0 && string.IsNullOrEmpty(_0024zmtAXF))
				{
					_0024TBOPSW = true;
					float time2 = Time.time;
					num = time2 + 3f;
					_0024gUcrKj = num;
					num2 = 3.0;
				}
				if (~(_0024KsxFcP ? 1u : 0u) == 0 && string.IsNullOrEmpty(_0024zmtAXF))
				{
					_0024NBXgcl = true;
					float time3 = Time.time;
					num = time3 + 3f;
					_0024gUcrKj = num;
					num2 = 3.0;
				}
				bool flag = string.IsNullOrEmpty(_0024zmtAXF);
				bool flag2 = !flag;
				// not recovered: Unmanaged memory load: [3CDB0F8]
				object obj = 0;
				object obj2 = !flag2;
				object obj3 = ~obj2;
				if (obj3 != null)
				{
					// not recovered: Unmanaged memory load: [3CDB0D8]
					obj = 0;
				}
				object obj4 = this + 72;
				obj4 = obj;
				// not recovered: Method not found @1833880
				int num25 = 0;
				int num26 = 0;
				int num27 = 0;
			}
		}
		bool flag3 = _0024RMAdzb != null;
		bool flag4 = !flag3;
		object obj5 = !flag4;
		if (obj5 == null && _0024xsCeyd > 0f)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (realtimeSinceStartup > _0024xsCeyd)
			{
				Login();
			}
		}
		_0024mgHCdO._0024CRrKtC();
		_0024vaTGWM();
		_0024hHaKYK();
		if (_0024dOXRSV != null)
		{
			float time4 = Time.time;
			if (time4 > _0024JhxKZv)
			{
				object obj6 = this + 256;
				_0024dOXRSV = null;
				// not recovered: Method not found @1833880
			}
			else if (_0024RMAdzb != null)
			{
				bool flag5 = (byte)(~(_0024EeLtfN ? 1u : 0u)) != 0;
				object obj7 = !flag5;
				if (obj7 == null)
				{
					bool flag6 = (byte)(~(_0024kiikBD ? 1u : 0u)) != 0;
					object obj8 = !flag6;
					if (obj8 == null)
					{
						float time5 = Time.time;
						if (!(time5 < _0024gUcrKj))
						{
							_0024NJZMZt(_0024dOXRSV);
						}
					}
				}
			}
		}
		if (_0024RMAdzb != null)
		{
			bool flag7 = (byte)(~(_0024EeLtfN ? 1u : 0u)) != 0;
			object obj9 = !flag7;
			if (obj9 == null)
			{
				float time6 = Time.time;
				if (!(time6 < _0024EntUVk))
				{
					float time7 = Time.time;
					float num4 = time7 + versionCheckEvery;
					_0024EntUVk = num4;
					_0024WQkmwM();
				}
			}
		}
		if (~(_0024TBOPSW ? 1u : 0u) == 0)
		{
			if (string.IsNullOrEmpty(_0024zmtAXF))
			{
				if (_0024RMAdzb != null)
				{
					bool flag8 = (byte)(~(_0024EeLtfN ? 1u : 0u)) != 0;
					object obj10 = !flag8;
					if (obj10 == null)
					{
						float time8 = Time.time;
						if (!(time8 < _0024gUcrKj))
						{
							_0024VfoFzz();
						}
					}
				}
			}
			else
			{
				_0024TBOPSW = false;
			}
		}
		if (~(_0024iydBtf ? 1u : 0u) == 0 && _0024RMAdzb != null)
		{
			bool flag9 = (byte)(~(_0024EeLtfN ? 1u : 0u)) != 0;
			object obj11 = !flag9;
			if (obj11 == null)
			{
				float time9 = Time.time;
				if (!(time9 < _0024gUcrKj))
				{
					_0024iydBtf = false;
					if (_0024lcpame)
					{
						_0024Jflghp();
					}
					else
					{
						bool flag10 = string.IsNullOrEmpty(_0024zmtAXF);
						bool flag11 = !flag10;
						object obj12 = !flag11;
						if (obj12 != null || ~(_0024TqSyLa ? 1u : 0u) == 0)
						{
							_0024VfoFzz();
						}
					}
				}
			}
		}
		if (~(_0024NBXgcl ? 1u : 0u) == 0 && _0024RMAdzb != null)
		{
			bool flag12 = (byte)(~(_0024EeLtfN ? 1u : 0u)) != 0;
			object obj13 = !flag12;
			if (obj13 == null)
			{
				float time10 = Time.time;
				if (!(time10 < _0024gUcrKj))
				{
					_0024KjmesM();
				}
			}
		}
		bool flag13 = string.IsNullOrEmpty(_0024zmtAXF);
		bool flag14 = !flag13;
		object obj14 = !flag14;
		if (obj14 == null)
		{
			bool flag15 = _0024uJNaVh._0024ZMneaX;
			bool flag16 = !flag15;
			object obj15 = !flag16;
			if (obj15 != null || _0024mgHCdO._0024yOjqiO)
			{
				_0024Jflghp();
			}
		}
		bool flag17 = string.IsNullOrEmpty(_0024zmtAXF);
		bool flag18 = !flag17;
		object obj16 = !flag18;
		if (obj16 != null)
		{
			return;
		}
		float time11 = Time.time;
		if (!(time11 < _0024aHQlUP))
		{
			float time12 = Time.time;
			float num5 = time12 + refreshInterval;
			_0024aHQlUP = num5;
			_0024TslJIh();
		}
		if (_0024XAnCoK >= 2)
		{
			float time13 = Time.time;
			_0024GtdcWU = time13;
		}
		bool flag19 = (byte)(~(_0024gFSvdO ? 1u : 0u)) != 0;
		object obj17 = !flag19;
		if (obj17 != null || ~(_0024TqSyLa ? 1u : 0u) == 0)
		{
			bool flag20 = (byte)(~(_0024EeLtfN ? 1u : 0u)) != 0;
			object obj18 = !flag20;
			if (obj18 == null && _0024DzitgT())
			{
				bool flag21 = ((Dictionary<System.__Canon, int>)(object)_0024vVEisL).TryGetValue((System.__Canon)(object)_0024zmtAXF, out int value);
				int num6 = value + 1;
				((Dictionary<System.__Canon, int>)(object)_0024vVEisL)[(System.__Canon)(object)_0024zmtAXF] = num6;
				float time14 = Time.time;
				object obj19 = num6 * 1110704128;
				// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
				float value2 = time14 + (float)obj19;
				((Dictionary<System.__Canon, float>)(object)_0024DTSHYD)[(System.__Canon)(object)_0024zmtAXF] = value2;
				int num7 = _0024QKLKEn + 1;
				_0024QKLKEn = num7;
				float time15 = Time.time;
				object obj20 = _0024QKLKEn * 2863311531L;
				object obj21 = 715827882 + obj20;
				bool flag22 = (nint)obj21 < 1431655765;
				object obj22 = !flag22;
				object obj23 = ~obj22;
				object obj24 = ~obj23;
				double num8 = ((obj24 != null) ? 20.0 : 1119092736.0);
				float num9 = time15 + (float)num8;
				_0024TlDQxI = num9;
				if (~(_0024TqSyLa ? 1u : 0u) == 0)
				{
					_0024KjmesM();
				}
				else
				{
					_0024VfoFzz();
				}
				return;
			}
		}
		_0024hoHdxz();
		float time16 = Time.time;
		float num10 = time16 - _0024GtdcWU;
		bool flag23 = string.IsNullOrEmpty(_0024zmtAXF);
		bool flag24 = !flag23;
		object obj25 = !flag24;
		if (obj25 == null && ~(_0024gFSvdO ? 1u : 0u) == 0 && _0024XAnCoK <= 1)
		{
			bool flag25 = (byte)(~(_0024EeLtfN ? 1u : 0u)) != 0;
			object obj26 = !flag25;
			if (obj26 == null)
			{
				float time17 = Time.time;
				if (!(time17 < _0024ozfznm))
				{
					float time18 = Time.time;
					double num11 = (double)mergeInterval * 1.5;
					double num12 = ((!(num10 < mergeWindow)) ? num11 : ((double)mergeInterval));
					float num13 = UnityEngine.Random.Range(0f, 2f);
					float num14 = time18 + (float)num12;
					// not recovered: Unmanaged memory load: [3CDB0E0]
					object _ = 0;
					// not recovered: Unmanaged memory load: [3CDB0E8]
					object _2 = 0;
					float num15 = num14 + num13;
					_0024ozfznm = num15;
					_0024sMweSG((string)_, (string)_2);
				}
			}
		}
		if (~(_0024TqSyLa ? 1u : 0u) == 0)
		{
			bool flag26 = (byte)(~(_0024EeLtfN ? 1u : 0u)) != 0;
			object obj27 = !flag26;
			if (obj27 == null && _0024XAnCoK <= 1)
			{
				float time19 = Time.time;
				if (!(time19 < _0024ozfznm))
				{
					float time20 = Time.time;
					double num16 = ((!(num10 < mergeWindow)) ? 2.0 : 1.0);
					float num17 = UnityEngine.Random.Range(0f, 2f);
					double num18 = num16 * (double)mergeInterval;
					// not recovered: Unmanaged memory load: [3CDB0E0]
					object _3 = 0;
					// not recovered: Unmanaged memory load: [3CDB0F0]
					object _4 = 0;
					float num19 = time20 + (float)num18;
					float num20 = num17 + num19;
					_0024ozfznm = num20;
					_0024sMweSG((string)_3, (string)_4);
				}
			}
		}
		bool flag27 = (byte)(~(_0024gFSvdO ? 1u : 0u)) != 0;
		object obj28 = !flag27;
		if (obj28 != null)
		{
			return;
		}
		bool flag28 = (byte)(~(_0024TqSyLa ? 1u : 0u)) != 0;
		object obj29 = !flag28;
		if (obj29 != null)
		{
			return;
		}
		bool flag29 = (byte)(~(_0024EeLtfN ? 1u : 0u)) != 0;
		object obj30 = !flag29;
		if (obj30 != null || _0024XAnCoK > 1)
		{
			return;
		}
		string text = _0024vxzzyN;
		if (text._stringLength < 1)
		{
			return;
		}
		float time21 = Time.time;
		if (!(time21 < _0024ozfznm))
		{
			float time22 = Time.time;
			float num21 = time22 - _0024GtdcWU;
			if (num21 < codeMergeWindow)
			{
				float time23 = Time.time;
				float num22 = UnityEngine.Random.Range(0f, 1.5f);
				// not recovered: Unmanaged memory load: [3CDB0D0]
				object _5 = 0;
				float num23 = time23 + 3f;
				float num24 = num23 + num22;
				_0024ozfznm = num24;
				_0024sMweSG((string)_5, _0024vxzzyN);
			}
		}
	}

	[Token(Token = "0x60007D8")]
	[Address(RVA = "0x1AFBB9C", Offset = "0x1AF7B9C", Length = "0x1D4")]
	private void _0024vaTGWM()
	{
		if (~(_0024kiikBD ? 1u : 0u) == 0)
		{
			float time = Time.time;
			float num = time - _0024iIayIR;
			if ((double)num > 15.0)
			{
				_0024kiikBD = false;
			}
		}
		if (!(_0024RMAdzb != null))
		{
			return;
		}
		bool flag = (byte)(~(_0024kiikBD ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj != null)
		{
			return;
		}
		float time2 = Time.time;
		if (time2 < _0024RicGkI)
		{
			return;
		}
		float time3 = Time.time;
		float num2 = time3 + 3f;
		_0024RicGkI = num2;
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		ConnectInterface eOSConnectInterface = instance.GetEOSConnectInterface();
		bool flag2 = eOSConnectInterface == null;
		bool flag3 = !flag2;
		object obj2 = !flag3;
		if (obj2 != null)
		{
			return;
		}
		if (_0024taQOss != 0)
		{
			bool flag4 = (object)eOSConnectInterface == null;
			object obj3 = !flag4;
			if (obj3 == null)
			{
				throw new NullReferenceException();
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CDB100]
			object obj4 = 0;
			object obj5 = default;
			OnAuthExpirationCallback notification = new OnAuthExpirationCallback(this, (IntPtr)obj5);
			// not recovered: Unmanaged memory load: [3CDB108]
			obj5 = 0;
			AddNotifyAuthExpirationOptions options = default;
			ulong num3 = eOSConnectInterface.AddNotifyAuthExpiration(ref options, null, notification);
			_0024taQOss = num3;
		}
		LoginStatus loginStatus = eOSConnectInterface.GetLoginStatus(_0024RMAdzb);
		if (loginStatus == LoginStatus.LoggedIn && _0024sAesNg != null)
		{
			if (!(_0024sAesNg != _0024LvZsCC))
			{
				return;
			}
			// not recovered: Method not found @1B02944
			object obj7 = default;
			object obj6 = obj7 & 1;
			bool flag5 = obj6 == null;
			object obj8 = !flag5;
			if (obj8 != null)
			{
				return;
			}
		}
		_0024KKtBWt();
	}

	[Token(Token = "0x60007D9")]
	[Address(RVA = "0x1AFCC20", Offset = "0x1AF8C20", Length = "0x30")]
	public void _0024BRUYBz()
	{
		if (~(_0024kiikBD ? 1u : 0u) != 0)
		{
			_0024sAesNg = null;
			object obj = this + 280;
			// not recovered: Method not found @1833880
			_0024RicGkI = 0f;
		}
	}

	[Token(Token = "0x60007DA")]
	[Address(RVA = "0x1AFCA30", Offset = "0x1AF8A30", Length = "0x1F0")]
	private void _0024KKtBWt()
	{
		// not recovered: Unmanaged memory load: [3CDB180]
		object obj = 0;
		_0024kEeQAd obj2 = new _0024kEeQAd();
		// not recovered: Unmanaged memory load: [3CD7478]
		object obj3 = 0;
		object obj4 = obj2 + 16;
		obj4 = this;
		// not recovered: Method not found @1833880
		_0024kiikBD = true;
		float time = Time.time;
		_0024iIayIR = time;
		object obj5 = obj2 + 24;
		obj5 = _0024LvZsCC;
		// not recovered: Method not found @1833880
		object obj6 = obj3;
		// not recovered: Unmanaged memory load: [v153 @ X0_v17+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v155 @ X8_v9+2A]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CD4C60]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [3CDB190]
			object obj9 = 0;
			Action<bool> _ = new Action<bool>(obj2, (IntPtr)obj9);
			_0024mgHCdO._0024ovhaTF(_);
		}
		else
		{
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8780]
			object obj10 = 0;
			object obj11 = default;
			EOSManager.OnConnectLoginCallback onloginCallback = new EOSManager.OnConnectLoginCallback(obj2, (IntPtr)obj11);
			// not recovered: Unmanaged memory load: [3CDB188]
			obj11 = 0;
			instance.StartConnectLoginWithOptions(ExternalCredentialType.DeviceidAccessToken, null, obj2._0024akbuzd, onloginCallback);
		}
	}

	[Token(Token = "0x60007DB")]
	[Address(RVA = "0x1AFCC50", Offset = "0x1AF8C50", Length = "0x12C")]
	public void _0024dTyohg(ProductUserId _1)
	{
		object obj = this + 144;
		if ((Handle)obj == null)
		{
			_0024RMAdzb = _1;
			// not recovered: Method not found @1833880
			object obj2 = this + 280;
			_0024sAesNg = _0024LvZsCC;
			// not recovered: Method not found @1833880
		}
		else
		{
			object obj3 = obj;
			object obj4 = obj3;
			// not recovered: Indirect call: [v55 @ X8_v6+160] (should have been resolved before IL gen)
			nint num = (nint)_1;
			// not recovered: Indirect call: [v67 @ X8_v7 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
			string text = default;
			string text2 = default;
			bool flag = text != text2;
			_0024RMAdzb = _1;
			// not recovered: Method not found @1833880
			object obj5 = this + 280;
			_0024sAesNg = _0024LvZsCC;
			// not recovered: Method not found @1833880
			if (!flag)
			{
				return;
			}
		}
		bool flag2 = string.IsNullOrEmpty(_0024zmtAXF);
		bool flag3 = !flag2;
		object obj6 = !flag3;
		if (obj6 == null)
		{
			_0024Jflghp();
		}
		_0024SQNFQT._0024jkGHfV();
	}

	[Token(Token = "0x60007DC")]
	[Address(RVA = "0x1AFCD7C", Offset = "0x1AF8D7C", Length = "0xCC")]
	public void _0024PUHDmB()
	{
		bool flag = string.IsNullOrEmpty(_0024zmtAXF);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null && ~(_0024EeLtfN ? 1u : 0u) != 0)
		{
			float time = Time.time;
			float value = time + 1.1422925E+09f;
			((Dictionary<System.__Canon, float>)(object)_0024DTSHYD)[(System.__Canon)(object)_0024zmtAXF] = value;
			if (~(_0024TqSyLa ? 1u : 0u) == 0)
			{
				_0024KjmesM();
			}
			else if (~(_0024gFSvdO ? 1u : 0u) == 0)
			{
				_0024VfoFzz();
			}
			else
			{
				_0024Jflghp();
			}
		}
	}

	[Token(Token = "0x60007DD")]
	[Address(RVA = "0x1AFCE48", Offset = "0x1AF8E48", Length = "0xC")]
	private void OnApplicationPause(bool _1)
	{
		bool flag = !_1;
		object obj = !flag;
		if (obj == null)
		{
			_0024RicGkI = 0f;
		}
	}

	[Token(Token = "0x60007DE")]
	[Address(RVA = "0x1AFCE54", Offset = "0x1AF8E54", Length = "0x1C4")]
	private void _0024SiVBHT()
	{
		// not recovered: Unmanaged memory load: [3CDB198]
		object obj = 0;
		_0024DUDvGS obj2 = new _0024DUDvGS();
		bool flag = string.IsNullOrEmpty(_0024zmtAXF);
		bool flag2 = !flag;
		object obj3 = !flag2;
		if (obj3 != null || ~(_0024gFSvdO ? 1u : 0u) != 0)
		{
			return;
		}
		string text = _0024vxzzyN;
		if (_0024vxzzyN != null)
		{
			if (text._stringLength == 0)
			{
				return;
			}
			if (obj2 != null)
			{
				object obj4 = obj2 + 16;
				obj4 = _0024vxzzyN;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CDB1A8]
				object obj5 = 0;
				object obj6 = default;
				Predicate<KeyValuePair<System.__Canon, float>> match = new Predicate<KeyValuePair<System.__Canon, float>>(obj2, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDB1B0]
				obj6 = 0;
				if (_0024zZyQmL != null)
				{
					int num = ((List<KeyValuePair<System.__Canon, float>>)(object)_0024zZyQmL).RemoveAll(match);
					List<KeyValuePair<System.__Canon, float>> list = (List<KeyValuePair<System.__Canon, float>>)(object)_0024zZyQmL;
					float time = Time.time;
					KeyValuePair<System.__Canon, float> keyValuePair = new KeyValuePair<System.__Canon, float>((System.__Canon)obj4, time);
					if (_0024zZyQmL != null)
					{
						// not recovered: Unmanaged memory load: [v131 @ X20_v7 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.__Canon, System.Single>>)+10]
						object obj7 = 0;
						// not recovered: Unmanaged memory load: [v131 @ X20_v7 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.__Canon, System.Single>>)+1C]
						object obj8 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v131 @ X20_v7 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.__Canon, System.Single>>)+10]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v131 @ X20_v7 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.__Canon, System.Single>>)+18]
							nint num2 = 0;
							// not recovered: Unmanaged memory load: [v235 @ X8_v12+18]
							bool flag3 = num2 < 0;
							object obj9 = !flag3;
							if (obj9 == null)
							{
								// not recovered: Unmanaged memory load: [v131 @ X20_v7 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.__Canon, System.Single>>)+18]
								object obj10 = (nint)0 + (nint)1;
								// not recovered: Unmanaged memory load: [v131 @ X20_v7 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.__Canon, System.Single>>)+18]
								nint num3 = 0;
								// not recovered: Unmanaged memory load: [v235 @ X8_v12+18]
								bool flag4 = num3 < 0;
								object obj11 = !flag4;
								if (obj11 != null)
								{
									goto IL_033a;
								}
								// not recovered: Unmanaged memory load: [v131 @ X20_v7 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.__Canon, System.Single>>)+10]
								nint num4 = 0;
								// not recovered: Unmanaged memory load: [v131 @ X20_v7 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.__Canon, System.Single>>)+18]
								object obj12 = num4 + 0;
								object obj13 = obj12 + 32;
								obj13 = 0;
								_ = 0;
								// not recovered: Method not found @1833880
							}
							else
							{
								((List<KeyValuePair<System.__Canon, float>>)(object)_0024zZyQmL).AddWithResize((KeyValuePair<System.__Canon, float>)0);
							}
							List<KeyValuePair<System.__Canon, float>> list2 = (List<KeyValuePair<System.__Canon, float>>)(object)_0024zZyQmL;
							if (_0024zZyQmL != null)
							{
								// not recovered: Unmanaged memory load: [v121 @ X0_v20 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.__Canon, System.Single>>)+18]
								if ((nint)0 >= (nint)4)
								{
									((List<KeyValuePair<System.__Canon, float>>)(object)_0024zZyQmL).RemoveAt(0);
								}
								return;
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_033a;
		IL_033a:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60007DF")]
	[Address(RVA = "0x1AFBD70", Offset = "0x1AF7D70", Length = "0x360")]
	private void _0024hHaKYK()
	{
		if (_0024jJGEpw > 0f)
		{
			float time = Time.time;
			if (!(time < _0024jJGEpw))
			{
				_0024jJGEpw = 0f;
				bool flag = string.IsNullOrEmpty(_0024zmtAXF);
				bool flag2 = !flag;
				object obj = !flag2;
				if (obj == null && ~(_0024gFSvdO ? 1u : 0u) == 0)
				{
					// not recovered: Unmanaged memory load: [3CDB0E8]
					object _ = 0;
					_0024LUBddn(_0024vxzzyN, (string)_);
					int num = 1;
				}
			}
		}
		bool flag3 = string.IsNullOrEmpty(_0024zmtAXF);
		bool flag4 = !flag3;
		object obj2 = !flag4;
		if (obj2 != null)
		{
			return;
		}
		float time2 = Time.time;
		if (time2 > _0024fTaSpu)
		{
			return;
		}
		float time3 = Time.time;
		if (time3 < _0024HPmrJd)
		{
			return;
		}
		List<KeyValuePair<string, float>> list = _0024zZyQmL;
		if (_0024zZyQmL != null)
		{
			// not recovered: Unmanaged memory load: [v266 @ X8_v5 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.String, System.Single>>)+18]
			if ((nint)0 == 0)
			{
				return;
			}
			float time4 = Time.time;
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj3 = 0;
			float num2 = time4 + 2f;
			_0024HPmrJd = num2;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v360 @ X0_v17+98]
			object obj5 = 0;
			if (!(UnityEngine.Object)obj5)
			{
				return;
			}
			Encoding aSCII = Encoding.ASCII;
			// not recovered: Unmanaged memory load: [3CDB130]
			object obj6 = 0;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v381 @ X8_v17+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [3CD71C0]
			object separator = 0;
			// not recovered: Unmanaged memory load: [v384 @ X8_v18+8]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v384 @ X8_v18+8]
			bool flag5 = (nint)0 == 0;
			object obj10 = !flag5;
			if (obj10 == null)
			{
				// not recovered: Unmanaged memory load: [3CDB110]
				object obj11 = 0;
				object obj12 = null;
				// not recovered: Unmanaged memory load: [3CDB128]
				object obj13 = 0;
				// not recovered: Method not found @257A5A0
				object obj14 = obj6;
				// not recovered: Unmanaged memory load: [v406 @ X8_v31+98]
				object obj15 = 0;
				// not recovered: Unmanaged memory load: [v406 @ X8_v31+98]
				object obj16 = (nint)0 + (nint)8;
				// not recovered: Method not found @1833880
				obj9 = obj12;
				int num = 0;
			}
			if (_0024zZyQmL != null)
			{
				// not recovered: Unmanaged memory load: [3CDB118]
				object obj17 = 0;
				// not recovered: Method not found @1C8E4D4
				List<System.__Canon> list2 = default;
				if (list2 != null)
				{
					System.__Canon[] value = list2.ToArray();
					string text = string.Join((string)separator, (string[])(object)value);
					if (aSCII != null)
					{
						nint num3 = (nint)aSCII;
						// not recovered: Indirect call: [v324 @ X8_v24 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
						Array array = default;
						if (array != null)
						{
							// not recovered: Unmanaged memory load: [3CD48C8]
							object obj18 = 0;
							// not recovered: Unmanaged memory load: [v311 @ X0_v31 (System.Array)+18]
							object obj19 = (nint)0 + (nint)1;
							// not recovered: Unknown call target operand: "SzArrayNew"
							Array array2 = default;
							if (array2 != null)
							{
								int num4 = 51;
								// not recovered: Unmanaged memory load: [v311 @ X0_v31 (System.Array)+18]
								Buffer.BlockCopy(array, 0, array2, 1, 0);
								if (obj5 != null)
								{
									// not recovered: Unmanaged memory load: [v312 @ X0_v33 (System.Array)+18]
									((PlayerNetwork)obj5)._0024JyIUcS((byte[])array2, 0, true);
									return;
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60007E0")]
	[Address(RVA = "0x1AFD424", Offset = "0x1AF9424", Length = "0x244")]
	public void _0024jXFMhT(byte[] _1, int _2)
	{
		object obj = _2 - 4;
		bool flag = (nint)obj < 44;
		object obj2 = !flag;
		object obj3 = obj - 44;
		bool flag2 = obj3 == null;
		object obj4 = !flag2;
		object obj5 = obj2 & obj4;
		if (obj5 != null)
		{
			return;
		}
		bool flag3 = string.IsNullOrEmpty(_0024zmtAXF);
		bool flag4 = !flag3;
		object obj6 = !flag4;
		if (obj6 != null || ~(_0024gFSvdO ? 1u : 0u) != 0)
		{
			return;
		}
		HashSet<string> hashSet = _0024bStCri;
		if (_0024bStCri != null)
		{
			if (hashSet._count > 19 || !(_0024RMAdzb != null))
			{
				return;
			}
			string text = _0024kDMGGA();
			ProductUserId productUserId = _0024RMAdzb;
			if ((object)_0024RMAdzb != null)
			{
				nint num = (nint)productUserId;
				// not recovered: Indirect call: [v100 @ X9_v4 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
				string text2 = default;
				bool flag5 = text != text2;
				bool flag6 = !flag5;
				object obj7 = !flag6;
				if (obj7 != null)
				{
					return;
				}
				Encoding aSCII = Encoding.ASCII;
				if (aSCII != null)
				{
					nint num2 = (nint)aSCII;
					object obj8 = _2 - 1;
					// not recovered: Indirect call: [v324 @ X8_v11 (Il2CppClass<System.Text.Encoding>)+360] (should have been resolved before IL gen)
					string text3 = default;
					if (text3 != null)
					{
						string[] array = text3.Split('|');
						if (array != null)
						{
							object obj9 = array.Length;
							if (array.Length < 1)
							{
								return;
							}
							// not recovered: Unmanaged memory load: [3CDB1F0]
							object obj10 = 0;
							// not recovered: Unmanaged memory load: [3CDB1E8]
							object obj11 = 0;
							// not recovered: Unmanaged memory load: [3CDB1E0]
							object obj12 = 0;
							object obj13 = 0;
							string[] array2 = array;
							while (true)
							{
								bool flag7 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9);
								object obj14 = !flag7;
								if (obj14 != null)
								{
									break;
								}
								object obj15 = (object)array + obj13;
								// not recovered: Unmanaged memory load: [v325 @ X8_v14+20]
								if ((nint)0 != 0)
								{
									obj9 = array.Length;
									obj13++;
									if ((nint)obj13 >= array.Length)
									{
										return;
									}
									continue;
								}
								goto IL_03d1;
							}
							goto IL_03df;
						}
					}
				}
			}
		}
		goto IL_03d1;
		IL_03d1:
		NullReferenceException ex = new NullReferenceException();
		goto IL_03df;
		IL_03df:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60007E1")]
	[Address(RVA = "0x1AFC47C", Offset = "0x1AF847C", Length = "0x130")]
	private bool _0024DzitgT()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v64 @ X0_v6+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (obj3 == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			// not recovered: Unmanaged memory load: [v69 @ X20_v3 (UnityEngine.Object)+F4]
			if ((nint)0 != 0)
			{
				_0024QKLKEn = 0;
			}
			float time = Time.time;
			if (!(time < _0024TlDQxI))
			{
				float num = ((PlayerNetwork)obj3)._0024OrCBuW;
				object obj5;
				if (~(_0024SwHrQB ? 1u : 0u) == 0)
				{
					obj5 = this + 428;
				}
				else
				{
					// not recovered: Unmanaged memory load: [v69 @ X20_v3 (UnityEngine.Object)+F4]
					obj5 = (((nint)0 == 0) ? ((object)(this + 224)) : ((object)(this + 228)));
				}
				float num2 = num - (float)obj5;
				bool flag = num2 < 0f;
				bool flag2 = num2 == 0f;
				object obj6 = num ^ obj5;
				object obj7 = num ^ num2;
				object obj8 = obj6 & obj7;
				bool flag3 = (nint)obj8 < 0;
				bool flag4 = flag == flag3;
				object obj9 = !flag2;
				return (byte)((flag4 & obj9) ? 1 : 0) != 0;
			}
		}
		return false;
	}

	[Token(Token = "0x60007E2")]
	[Address(RVA = "0x1AFD7DC", Offset = "0x1AF97DC", Length = "0x90")]
	private bool _0024eGGBEG(string _1)
	{
		if (_1 != null)
		{
			if (_0024DTSHYD == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			if (((Dictionary<System.__Canon, float>)(object)_0024DTSHYD).TryGetValue((System.__Canon)(object)_1, out float value))
			{
				float time = Time.time;
				float num = time - value;
				return num < 0f;
			}
		}
		return false;
	}

	[Token(Token = "0x60007E3")]
	[Address(RVA = "0x1AF2D74", Offset = "0x1AEED74", Length = "0x44")]
	public void _0024WGUZED(string _1)
	{
		if (!string.IsNullOrEmpty(_1))
		{
			object obj = this + 96;
			obj = _1;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60007E4")]
	[Address(RVA = "0x1AFD86C", Offset = "0x1AF986C", Length = "0x34")]
	public void _0024JbnXTU()
	{
		if (string.IsNullOrEmpty(_0024zmtAXF))
		{
			bool flag = _0024lcpame;
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj == null)
			{
				_0024TBOPSW = true;
			}
		}
	}

	[Token(Token = "0x60007E5")]
	[Address(RVA = "0x1AFD8A0", Offset = "0x1AF98A0", Length = "0x14")]
	public void _0024YpgWlo()
	{
		_0024iydBtf = false;
		_0024TBOPSW = false;
		_0024gUcrKj = 0f;
	}

	[Token(Token = "0x60007E6")]
	[Address(RVA = "0x1AFD8B4", Offset = "0x1AF98B4", Length = "0x10")]
	public void _0024AmoYOu()
	{
		_0024gUcrKj = 0f;
		_0024NBXgcl = false;
	}

	[Token(Token = "0x60007E7")]
	[Address(RVA = "0x1AFC18C", Offset = "0x1AF818C", Length = "0x14C")]
	private void _0024KjmesM()
	{
		// not recovered: Unmanaged memory load: [3CDB140]
		object obj = 0;
		_0024TXSvXR obj2 = new _0024TXSvXR();
		object obj3 = obj2 + 16;
		obj3 = this;
		// not recovered: Method not found @1833880
		if (_0024qkTDXM())
		{
			_0024NBXgcl = false;
			_0024WnHxMn = false;
			// not recovered: Unmanaged memory load: [3CDB150]
			object obj4 = 0;
			int num = _0024uaUlGp + 1;
			_0024KsxFcP = true;
			_0024uaUlGp = num;
			obj2._0024BcaPPG = num;
			_0024EeLtfN = true;
			float time = Time.time;
			_0024PLMAiI = time;
			object obj5 = this + 72;
			obj5 = obj4;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj6 = 0;
			object obj7 = default;
			Action _ = new Action(obj2, (IntPtr)obj7);
			// not recovered: Unmanaged memory load: [3CDB148]
			obj7 = 0;
			_0024YSeaJC(_);
		}
		else
		{
			float time2 = Time.time;
			float num2 = time2 + 3f;
			_0024gUcrKj = num2;
			if (_0024lcpame)
			{
				_0024NBXgcl = false;
			}
		}
	}

	[Token(Token = "0x60007E8")]
	[Address(RVA = "0x1AFDEC8", Offset = "0x1AF9EC8", Length = "0xB8")]
	private bool _0024QWfNAw(bool _1)
	{
		if (~(_0024iuNxbH ? 1u : 0u) == 0 && _0024DbtWLS < 4)
		{
			int num = _0024DbtWLS + 1;
			_0024DbtWLS = num;
			object obj = !_1;
			bool flag = (byte)(1 & obj) != 0;
			_0024EeLtfN = false;
			_0024TBOPSW = flag;
			_0024NBXgcl = _1;
			float time = Time.time;
			// not recovered: Unmanaged memory load: [3CDB268]
			object obj2 = 0;
			float num2 = time + 1f;
			object obj3 = this + 72;
			obj3 = obj2;
			float num3 = num2 + (float)_0024DbtWLS;
			// not recovered: Method not found @1833880
			return true;
		}
		_0024DbtWLS = 0;
		return false;
	}

	[Token(Token = "0x60007E9")]
	[Address(RVA = "0x1AFDC74", Offset = "0x1AF9C74", Length = "0x3C")]
	private void _0024GtnWat(string _1)
	{
		_0024EeLtfN = true;
		float time = Time.time;
		object obj = this + 72;
		obj = _1;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60007EA")]
	[Address(RVA = "0x1AFDF80", Offset = "0x1AF9F80", Length = "0x180")]
	private unsafe void OnApplicationQuit()
	{
		bool flag = string.IsNullOrEmpty(_0024zmtAXF);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null || !(_0024RMAdzb != null))
		{
			return;
		}
		Utf8String utf8String = _0024zmtAXF;
		object obj3 = default;
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 8));
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1833880
		RoomManager roomManager = default;
		LobbyInterface lobbyInterface = roomManager._0024PrXNTc;
		if ((object)lobbyInterface != null)
		{
			// not recovered: Unmanaged memory load: [3CDB130]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v128 @ X0_v17+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v130 @ X8_v9+10]
			OnLeaveLobbyCallback completionDelegate = (OnLeaveLobbyCallback)0;
			// not recovered: Unmanaged memory load: [v130 @ X8_v9+10]
			bool flag3 = (nint)0 == 0;
			object obj7 = !flag3;
			if (obj7 == null)
			{
				// not recovered: Unmanaged memory load: [3CD8908]
				object obj8 = 0;
				object obj9 = default;
				OnLeaveLobbyCallback onLeaveLobbyCallback = new OnLeaveLobbyCallback(obj6, (IntPtr)obj9);
				// not recovered: Unmanaged memory load: [3CDB270]
				obj9 = 0;
				object obj10 = obj4;
				// not recovered: Unmanaged memory load: [v152 @ X8_v13+98]
				object obj11 = 0;
				// not recovered: Unmanaged memory load: [v152 @ X8_v13+98]
				object obj12 = (nint)0 + (nint)16;
				// not recovered: Method not found @1833880
				completionDelegate = onLeaveLobbyCallback;
			}
			LeaveLobbyOptions options = default;
			lobbyInterface.LeaveLobby(ref options, null, completionDelegate);
		}
	}

	[Token(Token = "0x60007EB")]
	[Address(RVA = "0x1AFB130", Offset = "0x1AF7130", Length = "0x29C")]
	private unsafe void Login()
	{
		// not recovered: Unmanaged memory load: [3CDB0A8]
		object obj = 0;
		_0024CDjgnh obj2 = new _0024CDjgnh();
		object obj3 = obj2 + 24;
		obj3 = this;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CDB0C0]
		object methodName = 0;
		CancelInvoke((string)methodName);
		int value = ++_0024bmFZlz;
		int num = obj2 + 16;
		((int*)num)->m_value = value;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float num2 = realtimeSinceStartup + 20f;
		_0024xsCeyd = num2;
		string text;
		if (((int*)num)->m_value == 1)
		{
			// not recovered: Unmanaged memory load: [3CDAB60]
			object obj4 = 0;
			text = (string)obj4;
			object obj5 = 0;
		}
		else
		{
			string text2 = ((int*)num)->ToString();
			// not recovered: Unmanaged memory load: [3CDB0C8]
			object obj6 = 0;
			string text3 = (string)obj6 + text2;
			object obj5 = 0;
			text = text3;
		}
		object obj7 = this + 72;
		obj7 = text;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		ConnectInterface eOSConnectInterface = instance.GetEOSConnectInterface();
		if (eOSConnectInterface == null)
		{
			// not recovered: Unmanaged memory load: [3CDAC60]
			object obj8 = 0;
			_0024CXcMXE = (string)obj8;
			// not recovered: Method not found @1833880
			Invoke((string)methodName, 3f);
		}
		else
		{
			string deviceModel = SystemInfo.deviceModel;
			Utf8String utf8String = deviceModel;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CDB0B0]
			object obj9 = 0;
			object obj10 = default;
			OnCreateDeviceIdCallback completionDelegate = new OnCreateDeviceIdCallback(obj2, (IntPtr)obj10);
			// not recovered: Unmanaged memory load: [3CDB0B8]
			obj10 = 0;
			CreateDeviceIdOptions options = default;
			eOSConnectInterface.CreateDeviceId(ref options, null, completionDelegate);
		}
	}

	[Token(Token = "0x60007EC")]
	[Address(RVA = "0x1AFE100", Offset = "0x1AFA100", Length = "0xE0")]
	private unsafe void _0024fGgbaN(Result _1)
	{
		object obj = default;
		string text = ((Enum)(&obj)).ToString();
		// not recovered: Unmanaged memory load: [3CDB278]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CDB0C0]
		object methodName = 0;
		string text2 = text.ToUpperInvariant();
		string text3 = (string)obj2 + text2;
		object obj3 = this + 72;
		obj3 = text3;
		// not recovered: Method not found @1833880
		Invoke((string)methodName, 5f);
	}

	[Token(Token = "0x60007ED")]
	[Address(RVA = "0x1AFE1E0", Offset = "0x1AFA1E0", Length = "0x148")]
	private void _0024LrlLmm(int _1)
	{
		// not recovered: Unmanaged memory load: [3CDB280]
		object obj = 0;
		_0024olycII obj2 = new _0024olycII();
		// not recovered: Unmanaged memory load: [3CD8780]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDB288]
		object obj4 = 0;
		object obj5 = obj2 + 16;
		obj5 = this;
		// not recovered: Method not found @1833880
		string text = PlayerStats._0024JjvyOM();
		object obj6 = this + 96;
		obj6 = text;
		// not recovered: Method not found @1833880
		object obj7 = obj6 + 184;
		// not recovered: Method not found @1833880
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		EOSManager.OnConnectLoginCallback onloginCallback = new EOSManager.OnConnectLoginCallback(obj2, (IntPtr)obj4);
		instance.StartConnectLoginWithOptions(ExternalCredentialType.DeviceidAccessToken, null, text, onloginCallback);
	}

	[Token(Token = "0x60007EE")]
	[Address(RVA = "0x1AFE328", Offset = "0x1AFA328", Length = "0xA4")]
	public void _0024lcGpPQ()
	{
		bool flag = string.IsNullOrEmpty(_0024zmtAXF);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null && ~(_0024gFSvdO ? 1u : 0u) == 0 && ~(_0024EeLtfN ? 1u : 0u) != 0)
		{
			float time = Time.time;
			float value = time + 1.1422925E+09f;
			((Dictionary<System.__Canon, float>)(object)_0024DTSHYD)[(System.__Canon)(object)_0024zmtAXF] = value;
			_0024VfoFzz();
		}
	}

	[Token(Token = "0x60007EF")]
	[Address(RVA = "0x1AF64BC", Offset = "0x1AF24BC", Length = "0x18C")]
	public void _0024VfoFzz()
	{
		// not recovered: Unmanaged memory load: [3CDABF0]
		object obj = 0;
		_0024efMEvJ obj2 = new _0024efMEvJ();
		object obj3 = obj2 + 16;
		obj3 = this;
		// not recovered: Method not found @1833880
		if (_0024qkTDXM())
		{
			_0024TBOPSW = false;
			int num = _0024uaUlGp + 1;
			_0024KsxFcP = false;
			_0024WnHxMn = true;
			_0024uaUlGp = num;
			obj2._0024HmRoiT = num;
			_0024SiVBHT();
			// not recovered: Unmanaged memory load: [3CDAC00]
			object obj4 = 0;
			_0024EeLtfN = true;
			float time = Time.time;
			_0024PLMAiI = time;
			object obj5 = this + 72;
			obj5 = obj4;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj6 = 0;
			object obj7 = default;
			Action _ = new Action(obj2, (IntPtr)obj7);
			// not recovered: Unmanaged memory load: [3CDABF8]
			obj7 = 0;
			_0024YSeaJC(_);
		}
		else if (_0024SQNFQT._0024eBNpgR && string.IsNullOrEmpty(_0024zmtAXF))
		{
			bool flag = (byte)(~(_0024NBXgcl ? 1u : 0u)) != 0;
			object obj8 = !flag;
			if (obj8 == null)
			{
				_0024TBOPSW = true;
			}
		}
	}

	[Token(Token = "0x60007F0")]
	[Address(RVA = "0x1AFE3CC", Offset = "0x1AFA3CC", Length = "0x190")]
	private void _0024CLgepg(string _1, int _2, uint _3, Action<List<LobbyDetails>> _4)
	{
		// not recovered: Unmanaged memory load: [3CDB290]
		object obj = 0;
		_0024KGRdym obj2 = new _0024KGRdym();
		// not recovered: Unmanaged memory load: [3CDB0F0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDB008]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CDB298]
		object obj5 = 0;
		object obj6 = obj2 + 16;
		obj6 = this;
		// not recovered: Method not found @1833880
		object obj7 = obj2 + 24;
		obj7 = _4;
		// not recovered: Method not found @1833880
		object obj8 = obj2 + 32;
		obj8 = _1;
		// not recovered: Method not found @1833880
		bool flag = (string)obj8 == (string)obj3;
		bool flag2 = !flag;
		object obj9 = !flag2;
		object obj10 = ~obj9;
		if (obj10 == null)
		{
			object obj11 = 360;
		}
		else
		{
			object obj11 = 40;
		}
		Action<System.__Canon> _5 = new Action<System.__Canon>(obj2, (IntPtr)obj5);
		object obj12 = maxPlayers + staffSlots;
		// not recovered: Unmanaged memory load: [3CDB0E0]
		object _6 = 0;
		// not recovered: Unmanaged memory load: [this @ X0 (RoomManager)+v168 @ X8_v4]
		object obj13 = (nint)(int)_3 - (nint)0;
		uint _7 = (uint)(int)(obj13 + obj12);
		_0024XBJRrN((string)_6, (string)obj8, _3: true, _4: false, _2, _7, (Action<List<LobbyDetails>>)_5);
	}

	[Token(Token = "0x60007F1")]
	[Address(RVA = "0x1AFC5AC", Offset = "0x1AF85AC", Length = "0x25C")]
	private void _0024hoHdxz()
	{
		// not recovered: Unmanaged memory load: [3CDB158]
		object obj = 0;
		_0024JuRrLn obj2 = new _0024JuRrLn();
		object obj3 = obj2 + 16;
		obj3 = this;
		// not recovered: Method not found @1833880
		if (_0024buwxHn != null)
		{
			if (_0024FlAjnm != _0024zmtAXF)
			{
				object obj4 = this + 408;
				_0024buwxHn = null;
				// not recovered: Method not found @1833880
				return;
			}
			float time = Time.time;
			if (!(time < _0024qOOWXQ))
			{
				bool flag = (byte)(~(_0024EeLtfN ? 1u : 0u)) != 0;
				object obj5 = !flag;
				if (obj5 == null)
				{
					object obj6 = this + 408;
					_0024buwxHn = null;
					// not recovered: Method not found @1833880
					_0024GOQKby(_0024buwxHn);
				}
			}
		}
		else if (~(_0024gFSvdO ? 1u : 0u) != 0 || _0024XAnCoK < 2 || _0024XAnCoK > smallRoom)
		{
			float time2 = Time.time;
			_0024ZkpfdI = time2;
		}
		else
		{
			if (!_0024jOehAC)
			{
				return;
			}
			bool flag2 = (byte)(~(_0024EeLtfN ? 1u : 0u)) != 0;
			object obj7 = !flag2;
			if (obj7 != null)
			{
				return;
			}
			float time3 = Time.time;
			if (!(time3 < _0024GSzxeE))
			{
				float time4 = Time.time;
				float num = time4 - _0024ZkpfdI;
				if (!(num < gatherAfter) && (_0024XAnCoK <= tinyRoom || MapVote._0024TuhcKq))
				{
					float time5 = Time.time;
					float num2 = UnityEngine.Random.Range(0f, 8f);
					float num3 = time5 + gatherEvery;
					float num4 = num3 + num2;
					_0024GSzxeE = num4;
					object obj8 = obj2 + 32;
					obj8 = _0024zmtAXF;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CDB008]
					object obj9 = 0;
					obj2._0024BzbLRL = _0024XAnCoK;
					object obj10 = default;
					Action<System.__Canon> _ = new Action<System.__Canon>(obj2, (IntPtr)obj10);
					// not recovered: Unmanaged memory load: [3CDB160]
					obj10 = 0;
					uint _2 = (uint)(spareSlots + _0024XAnCoK);
					// not recovered: Unmanaged memory load: [3CDB0E8]
					object _3 = 0;
					_0024CLgepg((string)_3, _0024XAnCoK, _2, (Action<List<LobbyDetails>>)_);
				}
			}
		}
	}

	[Token(Token = "0x60007F2")]
	[Address(RVA = "0x1AFE9D8", Offset = "0x1AFA9D8", Length = "0xC8")]
	private static bool _0024EbBQxN(string _1)
	{
		if (_1 != null)
		{
		}
		return false;
	}

	[Token(Token = "0x60007F3")]
	[Address(RVA = "0x1AFEAA0", Offset = "0x1AFAAA0", Length = "0x190")]
	private void _0024CyxDCr(string _1, float _2)
	{
		object obj = this + 408;
		_0024buwxHn = _1;
		// not recovered: Method not found @1833880
		object obj2 = this + 416;
		_0024FlAjnm = _0024zmtAXF;
		// not recovered: Method not found @1833880
		float time = Time.time;
		float num = UnityEngine.Random.Range(0f, _2);
		float num2 = time + gatherNotice;
		float num3 = num2 + num;
		_0024qOOWXQ = num3;
		// not recovered: Unmanaged memory load: [3CD6578]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v85 @ X8_v5+98]
		object obj5 = 0;
		if ((bool)(UnityEngine.Object)obj5)
		{
			object obj6 = obj3;
			// not recovered: Unmanaged memory load: [v116 @ X8_v9+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [3CDB2E0]
			object _3 = 0;
			// not recovered: Unmanaged memory load: [3CDB2E8]
			object _4 = 0;
			((RoleCard)obj7)._0024KfTBlU((string)_3, (string)_4, (Color)1.0, gatherNotice);
		}
	}

	[Token(Token = "0x60007F4")]
	[Address(RVA = "0x1AFEC30", Offset = "0x1AFAC30", Length = "0x100")]
	public void _0024GepSKO(string _1, byte[] _2, int _3)
	{
		object obj = _3 - 4;
		bool flag = (nint)obj < 7;
		object obj2 = !flag;
		object obj3 = obj - 7;
		bool flag2 = obj3 == null;
		object obj4 = !flag2;
		object obj5 = obj2 & obj4;
		if (obj5 != null)
		{
			return;
		}
		bool flag3 = string.IsNullOrEmpty(_0024zmtAXF);
		bool flag4 = !flag3;
		object obj6 = !flag4;
		if (obj6 != null || ~(_0024gFSvdO ? 1u : 0u) != 0 || _0024buwxHn != null || _1 == null)
		{
			return;
		}
		object obj7 = smallRoom + 1;
		if (_0024XAnCoK > (nint)obj7)
		{
			return;
		}
		bool flag5 = string.IsNullOrEmpty(_0024zmtAXF);
		bool flag6 = !flag5;
		object obj8 = !flag6;
		string text = null;
		if (obj8 == null)
		{
			text = _0024PbNFSr;
		}
		bool flag7 = _1 != text;
		bool flag8 = !flag7;
		object obj9 = !flag8;
		if (obj9 == null)
		{
			Encoding aSCII = Encoding.ASCII;
			nint num = (nint)aSCII;
			object obj10 = _3 - 1;
			// not recovered: Indirect call: [v93 @ X8_v7 (Il2CppClass<System.Text.Encoding>)+360] (should have been resolved before IL gen)
			string text2 = default;
			if (_0024EbBQxN(text2) && text2 != _0024vxzzyN)
			{
				_0024CyxDCr(text2, 1f);
			}
		}
	}

	[Token(Token = "0x60007F5")]
	[Address(RVA = "0x1AFE844", Offset = "0x1AFA844", Length = "0x194")]
	private void _0024GOQKby(string _1)
	{
		// not recovered: Unmanaged memory load: [3CDB2C8]
		object obj = 0;
		_0024tVPlZM obj2 = new _0024tVPlZM();
		object obj3 = obj2 + 24;
		obj3 = this;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 40;
		obj4 = _1;
		// not recovered: Method not found @1833880
		if (_0024qkTDXM())
		{
			object obj5 = this + 72;
			_0024KsxFcP = false;
			_0024WnHxMn = true;
			object obj6 = obj2 + 32;
			obj6 = obj5;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CDB2D8]
			object obj7 = 0;
			obj2._0024lgsGxK = ++_0024uaUlGp;
			string text = (string)obj7 + obj2._0024YRJEHg;
			_0024EeLtfN = true;
			float time = Time.time;
			obj5 = text;
			_0024PLMAiI = time;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CDB008]
			object obj8 = 0;
			object obj9 = default;
			Action<System.__Canon> _2 = new Action<System.__Canon>(obj2, (IntPtr)obj9);
			// not recovered: Unmanaged memory load: [3CDB2D0]
			obj9 = 0;
			// not recovered: Unmanaged memory load: [3CDB0D0]
			object _3 = 0;
			_0024XBJRrN((string)_3, obj2._0024YRJEHg, _3: true, _4: false, 0, 0u, (Action<List<LobbyDetails>>)_2);
		}
	}

	[Token(Token = "0x60007F6")]
	[Address(RVA = "0x1AFC808", Offset = "0x1AF8808", Length = "0x228")]
	private void _0024sMweSG(string _1, string _2)
	{
		// not recovered: Unmanaged memory load: [3CDB168]
		object obj = 0;
		_0024GmKCYC obj2 = new _0024GmKCYC();
		object obj3 = obj2 + 24;
		obj3 = this;
		// not recovered: Method not found @1833880
		if (_0024qkTDXM())
		{
			object obj4 = obj2 + 32;
			obj4 = _0024zmtAXF;
			// not recovered: Method not found @1833880
			object obj5 = this + 72;
			object obj6 = obj2 + 56;
			obj6 = obj5;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v199 @ X23_v6+20]
			obj2._0024JUebkH = false;
			// not recovered: Unmanaged memory load: [3CDB0E8]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v199 @ X23_v6+21]
			obj2._0024arCvAG = false;
			// not recovered: Unmanaged memory load: [v199 @ X23_v6+21]
			object obj8;
			if ((nint)0 == 0)
			{
				// not recovered: Unmanaged memory load: [3CDB178]
				obj8 = 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CDB0F0]
				obj8 = 0;
			}
			// not recovered: Unmanaged memory load: [v199 @ X23_v6+20]
			object obj9 = (((nint)0 != 0) ? obj7 : obj8);
			object obj10 = obj2 + 48;
			obj10 = obj9;
			// not recovered: Method not found @1833880
			_ = 0;
			// not recovered: Unmanaged memory load: [v199 @ X23_v6+78]
			int num = (int)((nint)0 + (nint)1);
			obj2._0024kEaIKW = num;
			_ = 1;
			float time = Time.time;
			obj5 = obj6;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CDB008]
			object obj11 = 0;
			object obj12 = default;
			Action<System.__Canon> action = new Action<System.__Canon>(obj2, (IntPtr)obj12);
			// not recovered: Unmanaged memory load: [3CDB170]
			obj12 = 0;
			// not recovered: Unmanaged memory load: [3CDB0E0]
			object obj13 = 0;
			if (_1 == (string)obj13)
			{
				_0024CLgepg(_2, 2, 1u, (Action<List<LobbyDetails>>)action);
			}
			else
			{
				_0024XBJRrN(_1, _2, _3: true, _4: false, 0, 0u, (Action<List<LobbyDetails>>)action);
			}
		}
	}

	[Token(Token = "0x60007F7")]
	[Address(RVA = "0x1AFED58", Offset = "0x1AFAD58", Length = "0x368")]
	private unsafe LobbyDetails _0024hAJfTE(List<LobbyDetails> _1, string _2, uint _3 = 0u)
	{
		// not recovered: Unmanaged memory load: [3CDB2F0]
		object obj = 0;
		_0024MMQNiL obj2 = new _0024MMQNiL();
		bool flag = obj2 == null;
		string text = null;
		uint num2 = default;
		uint num = num2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		string text2 = _2;
		object obj3 = null;
		List<LobbyDetails> result = _1;
		_0024MMQNiL obj4 = obj2;
		object obj5 = 66646016;
		uint num3 = default;
		uint num4;
		string text3;
		if (!flag)
		{
			obj5 = obj2 + 16;
			obj5 = this;
			// not recovered: Method not found @1833880
			if (num3 != 0)
			{
				// not recovered: Unmanaged memory load: [3CDB2F8]
				obj5 = 0;
				// not recovered: Unmanaged memory load: [3CDB300]
				object obj6 = 0;
				Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj6);
				bool flag2 = _1 == null;
				text = null;
				num = num2;
				enumerator = (List<System.__Canon>.Enumerator)0;
				num3 = 0u;
				text2 = (string)obj6;
				obj3 = obj2;
				result = _1;
				obj4 = obj2;
				if (!flag2)
				{
					bool flag3 = ((List<System.__Canon>)(object)_1).Exists(match);
					bool flag4 = !flag3;
					num4 = 0u;
					text3 = null;
					if (!flag4)
					{
						object obj7 = default;
						Predicate<System.__Canon> match2 = new Predicate<System.__Canon>(obj2, (IntPtr)obj7);
						// not recovered: Unmanaged memory load: [3CDB308]
						obj7 = 0;
						int num5 = ((List<System.__Canon>)(object)_1).RemoveAll(match2);
						num4 = 0u;
						text3 = null;
					}
					goto IL_01d0;
				}
			}
			else
			{
				bool flag5 = _1 == null;
				num4 = num3;
				text3 = _2;
				text = null;
				num = num2;
				enumerator = (List<System.__Canon>.Enumerator)0;
				text2 = _2;
				obj3 = this;
				result = _1;
				obj4 = obj2;
				if (!flag5)
				{
					goto IL_01d0;
				}
			}
		}
		goto IL_066e;
		IL_067c:
		// not recovered: Method not found @186C100
		goto IL_068b;
		IL_068b:
		NullReferenceException ex = new NullReferenceException();
		object obj8;
		object obj9 = default;
		NullReferenceException ex2;
		if ((nint)obj3 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			num = 1u;
			obj8 = obj9;
		}
		else
		{
			bool flag6 = (nint)obj3 != 1;
			ex2 = ex;
			if (flag6)
			{
				goto IL_0877;
			}
			// not recovered: Method not found @3AE3D70
			object obj10 = default;
			obj8 = obj10;
			// not recovered: Method not found @3AE3D80
			obj9 = obj10;
		}
		// not recovered: Method not found @277284C
		bool flag7 = obj8 == null;
		num4 = num3;
		text3 = text2;
		obj3 = null;
		NullReferenceException ex4 = default;
		NullReferenceException ex3 = ex4;
		if (flag7)
		{
			goto IL_05de;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		obj3 = null;
		ex2 = (NullReferenceException)(object)ex5;
		goto IL_0877;
		IL_061b:
		NullReferenceException ex6 = new NullReferenceException();
		num = 0u;
		List<System.__Canon>.Enumerator enumerator2 = default;
		enumerator = enumerator2;
		obj9 = 0;
		List<System.__Canon>.Enumerator enumerator3 = enumerator2;
		ex4 = (NullReferenceException)(&enumerator);
		num3 = num4;
		text2 = text3;
		uint num6;
		result = (List<LobbyDetails>)num6;
		goto IL_066e;
		IL_0877:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		LobbyDetails result2 = default;
		return result2;
		IL_05de:
		bool flag8 = num == 0;
		object obj11 = !flag8;
		num3 = num4;
		text2 = text3;
		if (obj11 == null)
		{
			return (LobbyDetails)(object)result;
		}
		goto IL_067c;
		IL_01d0:
		// not recovered: Unmanaged memory load: [3CDB1D0]
		obj5 = 0;
		List<System.__Canon>.Enumerator enumerator4 = ((List<System.__Canon>)(object)_1).GetEnumerator();
		text = null;
		_0024MMQNiL obj12 = null;
		uint num7 = num2;
		num6 = 0u;
		obj4 = obj2;
		while (true)
		{
			bool flag9 = enumerator.MoveNext();
			if (!flag9)
			{
				break;
			}
			uint num8 = ((RoomManager)flag9)._0024pGVUht((LobbyDetails)num2, out text);
			text3 = (string)obj5;
			string _4 = ((RoomManager)num8)._0024IGntYT((LobbyDetails)num2, (string)obj5);
			bool flag10 = _0024RcWYHz(_4);
			if ((int)num8 >= 1)
			{
				if ((int)num8 < (int)comfyPlayers)
				{
					bool flag11 = !flag10;
					object obj13 = !flag11;
					object obj14 = ~obj13;
					object obj15 = ((obj14 != null) ? ((object)0) : ((object)5));
					num7 = (uint)(int)(obj15 + num8);
					obj4 = (_0024MMQNiL)(num7 + 100);
				}
				else
				{
					_0024MMQNiL obj16 = (_0024MMQNiL)(100 - num8);
					object obj17 = obj16 - 1;
					bool flag12 = (nint)obj17 < 0;
					bool flag13 = obj17 == null;
					object obj18 = obj16 ^ 1;
					object obj19 = (object)obj16 ^ obj17;
					object obj20 = obj18 & obj19;
					bool flag14 = (nint)obj20 < 0;
					bool flag15 = flag12 == flag14;
					object obj21 = !flag13;
					object obj22 = flag15 & obj21;
					object obj14 = ~obj22;
					if (obj14 == null)
					{
						num7 = (uint)(int)obj16;
						obj4 = obj16;
					}
					else
					{
						num7 = (uint)(int)obj16;
						obj4 = (_0024MMQNiL)1;
					}
				}
			}
			else
			{
				obj4 = null;
			}
			bool flag16 = System.Runtime.CompilerServices.Unsafe.As<_0024MMQNiL, UIntPtr>(ref obj4) <= System.Runtime.CompilerServices.Unsafe.As<_0024MMQNiL, UIntPtr>(ref obj12);
			obj3 = num2;
			if (!flag16)
			{
				bool flag17 = text == _2;
				bool flag18 = !flag17;
				object obj23 = !flag18;
				text3 = null;
				obj3 = _2;
				if (obj23 == null)
				{
					bool flag19 = _0024eGGBEG(text);
					bool flag20 = !flag19;
					object obj24 = !flag20;
					text3 = null;
					obj3 = text;
					if (obj24 == null)
					{
						uint num9 = _0024QQePkO((LobbyDetails)num2);
						bool flag21 = num9 == 0;
						object obj25 = !flag21;
						text3 = null;
						obj3 = num2;
						if (obj25 != null)
						{
							bool flag22 = (Handle)num6 != null;
							bool flag23 = !flag22;
							obj12 = obj4;
							text3 = null;
							num6 = num2;
							if (flag23)
							{
								continue;
							}
							bool flag24 = num2 == 0;
							num = 0u;
							enumerator = enumerator2;
							obj9 = 0;
							obj12 = obj4;
							enumerator3 = enumerator2;
							ex4 = (NullReferenceException)(&enumerator);
							num3 = num4;
							text2 = null;
							obj3 = null;
							result = (List<LobbyDetails>)num2;
							if (!flag24)
							{
								((LobbyDetails)num2).Release();
								obj12 = obj4;
								text3 = null;
								num6 = num2;
								continue;
							}
							goto IL_068b;
						}
					}
				}
			}
			if (num2 != 0)
			{
				((LobbyDetails)num2).Release();
				continue;
			}
			goto IL_061b;
		}
		// not recovered: Method not found @277284C
		num = 0u;
		enumerator = enumerator2;
		obj9 = 0;
		enumerator3 = enumerator2;
		ex4 = (NullReferenceException)(&enumerator);
		obj3 = null;
		ex3 = (NullReferenceException)(&enumerator);
		result = (List<LobbyDetails>)num6;
		goto IL_05de;
		IL_066e:
		ex3 = new NullReferenceException();
		goto IL_067c;
	}

	[Token(Token = "0x60007F8")]
	[Address(RVA = "0x1AFF43C", Offset = "0x1AFB43C", Length = "0x44")]
	public static int _0024ZToxZd(int _1, int _2, bool _3)
	{
		if (_1 >= 1)
		{
			if (_1 < _2)
			{
				bool flag = !_3;
				object obj = !flag;
				object obj2 = ~obj;
				object obj3 = ((obj2 != null) ? ((object)0) : ((object)5));
				object obj4 = obj3 + _1;
				return obj4 + 100;
			}
			int num = 100 - _1;
			object obj5 = num - 1;
			bool flag2 = (nint)obj5 < 0;
			bool flag3 = obj5 == null;
			int num2 = num ^ 1;
			int num3 = num ^ obj5;
			int num4 = num2 & num3;
			bool flag4 = num4 < 0;
			bool flag5 = flag2 == flag4;
			object obj6 = !flag3;
			object obj7 = flag5 & obj6;
			object obj8 = ~obj7;
			if (obj8 == null)
			{
				return num;
			}
			return 1;
		}
		return 0;
	}

	[Token(Token = "0x60007F9")]
	[Address(RVA = "0x1AFF5B0", Offset = "0x1AFB5B0", Length = "0x8C")]
	public static int _0024EUsahb(int _1, int _2, int _3, int _4, int _5, bool _6)
	{
		if (_1 >= 1)
		{
			object obj = _2 + _1;
			if ((nint)obj <= _3)
			{
				object obj2 = _3 - _4;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
				{
					int num;
					if (_1 < _5)
					{
						bool flag = !_6;
						object obj3 = !flag;
						object obj4 = ~obj3;
						object obj5 = ((obj4 != null) ? ((object)0) : ((object)5));
						object obj6 = obj5 + _1;
						num = obj6 + 100;
					}
					else
					{
						int num2 = 100 - _1;
						object obj7 = num2 - 1;
						bool flag2 = (nint)obj7 < 0;
						bool flag3 = obj7 == null;
						int num3 = num2 ^ 1;
						int num4 = num2 ^ obj7;
						int num5 = num3 & num4;
						bool flag4 = num5 < 0;
						bool flag5 = flag2 == flag4;
						object obj8 = !flag3;
						object obj9 = flag5 & obj8;
						object obj10 = ~obj9;
						num = ((obj10 != null) ? 1 : num2);
					}
					if (_2 >= 2 && (nint)obj > _5)
					{
						int num6 = num - 30;
						object obj11 = num6 - 1;
						bool flag6 = (nint)obj11 < 0;
						bool flag7 = obj11 == null;
						int num7 = num6 ^ 1;
						int num8 = num6 ^ obj11;
						int num9 = num7 & num8;
						bool flag8 = num9 < 0;
						bool flag9 = flag6 == flag8;
						object obj12 = !flag7;
						object obj13 = flag9 & obj12;
						object obj14 = ~obj13;
						num = ((obj14 != null) ? 1 : num6);
					}
					return num;
				}
				if (_2 <= 1)
				{
					object obj15 = _3 - _1;
					return obj15 + 1;
				}
			}
		}
		return 0;
	}

	[Token(Token = "0x60007FB")]
	[Address(RVA = "0x1AFF3AC", Offset = "0x1AFB3AC", Length = "0x90")]
	private static bool _0024RcWYHz(string _1)
	{
		bool flag = int.TryParse(_1, out var _);
		bool flag2 = !flag;
		bool result2 = false;
		if (!flag2)
		{
			int num = _0024GIXhmU;
			object obj = -num;
			object obj2 = (((nint)obj >= 0) ? obj : ((object)(0 - obj)));
			object obj3 = obj2 - 4;
			bool flag3 = (nint)obj3 < 0;
			object obj4 = obj2 ^ 4;
			object obj5 = obj2 ^ obj3;
			object obj6 = obj4 & obj5;
			bool flag4 = (nint)obj6 < 0;
			bool flag5 = flag3 == flag4;
			bool flag6 = !flag5;
			result2 = flag6;
		}
		return result2;
	}

	[Token(Token = "0x60007FC")]
	[Address(RVA = "0x1AFF794", Offset = "0x1AFB794", Length = "0x64")]
	private bool _0024wbznoE(LobbyDetails _1, uint _2)
	{
		uint num = _0024QQePkO(_1);
		bool flag = (int)num < (int)_2;
		object obj = !flag;
		object obj2 = num - _2;
		bool flag2 = obj2 == null;
		object obj3 = ~obj;
		object obj4 = obj3 | flag2;
		object obj5;
		if (obj4 == null && ((RoomManager)num)._0024pGVUht(_1, out var _3) != 0)
		{
			bool flag3 = _0024eGGBEG(_3);
			obj5 = (flag3 ? 1 : 0) ^ 1;
		}
		else
		{
			obj5 = 0;
		}
		return (byte)(obj5 & 1) != 0;
	}

	[Token(Token = "0x60007FD")]
	[Address(RVA = "0x1AFF7F8", Offset = "0x1AFB7F8", Length = "0xFC")]
	private unsafe static void _0024XfEIdA(List<LobbyDetails> _1)
	{
		object obj = default;
		object obj2 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		nint num = default;
		if (_1 != null)
		{
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)_1).GetEnumerator();
			List<System.__Canon>.Enumerator enumerator2 = default;
			if (!enumerator2.MoveNext())
			{
				// not recovered: Method not found @277284C
				obj = 0;
				obj2 = 0;
				ex = (NullReferenceException)(&enumerator2);
				ex2 = (NullReferenceException)(&enumerator2);
				num = unchecked((nint)null);
				goto IL_0075;
			}
			NullReferenceException ex3 = new NullReferenceException();
			obj = 0;
			obj2 = 0;
			ex = (NullReferenceException)(&enumerator2);
			num = unchecked((nint)null);
		}
		ex2 = new NullReferenceException();
		goto IL_00d9;
		IL_00d9:
		// not recovered: Method not found @186C100
		object obj3;
		OutOfMemoryException ex4;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
			obj3 = obj2;
		}
		else
		{
			bool flag = num != 1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag)
			{
				goto IL_0207;
			}
			// not recovered: Method not found @3AE3D70
			object obj4 = default;
			obj3 = obj4;
			// not recovered: Method not found @3AE3D80
			obj2 = obj4;
		}
		// not recovered: Method not found @277284C
		bool flag2 = obj3 == null;
		ex2 = ex;
		num = unchecked((nint)null);
		if (flag2)
		{
			goto IL_0075;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		ex4 = ex6;
		num = unchecked((nint)null);
		goto IL_0207;
		IL_0207:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0075:
		bool flag3 = obj == null;
		object obj5 = !flag3;
		if (obj5 == null)
		{
			return;
		}
		goto IL_00d9;
	}

	[Token(Token = "0x60007FE")]
	[Address(RVA = "0x1AF5DBC", Offset = "0x1AF1DBC", Length = "0x3BC")]
	public void _0024NJZMZt(string _1)
	{
		// not recovered: Unmanaged memory load: [3CDABB8]
		object obj = 0;
		_0024jDHXVI obj2 = new _0024jDHXVI();
		object obj3 = obj2 + 16;
		obj3 = this;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 24;
		obj4 = _1;
		// not recovered: Method not found @1833880
		string text = ((string)obj4).Trim();
		string text2 = text.ToUpperInvariant();
		obj4 = text2;
		// not recovered: Method not found @1833880
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [v85 @ X8_v4+10]
		if ((nint)0 == 0)
		{
			return;
		}
		object obj6 = this + 256;
		_0024dOXRSV = null;
		// not recovered: Method not found @1833880
		bool flag = (byte)(~(_0024EeLtfN ? 1u : 0u)) != 0;
		object obj7 = !flag;
		if (obj7 == null)
		{
			bool flag2 = (byte)(~(_0024kiikBD ? 1u : 0u)) != 0;
			object obj8 = !flag2;
			if (obj8 == null)
			{
				bool flag3 = _0024RMAdzb != null;
				bool flag4 = !flag3;
				nint num = unchecked((nint)null);
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [3CD8258]
					object obj9 = 0;
					if (_0024SQNFQT._0024eBNpgR)
					{
						object obj10 = obj9;
						// not recovered: Unmanaged memory load: [v190 @ X0_v77+98]
						object obj11 = 0;
						// not recovered: Unmanaged memory load: [v293 @ X8_v42+60]
						bool flag5 = (nint)0 == 0;
						object obj12 = !flag5;
						num = unchecked((nint)null);
						if (obj12 == null)
						{
							goto IL_0199;
						}
					}
					goto IL_01f8;
				}
			}
		}
		goto IL_0199;
		IL_01f8:
		if (!_0024qkTDXM())
		{
			return;
		}
		bool flag6 = string.IsNullOrEmpty(_0024zmtAXF);
		bool flag7 = !flag6;
		object obj13 = !flag7;
		object obj15;
		object obj16;
		string text3;
		if (obj13 == null && (string)obj4 == _0024vxzzyN)
		{
			// not recovered: Unmanaged memory load: [3CDABC8]
			object obj14 = 0;
			text3 = (string)obj14;
			obj15 = this + 72;
			obj15 = obj14;
			obj16 = 0;
			goto IL_041d;
		}
		_0024KsxFcP = false;
		_0024TBOPSW = false;
		// not recovered: Unmanaged memory load: [3CD94E8]
		object obj17 = 0;
		object obj18 = obj17;
		// not recovered: Unmanaged memory load: [v286 @ X9_v2+98]
		object obj19 = 0;
		bool flag8;
		if (!(UnityEngine.Object)obj19)
		{
			flag8 = false;
		}
		else
		{
			object obj20 = obj17;
			// not recovered: Unmanaged memory load: [v322 @ X8_v25+98]
			object obj21 = 0;
			flag8 = ((SessionRules)obj21)._0024yOjqiO;
		}
		_0024PBLtFb = flag8;
		int num2 = _0024uaUlGp + 1;
		// not recovered: Unmanaged memory load: [3CDABD0]
		object obj22 = 0;
		_0024uaUlGp = num2;
		obj2._0024GsQJAD = num2;
		string text4 = (string)obj22 + obj2._0024UdZMbb;
		_0024EeLtfN = true;
		float time = Time.time;
		_0024PLMAiI = time;
		object obj23 = this + 72;
		obj23 = text4;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj24 = 0;
		object obj25 = default;
		Action _2 = new Action(obj2, (IntPtr)obj25);
		// not recovered: Unmanaged memory load: [3CDABC0]
		obj25 = 0;
		_0024YSeaJC(_2);
		return;
		IL_041d:
		// not recovered: Method not found @1833880
		return;
		IL_0199:
		bool flag9 = _0024lcpame;
		bool flag10 = !flag9;
		object obj26 = !flag10;
		if (obj26 != null || _0024uJNaVh._0024ZMneaX)
		{
			goto IL_01f8;
		}
		object obj27 = this + 256;
		_0024dOXRSV = (string)obj4;
		// not recovered: Method not found @1833880
		float time2 = Time.time;
		// not recovered: Unmanaged memory load: [3CDABD0]
		object obj28 = 0;
		float num3 = time2 + 30f;
		_0024JhxKZv = num3;
		string text5 = (string)obj28 + (string)obj4;
		obj15 = this + 72;
		obj15 = text5;
		obj16 = 0;
		text3 = text5;
		goto IL_041d;
	}

	[Token(Token = "0x60007FF")]
	[Address(RVA = "0x1AFF8F4", Offset = "0x1AFB8F4", Length = "0x134")]
	private void _0024UDDZPD(string _1, int _2, int _3)
	{
		// not recovered: Unmanaged memory load: [3CDB310]
		object obj = 0;
		_0024DVwybK obj2 = new _0024DVwybK();
		// not recovered: Unmanaged memory load: [3CDB008]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDB318]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CDB0D0]
		object _4 = 0;
		obj2._0024gJjATG = _2;
		object obj5 = obj2 + 24;
		obj5 = this;
		// not recovered: Method not found @1833880
		object obj6 = obj2 + 32;
		obj6 = _1;
		// not recovered: Method not found @1833880
		obj2._0024jwuUnv = _3;
		Action<System.__Canon> _5 = new Action<System.__Canon>(obj2, (IntPtr)obj4);
		_0024XBJRrN((string)_4, (string)obj6, _3: false, _4: true, 0, 0u, (Action<List<LobbyDetails>>)_5);
	}

	[Token(Token = "0x6000800")]
	[Address(RVA = "0x1AFFA4C", Offset = "0x1AFBA4C", Length = "0x174")]
	private void _0024DVvDxY(string _1, int _2, int _3)
	{
		// not recovered: Unmanaged memory load: [3CDB320]
		object obj = 0;
		_0024ByhpHZ obj2 = new _0024ByhpHZ();
		obj2._0024wluAmX = _2;
		object obj3 = obj2 + 24;
		obj3 = this;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 32;
		obj4 = _1;
		// not recovered: Method not found @1833880
		if (obj2._0024wluAmX == _0024uaUlGp)
		{
			object obj5 = codeTries + 2;
			if ((nint)obj5 > _3)
			{
				float time = Time.time;
				// not recovered: Unmanaged memory load: [3CD4898]
				object obj6 = 0;
				_0024PLMAiI = time;
				object obj7 = default;
				Action action = new Action(obj2, (IntPtr)obj7);
				// not recovered: Unmanaged memory load: [3CDB328]
				obj7 = 0;
				// not recovered: Unmanaged memory load: [A1D994]
				IEnumerator routine = ((RoomManager)(object)action)._0024uMerNg(0f, action);
				Coroutine coroutine = StartCoroutine(routine);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CDB330]
				object obj8 = 0;
				object obj9 = this + 72;
				obj9 = obj8;
				// not recovered: Method not found @1833880
				_ = 0;
				_ = 0;
				_ = 0;
			}
		}
	}

	[Token(Token = "0x6000801")]
	[Address(RVA = "0x1AFFC44", Offset = "0x1AFBC44", Length = "0x168")]
	private void _0024CyKblJ(string _1, int _2, int _3)
	{
		// not recovered: Unmanaged memory load: [3CDB340]
		object obj = 0;
		_0024KziTlg obj2 = new _0024KziTlg();
		// not recovered: Unmanaged memory load: [3CDB1D8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDB008]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CDB348]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CDACE0]
		object _4 = 0;
		obj2._0024VuaIjd = _2;
		object obj6 = obj2 + 24;
		obj6 = this;
		// not recovered: Method not found @1833880
		object obj7 = obj2 + 32;
		obj7 = _1;
		// not recovered: Method not found @1833880
		obj2._0024kFLhKS = _3;
		float time = Time.time;
		_0024PLMAiI = time;
		string _5 = (string)obj3 + (string)obj7;
		Action<System.__Canon> _6 = new Action<System.__Canon>(obj2, (IntPtr)obj5);
		_0024XBJRrN(_5, (string)_4, _3: true, _4: false, 0, 0u, (Action<List<LobbyDetails>>)_6);
	}

	[IteratorStateMachine(typeof(_0024RB))]
	[Token(Token = "0x6000802")]
	[Address(RVA = "0x1AFFBC0", Offset = "0x1AFBBC0", Length = "0x84")]
	private IEnumerator _0024uMerNg(float _1, Action _2)
	{
		// not recovered: Unmanaged memory load: [3CDB338]
		object obj = 0;
		_0024PEXLzt obj2 = new _0024PEXLzt(0);
		if (obj2 != null)
		{
			obj2._0024BdHIiW = _1;
			object obj3 = obj2 + 40;
			obj3 = _2;
			// not recovered: Method not found @1833880
			return obj2;
		}
		return (IEnumerator)new NullReferenceException();
	}

	[Token(Token = "0x6000803")]
	[Address(RVA = "0x1AFFDAC", Offset = "0x1AFBDAC", Length = "0x120")]
	public void _0024pZoXJh()
	{
		_0024TBOPSW = false;
		int num = _0024uaUlGp + 1;
		_0024WnHxMn = false;
		_0024uaUlGp = num;
		if (string.IsNullOrEmpty(_0024zmtAXF))
		{
			// not recovered: Unmanaged memory load: [3CD7488]
			object obj = 0;
			object obj2 = this + 72;
			obj2 = obj;
			// not recovered: Method not found @1833880
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CDAC10]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [3CDB350]
			object obj5 = 0;
			_0024EeLtfN = true;
			float time = Time.time;
			_0024PLMAiI = time;
			object obj6 = this + 72;
			obj6 = obj3;
			// not recovered: Method not found @1833880
			Action _ = new Action(this, (IntPtr)obj5);
			_0024YSeaJC(_);
		}
	}

	[Token(Token = "0x6000804")]
	[Address(RVA = "0x1AFFECC", Offset = "0x1AFBECC", Length = "0x1A0")]
	public void _0024qOQtOr(Action<int> _1)
	{
		// not recovered: Unmanaged memory load: [3CDB358]
		object obj = 0;
		object obj6 = default;
		object obj9 = default;
		while (true)
		{
			_0024FsnTZb obj2 = new _0024FsnTZb();
			object obj3 = obj2 + 24;
			obj3 = _1;
			// not recovered: Method not found @1833880
			object obj4 = obj2 + 40;
			obj4 = this;
			// not recovered: Method not found @1833880
			bool flag = _0024RMAdzb != null;
			if (flag)
			{
				LobbyInterface lobbyInterface = ((RoomManager)flag)._0024PrXNTc;
				if (lobbyInterface == null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [3CD4898]
				object obj5 = 0;
				obj2._0024sCLTGK = 0;
				obj2._0024dupwuD = 2;
				Action action = new Action(obj2, (IntPtr)obj6);
				// not recovered: Unmanaged memory load: [3CDB360]
				obj6 = 0;
				object obj7 = obj2 + 48;
				obj7 = action;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD7318]
				object obj8 = 0;
				Action<System.__Canon> action2 = new Action<System.__Canon>(obj2, (IntPtr)obj9);
				// not recovered: Unmanaged memory load: [3CDB368]
				obj9 = 0;
				// not recovered: Indirect call: v70.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
				// not recovered: Unmanaged memory load: [3CDB370]
				object obj10 = 0;
				IntPtr method_code = ((Delegate)action2).method_code;
				IntPtr method = ((Delegate)action2).method;
				IntPtr invoke_impl = ((Delegate)action2).invoke_impl;
				object obj11 = obj10;
				// not recovered: Indirect jump: v92 @ X3_v4 (System.IntPtr) (should have been resolved before IL gen)
				continue;
			}
			break;
		}
	}

	[Token(Token = "0x6000805")]
	[Address(RVA = "0x1B0006C", Offset = "0x1AFC06C", Length = "0x1E8")]
	public unsafe void _0024WBvVNc(string _1, Action<string, int> _2)
	{
		// not recovered: Unmanaged memory load: [3CDB378]
		object obj = 0;
		_0024RPkEar obj2 = new _0024RPkEar();
		object obj3 = obj2 + 24;
		obj3 = this;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 32;
		obj4 = _2;
		// not recovered: Method not found @1833880
		Utf8String productUserIdString = _1;
		ProductUserId productUserId = ProductUserId.FromString(productUserIdString);
		bool flag = _0024RMAdzb != null;
		if (!flag)
		{
			return;
		}
		LobbyInterface lobbyInterface = ((RoomManager)flag)._0024PrXNTc;
		bool flag2 = lobbyInterface == null;
		bool flag3 = !flag2;
		object obj5 = !flag3;
		if (obj5 != null)
		{
			return;
		}
		bool flag4 = productUserId == null;
		bool flag5 = !flag4;
		object obj6 = !flag5;
		if (obj6 == null)
		{
			LobbyInterface lobbyInterface2 = ((RoomManager)flag4)._0024PrXNTc;
			CreateLobbySearchOptions options = default;
			Result result = lobbyInterface2.CreateLobbySearch(ref options, out *(LobbySearch*)(obj2 + 16));
			bool flag6 = result == Result.Success;
			object obj7 = !flag6;
			if (obj7 == null)
			{
				// not recovered: Method not found @1833880
				LobbySearchSetTargetUserIdOptions options2 = default;
				Result result2 = obj2._0024HzxQsj.SetTargetUserId(ref options2);
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD9970]
				object obj8 = 0;
				object obj9 = default;
				LobbySearchOnFindCallback completionDelegate = new LobbySearchOnFindCallback(obj2, (IntPtr)obj9);
				// not recovered: Unmanaged memory load: [3CDB380]
				obj9 = 0;
				LobbySearchFindOptions options3 = default;
				obj2._0024HzxQsj.Find(ref options3, null, completionDelegate);
			}
		}
	}

	[Token(Token = "0x6000806")]
	[Address(RVA = "0x1AF6648", Offset = "0x1AF2648", Length = "0xE4")]
	public void _0024Jflghp()
	{
		bool flag = string.IsNullOrEmpty(_0024zmtAXF);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null && ~(_0024EeLtfN ? 1u : 0u) != 0)
		{
			// not recovered: Unmanaged memory load: [3CDAC10]
			object obj2 = 0;
			_0024EeLtfN = true;
			int num = _0024uaUlGp + 1;
			_0024uaUlGp = num;
			float time = Time.time;
			_0024PLMAiI = time;
			object obj3 = this + 72;
			obj3 = obj2;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj4 = 0;
			object obj5 = default;
			Action _ = new Action(this, (IntPtr)obj5);
			// not recovered: Unmanaged memory load: [3CDAC08]
			obj5 = 0;
			_0024YSeaJC(_);
		}
	}

	[Token(Token = "0x6000807")]
	[Address(RVA = "0x1AFD8C4", Offset = "0x1AF98C4", Length = "0x3B0")]
	private bool _0024qkTDXM()
	{
		bool flag = (byte)(~(_0024EeLtfN ? 1u : 0u)) != 0;
		object obj = !flag;
		bool result = false;
		object obj7;
		int _;
		string text3;
		string text4;
		string text5;
		object obj12;
		object obj13;
		object obj3;
		object obj18;
		string text;
		if (obj == null)
		{
			if (_0024uJNaVh._0024ZMneaX)
			{
				// not recovered: Unmanaged memory load: [3CDB250]
				object obj2 = 0;
				text = (string)obj2;
				obj3 = this + 72;
				obj3 = obj2;
				int num3 = 0;
				goto IL_0427;
			}
			// not recovered: Unmanaged memory load: [3CD7478]
			object obj4 = 0;
			if (_0024mgHCdO._0024TuhcKq)
			{
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [v234 @ X0_v56+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v260 @ X8_v50+2A]
				if ((nint)0 == 0)
				{
					// not recovered: Unmanaged memory load: [3CDB238]
					obj7 = 0;
					goto IL_044c;
				}
			}
			if (_0024lcpame)
			{
				// not recovered: Unmanaged memory load: [3CDB1F8]
				obj7 = 0;
			}
			else
			{
				if (SessionRules._0024EtIUmn(out _, out var _2))
				{
					_0024TBOPSW = false;
					if (_2 != null)
					{
						int num;
						if (_2._stringLength > 0)
						{
							// not recovered: Unmanaged memory load: [3CDB208]
							object obj8 = 0;
							string text2 = (string)obj8 + _2;
							num = _;
							text3 = text2;
						}
						else
						{
							if (_ <= 60)
							{
								// not recovered: Unmanaged memory load: [3CDB218]
								object obj9 = 0;
								text3 = (string)obj9;
								goto IL_04d4;
							}
							// not recovered: Unmanaged memory load: [3CDB230]
							object obj10 = 0;
							text3 = (string)obj10;
							num = _;
						}
						if (num > 65534)
						{
							// not recovered: Unmanaged memory load: [3CD4A78]
							object obj11 = 0;
							text4 = (string)obj11;
							goto IL_049a;
						}
						if (num <= 120)
						{
							goto IL_04d4;
						}
						int num2 = default;
						text5 = num2.ToString();
						// not recovered: Unmanaged memory load: [3CD4BD8]
						obj12 = 0;
						// not recovered: Unmanaged memory load: [3CDB210]
						obj13 = 0;
						goto IL_0506;
					}
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
				if (_0024RMAdzb != null)
				{
					bool flag2 = _0024SQNFQT._0024eBNpgR;
					if (!flag2)
					{
						LobbyInterface lobbyInterface = ((RoomManager)flag2)._0024PrXNTc;
						result = lobbyInterface != null;
						goto IL_0528;
					}
					// not recovered: Method not found @1B02994
					object obj15 = default;
					object obj14 = obj15 & 1;
					if (obj14 == null || _0024SQNFQT._0024OrCBuW)
					{
						bool flag3 = _0024SQNFQT._0024IVYkWz;
						bool flag4 = !flag3;
						// not recovered: Unmanaged memory load: [3CDB220]
						obj7 = 0;
						object obj16 = !flag4;
						object obj17 = ~obj16;
						if (obj17 == null)
						{
							// not recovered: Unmanaged memory load: [3CDB200]
							obj7 = 0;
						}
						obj18 = 0;
					}
					else
					{
						// not recovered: Unmanaged memory load: [3CDB228]
						obj7 = 0;
						obj18 = 0;
					}
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CDB240]
					obj7 = 0;
					obj18 = 0;
				}
			}
			goto IL_044c;
		}
		goto IL_0528;
		IL_0427:
		// not recovered: Method not found @1833880
		result = false;
		goto IL_0528;
		IL_04d4:
		text5 = _.ToString();
		// not recovered: Unmanaged memory load: [3CD4BD8]
		obj12 = 0;
		// not recovered: Unmanaged memory load: [3CDB248]
		obj13 = 0;
		goto IL_0506;
		IL_0528:
		return result;
		IL_044c:
		text = (string)obj7;
		obj3 = this + 72;
		obj3 = obj7;
		goto IL_0427;
		IL_049a:
		string text6 = text3 + text4;
		obj3 = this + 72;
		obj3 = text6;
		obj18 = 0;
		text = text6;
		goto IL_0427;
		IL_0506:
		string text7 = (string)obj12 + text5 + (string)obj13;
		text4 = text7;
		goto IL_049a;
	}

	[Token(Token = "0x6000808")]
	[Address(RVA = "0x1AFBB74", Offset = "0x1AF7B74", Length = "0x28")]
	private void _0024rLgniB(string _1)
	{
		object obj = this + 72;
		obj = _1;
		// not recovered: Method not found @1833880
		_ = 0;
		_ = 0;
		_ = 0;
	}

	[Token(Token = "0x6000809")]
	[Address(RVA = "0x1AFED30", Offset = "0x1AFAD30", Length = "0x28")]
	private void _0024gHRXSN(string _1, string _2, bool _3, Action<List<LobbyDetails>> _4)
	{
		_0024XBJRrN(_1, _2, _3, _4: false, 0, 0u, _4);
	}

	[Token(Token = "0x600080A")]
	[Address(RVA = "0x1AFFA28", Offset = "0x1AFBA28", Length = "0x24")]
	private void _0024ileVyY(string _1, string _2, bool _3, bool _4, Action<List<LobbyDetails>> _5)
	{
		_0024XBJRrN(_1, _2, _3, _4, 0, 0u, _5);
	}

	[Token(Token = "0x600080B")]
	[Address(RVA = "0x1AFE55C", Offset = "0x1AFA55C", Length = "0x2E8")]
	private unsafe void _0024XBJRrN(string _1, string _2, bool _3, bool _4, int _5, uint _6, Action<List<LobbyDetails>> _7)
	{
		// not recovered: Unmanaged memory load: [3CDB2A0]
		object obj = 0;
		_0024DPAmUm obj2 = new _0024DPAmUm();
		// not recovered: Unmanaged memory load: [3CDB2B0]
		object obj3 = 0;
		obj2._0024iMDzoc = _3;
		object obj4 = obj2 + 32;
		obj4 = this;
		// not recovered: Method not found @1833880
		object obj5 = obj2 + 48;
		obj5 = _7;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj6 = obj2 + 40;
		obj6 = list;
		// not recovered: Method not found @1833880
		RoomManager roomManager = default;
		LobbyInterface lobbyInterface = roomManager._0024PrXNTc;
		ref LobbySearch reference = ref *(LobbySearch*)(obj6 - 24);
		CreateLobbySearchOptions options = default;
		Result result = lobbyInterface.CreateLobbySearch(ref options, out reference);
		if (result != Result.Success)
		{
			_0024iuNxbH = true;
			object obj7 = obj5;
			// not recovered: Indirect call: [v157 @ X8_v28+18] (should have been resolved before IL gen)
			return;
		}
		// not recovered: Unmanaged memory load: [3CD9990]
		object obj8 = 0;
		string text = bucketId;
		string text2 = (string)obj8;
		((RoomManager)result)._0024AVVkug(reference, (string)obj8, bucketId);
		if (_1 != null)
		{
			((RoomManager)result)._0024AVVkug(reference, _1, _2);
			text2 = _1;
			text = _2;
		}
		bool flag = !_4;
		object obj9 = !flag;
		if (obj9 == null)
		{
			string text3 = _0024dYERMN;
			// not recovered: Unmanaged memory load: [3CDB1C8]
			object obj10 = 0;
			text2 = (string)obj10;
			((RoomManager)(object)text3)._0024AVVkug(reference, (string)obj10, text3);
			text = text3;
		}
		LobbySearch lobbySearch;
		long num;
		if (_5 >= 1)
		{
			// not recovered: Unmanaged memory load: [3CDB2B8]
			object obj11 = 0;
			object obj12 = obj11;
			// not recovered: Unmanaged memory load: [v305 @ X0_v30+98]
			object obj13 = 0;
			LobbySearch _8 = reference;
			// not recovered: Unmanaged memory load: [v307 @ X8_v24+8]
			_0024oitpcD(_8, (Utf8String)0, _5);
			bool flag2 = _6 == 0;
			num = _5;
			if (!flag2)
			{
				lobbySearch = reference;
				goto IL_0286;
			}
		}
		else
		{
			bool flag3 = _6 == 0;
			num = (long)text2;
			if (!flag3)
			{
				lobbySearch = reference;
				goto IL_0286;
			}
		}
		goto IL_02d4;
		IL_02d4:
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD9970]
		object obj14 = 0;
		object obj15 = default;
		LobbySearchOnFindCallback completionDelegate = new LobbySearchOnFindCallback(obj2, (IntPtr)obj15);
		// not recovered: Unmanaged memory load: [3CDB2C0]
		obj15 = 0;
		LobbySearchFindOptions options2 = default;
		obj2._0024MekUZw.Find(ref options2, null, completionDelegate);
		return;
		IL_0286:
		// not recovered: Unmanaged memory load: [3CDB2B8]
		object obj16 = 0;
		object obj17 = obj16;
		// not recovered: Unmanaged memory load: [v343 @ X8_v18+98]
		object obj18 = 0;
		LobbySearch _9 = lobbySearch;
		// not recovered: Unmanaged memory load: [v331 @ X8_v19+10]
		_0024oitpcD(_9, (Utf8String)0, (int)_6);
		num = (int)_6;
		goto IL_02d4;
	}

	[Token(Token = "0x600080C")]
	[Address(RVA = "0x1B00254", Offset = "0x1AFC254", Length = "0x158")]
	private unsafe void _0024AVVkug(LobbySearch _1, string _2, string _3)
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
		LobbySearchSetParameterOptions options = default;
		Result result = _1.SetParameter(ref options);
	}

	[Token(Token = "0x600080D")]
	[Address(RVA = "0x1B003AC", Offset = "0x1AFC3AC", Length = "0x130")]
	private unsafe static void _0024oitpcD(LobbySearch _1, Utf8String _2, long _3)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		_ = 0;
		_ = 0;
		_ = 0;
		// not recovered: Method not found @1833880
		long? num = _3;
		AttributeDataValue attributeDataValue = default;
		attributeDataValue.AsInt64 = (long?)(object)0;
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 48));
		_ = 0;
		_ = 0;
		// not recovered: Method not found @1833880
		object obj4 = default;
		AttributeData? attributeData = (AttributeData)(&obj4);
		// not recovered: Method not found @3AE3D60
		object obj6 = default;
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj6, 8));
		// not recovered: Method not found @1833880
		// not recovered: Method not found @3AE3D60
		LobbySearchSetParameterOptions options = default;
		Result result = _1.SetParameter(ref options);
	}

	[Token(Token = "0x600080E")]
	[Address(RVA = "0x1B004DC", Offset = "0x1AFC4DC", Length = "0x1D4")]
	private unsafe void _0024NTliDE(string _1, bool _2, bool _3 = false)
	{
		// not recovered: Unmanaged memory load: [3CDB388]
		object obj = 0;
		_0024vwthzC obj2 = new _0024vwthzC();
		// not recovered: Unmanaged memory load: [3CD9920]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDB390]
		object obj4 = 0;
		object obj5 = obj2 + 16;
		obj5 = this;
		// not recovered: Method not found @1833880
		object obj6 = obj2 + 32;
		obj6 = _1;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1833880
		Utf8String utf8String = bucketId;
		ProductUserId productUserId = default;
		object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref productUserId, 24));
		// not recovered: Method not found @1833880
		// not recovered: Method not found @3AE3D60
		RoomManager roomManager = default;
		LobbyInterface lobbyInterface = roomManager._0024PrXNTc;
		OnCreateLobbyCallback completionDelegate = new OnCreateLobbyCallback(obj2, (IntPtr)obj4);
		CreateLobbyOptions options = default;
		lobbyInterface.CreateLobby(ref options, null, completionDelegate);
	}

	[Token(Token = "0x600080F")]
	[Address(RVA = "0x1AFD018", Offset = "0x1AF9018", Length = "0x40C")]
	private unsafe void _0024LUBddn(string _1, string _2, int _3 = 1)
	{
		// not recovered: Unmanaged memory load: [3CDB1B8]
		object obj = 0;
		_0024BMCZnw obj2 = new _0024BMCZnw();
		bool flag = obj2 == null;
		UpdateLobbyOptions updateLobbyOptions = (UpdateLobbyOptions)0;
		LobbyModification lobbyModification = null;
		int num = 0;
		UpdateLobbyModificationOptions updateLobbyModificationOptions = (UpdateLobbyModificationOptions)0;
		string text = null;
		string text2 = _1;
		int num3 = default;
		int num2 = num3;
		object obj3 = 66646016;
		object obj9 = default;
		object obj10 = default;
		NullReferenceException ex = default;
		object obj11;
		string text3 = default;
		NullReferenceException ex2;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD87A0]
			obj3 = 0;
			obj2._0024tVfZFE = num3;
			object obj4 = obj2 + 32;
			obj4 = this;
			// not recovered: Method not found @1833880
			num2 = obj2 + 40;
			((int*)num2)->m_value = (int)_1;
			// not recovered: Method not found @1833880
			text2 = (string)(obj2 + 48);
			text2 = text3;
			// not recovered: Method not found @1833880
			Utf8String utf8String = _0024zmtAXF;
			string text4 = default;
			object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref text4, 8));
			// not recovered: Method not found @1833880
			// not recovered: Method not found @1833880
			RoomManager roomManager = default;
			LobbyInterface lobbyInterface = roomManager._0024PrXNTc;
			bool flag2 = (object)lobbyInterface == null;
			updateLobbyOptions = (UpdateLobbyOptions)0;
			lobbyModification = null;
			num = 0;
			updateLobbyModificationOptions = (UpdateLobbyModificationOptions)_0024RMAdzb;
			string text5 = (string)(object)_0024RMAdzb;
			text = (string)(object)_0024RMAdzb;
			if (!flag2)
			{
				Result result = lobbyInterface.UpdateLobbyModification(ref updateLobbyModificationOptions, out *(LobbyModification*)(obj2 + 16));
				bool flag3 = result == Result.Success;
				object obj6 = !flag3;
				if (obj6 != null)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [3CDB0D0]
				object _4 = 0;
				((RoomManager)result)._0024iTjzIV(obj2._0024ZbVkDS, (string)_4, (string)((int*)num2)->m_value);
				// not recovered: Unmanaged memory load: [3CDB0E0]
				object _5 = 0;
				((RoomManager)result)._0024iTjzIV(obj2._0024ZbVkDS, (string)_5, text2);
				string text6 = _0024dYERMN;
				// not recovered: Unmanaged memory load: [3CDB1C8]
				object _6 = 0;
				((RoomManager)(object)text6)._0024iTjzIV(obj2._0024ZbVkDS, (string)_6, text6);
				int num4 = _0024GIXhmU;
				string text7 = num.ToString();
				// not recovered: Unmanaged memory load: [3CDB1D0]
				object _7 = 0;
				((RoomManager)(object)text7)._0024iTjzIV(obj2._0024ZbVkDS, (string)_7, text7);
				// not recovered: Unmanaged memory load: [3CDB0E8]
				object obj7 = 0;
				text = (string)obj7;
				bool flag4 = text2 == (string)obj7;
				bool flag5 = !flag4;
				lobbyModification = null;
				num3 = (int)text7;
				text3 = null;
				text5 = (string)(object)_0024RMAdzb;
				if (flag5)
				{
					goto IL_0460;
				}
				bool flag6 = _0024bStCri == null;
				updateLobbyOptions = (UpdateLobbyOptions)0;
				lobbyModification = null;
				num3 = (int)text7;
				text3 = null;
				text5 = (string)(object)_0024RMAdzb;
				if (!flag6)
				{
					HashSet<System.__Canon>.Enumerator enumerator = ((HashSet<System.__Canon>)(object)_0024bStCri).GetEnumerator();
					// not recovered: Unmanaged memory load: [3CDB1D8]
					obj3 = 0;
					// not recovered: Unmanaged memory load: [3CDACE0]
					object obj8 = 0;
					num3 = (int)text7;
					text3 = null;
					HashSet<System.__Canon>.Enumerator enumerator2 = default;
					while (enumerator2.MoveNext())
					{
						bool flag7 = null != (string)((int*)num2)->m_value;
						bool flag8 = !flag7;
						text3 = null;
						if (!flag8)
						{
							string text8 = (string)obj3 + null;
							((RoomManager)(object)text8)._0024iTjzIV(obj2._0024ZbVkDS, text8, (string)obj8);
							num3 = (int)obj8;
							text3 = text8;
						}
					}
					// not recovered: Method not found @2771C34
					updateLobbyOptions = (UpdateLobbyOptions)0;
					lobbyModification = null;
					obj9 = 0;
					obj10 = 0;
					ex = (NullReferenceException)(&enumerator2);
					text5 = (string)(object)_0024RMAdzb;
					text = null;
					ex2 = (NullReferenceException)(&enumerator2);
					obj11 = 3;
					goto IL_06f9;
				}
			}
		}
		goto IL_051b;
		IL_0460:
		// not recovered: Method not found @1833880
		RoomManager roomManager2 = default;
		LobbyInterface lobbyInterface2 = roomManager2._0024PrXNTc;
		// not recovered: Unmanaged memory load: [3CD9940]
		object obj12 = 0;
		object obj13 = default;
		OnUpdateLobbyCallback completionDelegate = new OnUpdateLobbyCallback(obj2, (IntPtr)obj13);
		// not recovered: Unmanaged memory load: [3CDB1C0]
		obj13 = 0;
		bool flag9 = (object)lobbyInterface2 == null;
		updateLobbyOptions = (UpdateLobbyOptions)obj2._0024ZbVkDS;
		lobbyModification = obj2._0024ZbVkDS;
		num3 = 0;
		text3 = (string)obj13;
		text = (string)(object)obj2;
		if (!flag9)
		{
			lobbyInterface2.UpdateLobby(ref updateLobbyOptions, null, completionDelegate);
			return;
		}
		goto IL_051b;
		IL_051b:
		ex2 = new NullReferenceException();
		goto IL_0529;
		IL_06f9:
		bool flag10 = obj9 == null;
		object obj14 = !flag10;
		if (obj14 == null)
		{
			if ((nint)obj11 != 3)
			{
				bool flag11 = obj11 == null;
				object obj15 = !flag11;
				if (obj15 != null)
				{
					return;
				}
			}
			goto IL_0460;
		}
		goto IL_0529;
		IL_06d6:
		// not recovered: Method not found @15D4FDC
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0529:
		// not recovered: Method not found @186C100
		object obj16;
		OutOfMemoryException ex3;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj9 = 1;
			obj16 = obj10;
		}
		else
		{
			bool flag12 = (nint)text != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag12)
			{
				goto IL_06d6;
			}
			// not recovered: Method not found @3AE3D70
			object obj17 = default;
			obj16 = obj17;
			// not recovered: Method not found @3AE3D80
			obj10 = obj17;
		}
		// not recovered: Method not found @2771C34
		bool flag13 = obj16 == null;
		object obj18 = !flag13;
		if (obj18 == null)
		{
			text = null;
			ex2 = ex;
			obj11 = 0;
			goto IL_06f9;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		text = null;
		ex3 = ex5;
		goto IL_06d6;
	}

	[Token(Token = "0x6000810")]
	[Address(RVA = "0x1B006B0", Offset = "0x1AFC6B0", Length = "0x158")]
	private unsafe void _0024iTjzIV(LobbyModification _1, string _2, string _3)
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

	[Token(Token = "0x6000811")]
	[Address(RVA = "0x1B00808", Offset = "0x1AFC808", Length = "0x1CC")]
	private unsafe void _0024RlHEAn(LobbyDetails _1, string _2, bool _3, bool _4 = false, bool _5 = false, bool _6 = false, Action _7 = null)
	{
		// not recovered: Unmanaged memory load: [3CDB398]
		object obj = 0;
		_0024HuyNns obj2 = new _0024HuyNns();
		// not recovered: Unmanaged memory load: [3CDB3A0]
		object obj3 = 0;
		object obj4 = obj2 + 16;
		obj4 = this;
		// not recovered: Method not found @1833880
		object obj5 = obj2 + 24;
		obj5 = _1;
		// not recovered: Method not found @1833880
		obj2._0024VnQcCN = _5;
		obj2._0024XsRLtQ = _4;
		object obj6 = obj2 + 56;
		obj6 = _2;
		// not recovered: Method not found @1833880
		obj2._0024zBUgCG = _3;
		obj2._0024jlNafZ = _6;
		object obj7 = obj2 + 72;
		obj7 = _7;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1833880
		object obj9 = default;
		object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 8));
		// not recovered: Method not found @1833880
		RoomManager roomManager = default;
		uint num = roomManager._0024pGVUht((LobbyDetails)obj5, out *(string*)(obj2 + 40));
		LobbyInterface lobbyInterface = ((RoomManager)num)._0024PrXNTc;
		object obj10 = default;
		OnJoinLobbyCallback completionDelegate = new OnJoinLobbyCallback(obj2, (IntPtr)obj10);
		// not recovered: Unmanaged memory load: [3CDB3A8]
		obj10 = 0;
		JoinLobbyOptions options = default;
		lobbyInterface.JoinLobby(ref options, null, completionDelegate);
	}

	[Token(Token = "0x6000812")]
	[Address(RVA = "0x1B009D4", Offset = "0x1AFC9D4", Length = "0x178")]
	private void _0024UGLySj(Result _1, string _2, bool _3, bool _4, bool _5, bool _6, Action _7)
	{
		object obj = _3 | _5;
		object obj2 = obj & 1;
		if (obj2 != null)
		{
			bool flag = !_4;
			object obj3 = !flag;
			if (obj3 == null)
			{
				object obj4 = !_5;
				bool flag2 = (byte)(1 & obj4) != 0;
				_0024EeLtfN = false;
				_0024TBOPSW = flag2;
				_0024NBXgcl = _5;
				float time = Time.time;
				// not recovered: Unmanaged memory load: [3CDB268]
				object obj5 = 0;
				float num = time + 2f;
				object obj6 = this + 72;
				obj6 = obj5;
				// not recovered: Method not found @1833880
				return;
			}
		}
		if (_6)
		{
			_0024NTliDE(_2, _2: false);
			return;
		}
		object obj7;
		if (_1 == Result.LobbyTooManyPlayers)
		{
			// not recovered: Unmanaged memory load: [3CDB3B0]
			obj7 = 0;
		}
		else
		{
			if (_7 != null)
			{
				IntPtr method_code = ((Delegate)_7).method_code;
				IntPtr method = ((Delegate)_7).method;
				IntPtr invoke_impl = ((Delegate)_7).invoke_impl;
				// not recovered: Indirect jump: v142 @ X2_v1 (System.IntPtr) (should have been resolved before IL gen)
			}
			// not recovered: Unmanaged memory load: [3CDB3B8]
			obj7 = 0;
		}
		object obj8 = this + 72;
		obj8 = obj7;
		// not recovered: Method not found @1833880
		_ = 0;
		_ = 0;
		_ = 0;
	}

	[Token(Token = "0x6000813")]
	[Address(RVA = "0x1B00B4C", Offset = "0x1AFCB4C", Length = "0x100")]
	private unsafe uint _0024nuwynd(string _1)
	{
		Utf8String utf8String = _1;
		// not recovered: Method not found @1833880
		CopyLobbyDetailsHandleOptions copyLobbyDetailsHandleOptions = default;
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref copyLobbyDetailsHandleOptions, 8));
		// not recovered: Method not found @1833880
		RoomManager roomManager = default;
		LobbyInterface lobbyInterface = roomManager._0024PrXNTc;
		if ((object)lobbyInterface != null)
		{
			CopyLobbyDetailsHandleOptions options = default;
			if (lobbyInterface.CopyLobbyDetailsHandle(ref options, out var outLobbyDetailsHandle) != Result.Success)
			{
				return 0u;
			}
			if ((object)outLobbyDetailsHandle != null)
			{
				LobbyDetailsGetMemberCountOptions options2 = default;
				uint memberCount = outLobbyDetailsHandle.GetMemberCount(ref options2);
				if ((object)outLobbyDetailsHandle != null)
				{
					outLobbyDetailsHandle.Release();
					return memberCount;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x6000814")]
	[Address(RVA = "0x1B00C4C", Offset = "0x1AFCC4C", Length = "0xCC")]
	private void _0024vAKMLI()
	{
		if ((bool)joinClip && (bool)_0024mktgnT)
		{
			_0024mktgnT.PlayOneShot(joinClip, joinVolume);
		}
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v69 @ X8_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v70 @ X8_v7+8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v70 @ X8_v7+8]
		if ((nint)0 != 0)
		{
			// not recovered: Indirect jump: [v71 @ X8_v8+18] (should have been resolved before IL gen)
		}
	}

	[Token(Token = "0x6000815")]
	[Address(RVA = "0x1AFDCB0", Offset = "0x1AF9CB0", Length = "0x218")]
	private unsafe void _0024YSeaJC(Action _1)
	{
		// not recovered: Unmanaged memory load: [3CDB258]
		object obj = 0;
		_0024FRlkeN obj2 = new _0024FRlkeN();
		object obj3 = obj2 + 16;
		obj3 = _1;
		// not recovered: Method not found @1833880
		object obj4 = this + 160;
		if (string.IsNullOrEmpty((string)obj4))
		{
			object obj5 = obj3;
			// not recovered: Unmanaged memory load: [v88 @ X8_v16+40]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v88 @ X8_v16+28]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v88 @ X8_v16+18]
			object obj8 = 0;
			// not recovered: Indirect jump: v117 @ X2_v4 (should have been resolved before IL gen)
		}
		Utf8String utf8String = (string)obj4;
		object obj10 = default;
		object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj10, 8));
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1833880
		_0024mgHCdO._0024DgfXEd();
		_0024zmtAXF = null;
		// not recovered: Method not found @1833880
		object obj11 = this + 328;
		_0024PbNFSr = null;
		// not recovered: Method not found @1833880
		object obj12 = this + 432;
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj13 = (_0024zIdTaq = (string)0);
		// not recovered: Method not found @1833880
		object obj14 = this + 80;
		obj14 = obj13;
		// not recovered: Method not found @1833880
		_ = 0;
		_ = 0;
		RoomManager roomManager = default;
		LobbyInterface lobbyInterface = roomManager._0024PrXNTc;
		// not recovered: Unmanaged memory load: [3CD8908]
		object obj15 = 0;
		object obj16 = default;
		OnLeaveLobbyCallback completionDelegate = new OnLeaveLobbyCallback(obj2, (IntPtr)obj16);
		// not recovered: Unmanaged memory load: [3CDB260]
		obj16 = 0;
		LeaveLobbyOptions options = default;
		lobbyInterface.LeaveLobby(ref options, null, completionDelegate);
	}

	[Token(Token = "0x6000816")]
	[Address(RVA = "0x1B00D18", Offset = "0x1AFCD18", Length = "0x280")]
	public unsafe bool _0024nCjiJC(List<ProductUserId> _1)
	{
		LobbyDetails outLobbyDetailsHandle;
		uint memberCount;
		if (_1 != null)
		{
			int version = _1._version + 1;
			_1._size = 0;
			_1._version = version;
			if (_1._size >= 1)
			{
				Array.Clear(_1._items, 0, _1._size);
			}
			if (string.IsNullOrEmpty(_0024zmtAXF))
			{
				return true;
			}
			bool flag = _0024RMAdzb != null;
			if (flag)
			{
				LobbyInterface lobbyInterface = ((RoomManager)flag)._0024PrXNTc;
				bool flag2 = lobbyInterface == null;
				bool flag3 = !flag2;
				object obj = !flag3;
				if (obj == null)
				{
					Utf8String utf8String = _0024zmtAXF;
					// not recovered: Method not found @1833880
					CopyLobbyDetailsHandleOptions copyLobbyDetailsHandleOptions = default;
					object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref copyLobbyDetailsHandleOptions, 8));
					// not recovered: Method not found @1833880
					RoomManager roomManager = default;
					LobbyInterface lobbyInterface2 = roomManager._0024PrXNTc;
					if ((object)lobbyInterface2 != null)
					{
						CopyLobbyDetailsHandleOptions options = default;
						if (lobbyInterface2.CopyLobbyDetailsHandle(ref options, out outLobbyDetailsHandle) != Result.Success)
						{
							goto IL_01c1;
						}
						if ((object)outLobbyDetailsHandle != null)
						{
							LobbyDetailsGetMemberCountOptions options2 = default;
							memberCount = outLobbyDetailsHandle.GetMemberCount(ref options2);
							ProductUserId productUserId = _0024RMAdzb;
							if ((object)_0024RMAdzb != null)
							{
								nint num = (nint)productUserId;
								// not recovered: Indirect call: [v385 @ X9_v7 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
								if (memberCount == 0)
								{
									goto IL_049f;
								}
								// not recovered: Unmanaged memory load: [3CD8940]
								object obj3 = 0;
								LobbyDetailsGetMemberByIndexOptions lobbyDetailsGetMemberByIndexOptions = (LobbyDetailsGetMemberByIndexOptions)0;
								LobbyDetailsGetMemberByIndexOptions options3 = default;
								string text = default;
								string text2 = default;
								while ((object)outLobbyDetailsHandle != null)
								{
									ProductUserId memberByIndex = outLobbyDetailsHandle.GetMemberByIndex(ref options3);
									if (memberByIndex != null)
									{
										if ((object)memberByIndex == null)
										{
											break;
										}
										nint num2 = (nint)memberByIndex;
										// not recovered: Unmanaged memory load: [v435 @ X8_v16 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160]
										num = 0;
										// not recovered: Indirect call: [v435 @ X8_v16 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
										bool flag4 = text != text2;
										bool flag5 = !flag4;
										productUserId = (ProductUserId)num2;
										if (!flag5)
										{
											productUserId = (ProductUserId)(object)_1._items;
											num = (nint)obj3;
											int version2 = _1._version + 1;
											_1._version = version2;
											if (_1._items == null)
											{
												break;
											}
											int size = _1._size;
											// not recovered: Unmanaged memory load: [v401 @ X8_v15 (Epic.OnlineServices.ProductUserId)+18]
											bool flag6 = (nint)size < (nint)0;
											object obj4 = !flag6;
											if (obj4 == null)
											{
												int size2 = _1._size + 1;
												_1._size = size2;
												// not recovered: Unmanaged memory load: [v401 @ X8_v15 (Epic.OnlineServices.ProductUserId)+18]
												num = 0;
												int size3 = _1._size;
												// not recovered: Unmanaged memory load: [v401 @ X8_v15 (Epic.OnlineServices.ProductUserId)+18]
												bool flag7 = (nint)size3 < (nint)0;
												object obj5 = !flag7;
												if (obj5 != null)
												{
													goto IL_0504;
												}
												object obj6 = productUserId + _1._size;
												object obj7 = obj6 + 32;
												obj7 = memberByIndex;
												// not recovered: Method not found @1833880
											}
											else
											{
												// not recovered: Unmanaged memory load: [v385 @ X9_v7 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+38]
												productUserId = (ProductUserId)0;
												((List<System.__Canon>)(object)_1).AddWithResize((System.__Canon)(object)memberByIndex);
											}
										}
									}
									lobbyDetailsGetMemberByIndexOptions = (LobbyDetailsGetMemberByIndexOptions)(lobbyDetailsGetMemberByIndexOptions + 1);
									if ((object)memberCount != (object)lobbyDetailsGetMemberByIndexOptions)
									{
										continue;
									}
									goto IL_049f;
								}
							}
						}
					}
					goto IL_04f6;
				}
			}
			goto IL_01c1;
		}
		goto IL_04f6;
		IL_049f:
		_0024XAnCoK = (int)memberCount;
		if ((object)outLobbyDetailsHandle != null)
		{
			outLobbyDetailsHandle.Release();
			bool flag8 = memberCount == 0;
			return !flag8;
		}
		goto IL_04f6;
		IL_04f6:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0504;
		IL_0504:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
		IL_01c1:
		return false;
	}

	[Token(Token = "0x6000817")]
	[Address(RVA = "0x1B00F98", Offset = "0x1AFCF98", Length = "0x1F0")]
	public unsafe void _0024MZudVf(ProductUserId _1)
	{
		bool flag = string.IsNullOrEmpty(_0024zmtAXF);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null || !(_0024RMAdzb != null))
		{
			return;
		}
		bool flag3 = _1 == null;
		bool flag4 = !flag3;
		object obj2 = !flag4;
		if (obj2 != null)
		{
			return;
		}
		string text = _0024kDMGGA();
		ProductUserId productUserId = _0024RMAdzb;
		nint num = (nint)productUserId;
		// not recovered: Indirect call: [v85 @ X9_v3 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
		string text2 = default;
		bool flag5 = text != text2;
		bool flag6 = !flag5;
		object obj3 = !flag6;
		if (obj3 == null)
		{
			Utf8String utf8String = _0024zmtAXF;
			// not recovered: Method not found @1833880
			KickMemberOptions kickMemberOptions = default;
			object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref kickMemberOptions, 8));
			// not recovered: Method not found @1833880
			object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref kickMemberOptions, 16));
			// not recovered: Method not found @1833880
			RoomManager roomManager = default;
			LobbyInterface lobbyInterface = roomManager._0024PrXNTc;
			// not recovered: Unmanaged memory load: [3CDB130]
			object obj6 = 0;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v212 @ X8_v11+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v214 @ X8_v12+18]
			OnKickMemberCallback completionDelegate = (OnKickMemberCallback)0;
			// not recovered: Unmanaged memory load: [v214 @ X8_v12+18]
			bool flag7 = (nint)0 == 0;
			object obj9 = !flag7;
			if (obj9 == null)
			{
				// not recovered: Unmanaged memory load: [3CD8948]
				object obj10 = 0;
				object obj11 = default;
				OnKickMemberCallback onKickMemberCallback = new OnKickMemberCallback(obj8, (IntPtr)obj11);
				// not recovered: Unmanaged memory load: [3CDB3C0]
				obj11 = 0;
				object obj12 = obj6;
				// not recovered: Unmanaged memory load: [v233 @ X8_v16+98]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [v233 @ X8_v16+98]
				object obj14 = (nint)0 + (nint)24;
				// not recovered: Method not found @1833880
				completionDelegate = onKickMemberCallback;
			}
			KickMemberOptions options = default;
			lobbyInterface.KickMember(ref options, null, completionDelegate);
		}
	}

	[Token(Token = "0x6000818")]
	[Address(RVA = "0x1AFD668", Offset = "0x1AF9668", Length = "0x174")]
	public unsafe string _0024kDMGGA()
	{
		bool flag = string.IsNullOrEmpty(_0024zmtAXF);
		bool flag2 = !flag;
		object obj = !flag2;
		string result = null;
		if (obj == null)
		{
			bool flag3 = _0024RMAdzb != null;
			bool flag4 = !flag3;
			result = null;
			if (!flag4)
			{
				LobbyInterface lobbyInterface = ((RoomManager)null)._0024PrXNTc;
				bool flag5 = lobbyInterface == null;
				bool flag6 = !flag5;
				object obj2 = !flag6;
				result = null;
				if (obj2 == null)
				{
					Utf8String utf8String = _0024zmtAXF;
					// not recovered: Method not found @1833880
					CopyLobbyDetailsHandleOptions copyLobbyDetailsHandleOptions = default;
					object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref copyLobbyDetailsHandleOptions, 8));
					// not recovered: Method not found @1833880
					RoomManager roomManager = default;
					LobbyInterface lobbyInterface2 = roomManager._0024PrXNTc;
					if ((object)lobbyInterface2 != null)
					{
						CopyLobbyDetailsHandleOptions options = default;
						Result result2 = lobbyInterface2.CopyLobbyDetailsHandle(ref options, out var outLobbyDetailsHandle);
						bool flag7 = result2 == Result.Success;
						object obj4 = !flag7;
						result = null;
						if (obj4 != null)
						{
							goto IL_0234;
						}
						if ((object)outLobbyDetailsHandle != null)
						{
							LobbyDetailsGetLobbyOwnerOptions options2 = default;
							ProductUserId lobbyOwner = outLobbyDetailsHandle.GetLobbyOwner(ref options2);
							if ((object)outLobbyDetailsHandle != null)
							{
								outLobbyDetailsHandle.Release();
								bool flag8 = lobbyOwner != null;
								bool flag9 = !flag8;
								result = null;
								if (!flag9)
								{
									if ((object)lobbyOwner == null)
									{
										goto IL_01ea;
									}
									nint num = (nint)lobbyOwner;
									// not recovered: Indirect call: [v90 @ X8_v14 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
								}
								goto IL_0234;
							}
						}
					}
					goto IL_01ea;
				}
			}
		}
		goto IL_0234;
		IL_01ea:
		return (string)(object)new NullReferenceException();
		IL_0234:
		return result;
	}

	[Token(Token = "0x6000819")]
	[Address(RVA = "0x1AFC2D8", Offset = "0x1AF82D8", Length = "0x1A4")]
	private unsafe void _0024TslJIh()
	{
		Utf8String utf8String = _0024zmtAXF;
		// not recovered: Method not found @1833880
		CopyLobbyDetailsHandleOptions copyLobbyDetailsHandleOptions = default;
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref copyLobbyDetailsHandleOptions, 8));
		// not recovered: Method not found @1833880
		RoomManager roomManager = default;
		LobbyInterface lobbyInterface = roomManager._0024PrXNTc;
		CopyLobbyDetailsHandleOptions options = default;
		if (lobbyInterface.CopyLobbyDetailsHandle(ref options, out var outLobbyDetailsHandle) != Result.Success)
		{
			bool flag = (byte)(~(_0024EeLtfN ? 1u : 0u)) != 0;
			object obj2 = !flag;
			if (obj2 == null && ++_0024xDLJts >= 3)
			{
				_0024lIUqHg();
			}
			return;
		}
		_0024xDLJts = 0;
		LobbyDetailsGetMemberCountOptions options2 = default;
		uint memberCount = outLobbyDetailsHandle.GetMemberCount(ref options2);
		_0024XAnCoK = (int)memberCount;
		LobbyDetailsGetLobbyOwnerOptions options3 = default;
		ProductUserId lobbyOwner = outLobbyDetailsHandle.GetLobbyOwner(ref options3);
		bool flag2 = lobbyOwner != null;
		bool flag3 = !flag2;
		RoomManager roomManager2 = (RoomManager)flag2;
		if (!flag3)
		{
			nint num = (nint)lobbyOwner;
			// not recovered: Indirect call: [v194 @ X8_v11 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
			string text = default;
			_0024PbNFSr = text;
			object obj3 = this + 328;
			// not recovered: Method not found @1833880
		}
		// not recovered: Unmanaged memory load: [3CDAD18]
		object _ = 0;
		string text2 = roomManager2._0024IGntYT(outLobbyDetailsHandle, (string)_);
		bool flag4 = (byte)(~(_0024cVTbvV ? 1u : 0u)) != 0;
		object obj4 = !flag4;
		if (obj4 == null && text2 != null)
		{
			object obj5 = this + 432;
			_0024zIdTaq = text2;
			// not recovered: Method not found @1833880
		}
		outLobbyDetailsHandle.Release();
	}

	[Token(Token = "0x600081A")]
	[Address(RVA = "0x1B01318", Offset = "0x1AFD318", Length = "0x2AC")]
	public unsafe bool _0024DUzifI(string _1)
	{
		// not recovered: Unmanaged memory load: [3CDB3D0]
		object obj = 0;
		_0024mYzEiw obj2 = new _0024mYzEiw();
		if (obj2 != null)
		{
			object obj3 = obj2 + 16;
			obj3 = this;
			// not recovered: Method not found @1833880
			object obj4 = obj2 + 40;
			obj4 = _1;
			// not recovered: Method not found @1833880
			if (_0024jOehAC)
			{
				bool flag = (byte)(~(_0024TqSyLa ? 1u : 0u)) != 0;
				object obj5 = !flag;
				if (obj5 == null)
				{
					bool flag2 = (byte)(~(_0024cVTbvV ? 1u : 0u)) != 0;
					object obj6 = !flag2;
					if (obj6 == null)
					{
						float time = Time.time;
						if (!(time < _0024FaNDBv))
						{
							string text = _0024yUiyoP._0024KCzIhQ();
							object obj7 = obj2 + 48;
							obj7 = text;
							// not recovered: Method not found @1833880
							Utf8String utf8String = _0024zmtAXF;
							object obj9 = default;
							object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj9, 8));
							// not recovered: Method not found @1833880
							// not recovered: Method not found @1833880
							RoomManager roomManager = default;
							LobbyInterface lobbyInterface = roomManager._0024PrXNTc;
							if ((object)lobbyInterface != null)
							{
								UpdateLobbyModificationOptions options = default;
								Result result = lobbyInterface.UpdateLobbyModification(ref options, out *(LobbyModification*)(obj2 + 24));
								if (result != Result.Success)
								{
									goto IL_01ca;
								}
								// not recovered: Unmanaged memory load: [3CDAD18]
								object obj10 = 0;
								string text2 = (string)obj4;
								string text3 = (string)obj10;
								((RoomManager)result)._0024iTjzIV(obj2._0024fqWWzO, (string)obj10, (string)obj4);
								string text4 = (string)obj7;
								if (obj7 != null)
								{
									if (text4._stringLength >= 1)
									{
										bool flag3 = (string)obj7 != _0024TYOrEK;
										bool flag4 = !flag3;
										text3 = null;
										if (!flag4)
										{
											// not recovered: Unmanaged memory load: [3CDB3E0]
											object obj11 = 0;
											text2 = (string)obj7;
											text3 = (string)obj11;
											((RoomManager)flag3)._0024iTjzIV(obj2._0024fqWWzO, (string)obj11, (string)obj7);
										}
									}
									_0024cVTbvV = true;
									float time2 = Time.time;
									float num = time2 + 4f;
									_0024FaNDBv = num;
									object obj12 = obj2 + 32;
									obj12 = _0024zmtAXF;
									// not recovered: Method not found @1833880
									// not recovered: Method not found @1833880
									RoomManager roomManager2 = default;
									LobbyInterface lobbyInterface2 = roomManager2._0024PrXNTc;
									// not recovered: Unmanaged memory load: [3CD9940]
									object obj13 = 0;
									object obj14 = default;
									OnUpdateLobbyCallback completionDelegate = new OnUpdateLobbyCallback(obj2, (IntPtr)obj14);
									// not recovered: Unmanaged memory load: [3CDB3D8]
									obj14 = 0;
									if ((object)lobbyInterface2 != null)
									{
										UpdateLobbyOptions options2 = default;
										lobbyInterface2.UpdateLobby(ref options2, null, completionDelegate);
										return true;
									}
								}
							}
							goto IL_03b6;
						}
					}
				}
			}
			goto IL_01ca;
		}
		goto IL_03b6;
		IL_03b6:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_01ca:
		return false;
	}

	[Token(Token = "0x600081B")]
	[Address(RVA = "0x1B01188", Offset = "0x1AFD188", Length = "0x190")]
	private void _0024lIUqHg()
	{
		if (~(_0024TqSyLa ? 1u : 0u) == 0)
		{
			_0024NBXgcl = true;
		}
		else
		{
			bool flag = (byte)(~(_0024gFSvdO ? 1u : 0u)) != 0;
			object obj = !flag;
			if (obj == null)
			{
				string text = _0024vxzzyN;
				if (text._stringLength >= 1)
				{
					object obj2 = this + 256;
					_0024dOXRSV = text;
					// not recovered: Method not found @1833880
					float time = Time.time;
					float num = time + 1.1107041E+09f;
					_0024JhxKZv = num;
				}
			}
		}
		_0024xDLJts = 0;
		int num2 = _0024uaUlGp + 1;
		_0024uaUlGp = num2;
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDB3C8]
		object obj4 = 0;
		_0024mgHCdO._0024DgfXEd();
		object obj5 = this + 160;
		obj5 = 0;
		// not recovered: Method not found @1833880
		object obj6 = this + 328;
		_0024PbNFSr = null;
		// not recovered: Method not found @1833880
		object obj7 = this + 432;
		_0024zIdTaq = (string)obj3;
		// not recovered: Method not found @1833880
		object obj8 = this + 80;
		obj8 = obj3;
		// not recovered: Method not found @1833880
		_0024XAnCoK = 0;
		_0024gFSvdO = false;
		float time2 = Time.time;
		object obj9 = this + 72;
		obj9 = obj4;
		float num3 = time2 + 2f;
		// not recovered: Method not found @1833880
		_ = 0;
		_ = 0;
		_ = 0;
		if (~(_0024gFSvdO ? 1u : 0u) == 0)
		{
			_0024TBOPSW = true;
			float time3 = Time.time;
			float num4 = time3 + 2f;
			_0024gUcrKj = num4;
		}
	}

	[Token(Token = "0x600081C")]
	[Address(RVA = "0x1AFF0C0", Offset = "0x1AFB0C0", Length = "0x13C")]
	private unsafe uint _0024pGVUht(LobbyDetails _1, out string _2)
	{
		ref string reference = ref *(string*)null;
		// not recovered: Method not found @1833880
		if ((object)_1 != null)
		{
			LobbyDetailsCopyInfoOptions options = default;
			Result result = _1.CopyInfo(ref options, out var outLobbyDetailsInfo);
			bool flag = result == Result.Success;
			object obj = !flag;
			uint result2 = 0u;
			if (obj == null)
			{
				bool flag2 = (LobbyDetailsInfo)outLobbyDetailsInfo == (LobbyDetailsInfo)(object)0;
				result2 = 0u;
				if (!flag2)
				{
					LobbyDetailsInfo value = outLobbyDetailsInfo.Value;
					Utf8String utf8String = default;
					bool flag3 = utf8String != null;
					bool flag4 = !flag3;
					object obj2 = 0;
					if (!flag4)
					{
						LobbyDetailsInfo value2 = outLobbyDetailsInfo.Value;
						object obj3 = default;
						if (obj3 == null)
						{
							goto IL_0161;
						}
						object obj4 = obj3;
						// not recovered: Indirect call: [v179 @ X8_v17+160] (should have been resolved before IL gen)
						object obj5 = default;
						obj2 = obj5;
					}
					reference = ref *(string*)obj2;
					// not recovered: Method not found @1833880
					LobbyDetailsInfo value3 = outLobbyDetailsInfo.Value;
					LobbyDetailsInfo value4 = outLobbyDetailsInfo.Value;
					object obj6 = default;
					object obj7 = default;
					uint num = (uint)(obj6 - obj7);
					bool flag5 = (nint)obj6 < (int)num;
					object obj8 = !flag5;
					object obj9 = ~obj8;
					object obj10 = ~obj9;
					result2 = ((obj10 != null) ? num : 0u);
				}
			}
			return result2;
		}
		goto IL_0161;
		IL_0161:
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x600081D")]
	[Address(RVA = "0x1AFF480", Offset = "0x1AFB480", Length = "0x130")]
	private uint _0024QQePkO(LobbyDetails _1)
	{
		if ((object)_1 != null)
		{
			LobbyDetailsCopyInfoOptions options = default;
			Result result = _1.CopyInfo(ref options, out var outLobbyDetailsInfo);
			bool flag = result == Result.Success;
			object obj = !flag;
			uint result2 = 0u;
			if (obj == null)
			{
				bool flag2 = (LobbyDetailsInfo)outLobbyDetailsInfo == (LobbyDetailsInfo)(object)0;
				result2 = 0u;
				if (!flag2)
				{
					LobbyDetailsInfo value = outLobbyDetailsInfo.Value;
					LobbyDetailsInfo value2 = outLobbyDetailsInfo.Value;
					// not recovered: Unmanaged memory load: [3CDB0E0]
					object _2 = 0;
					string text = ((RoomManager)value2)._0024IGntYT(_1, (string)_2);
					// not recovered: Unmanaged memory load: [3CDB0F0]
					object obj2 = 0;
					bool flag3 = text == (string)obj2;
					bool flag4 = !flag3;
					object obj3 = !flag4;
					object obj4 = ~obj3;
					if (obj4 == null)
					{
						object obj5 = 360;
					}
					else
					{
						object obj5 = 40;
					}
					bool flag5 = (byte)(~(_0024PBLtFb ? 1u : 0u)) != 0;
					object obj6 = !flag5;
					uint num = default;
					result2 = num;
					if (obj6 == null)
					{
						object obj8 = default;
						object obj7 = obj8 - num;
						bool flag6 = (nint)obj8 < (int)num;
						object obj9 = !flag6;
						object obj10 = ~obj9;
						object obj11 = ~obj10;
						if (obj11 == null)
						{
							obj7 = 0;
						}
						// not recovered: Unmanaged memory load: [this @ X0 (RoomManager)+v132 @ X8_v13]
						uint num2 = (uint)(0 - obj7);
						bool flag7 = (int)num2 < (nint)obj7;
						object obj12 = !flag7;
						object obj13 = num2 - obj7;
						bool flag8 = obj13 == null;
						object obj14 = ~obj12;
						object obj15 = obj14 | flag8;
						result2 = 0u;
						if (obj15 == null)
						{
							uint num3 = (((int)num2 >= (int)num) ? num : num2);
							result2 = num3;
						}
					}
				}
			}
			return result2;
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x600081E")]
	[Address(RVA = "0x1B015C4", Offset = "0x1AFD5C4", Length = "0x38")]
	public static uint _0024wTzIsp(uint _1, uint _2, uint _3, bool _4)
	{
		if (_4)
		{
			return _2;
		}
		object obj = _1 - _2;
		bool flag = (int)_1 < (int)_2;
		object obj2 = !flag;
		object obj3 = ~obj2;
		object obj4 = ~obj3;
		if (obj4 == null)
		{
			obj = 0;
		}
		uint num = (uint)(int)(_3 - obj);
		bool flag2 = (int)_3 < (int)num;
		object obj5 = !flag2;
		object obj6 = _3 - num;
		bool flag3 = obj6 == null;
		object obj7 = ~obj5;
		object obj8 = obj7 | flag3;
		uint result = 0u;
		if (obj8 == null)
		{
			uint num2 = (((int)num >= (int)_2) ? _2 : num);
			result = num2;
		}
		return result;
	}

	[Token(Token = "0x6000821")]
	[Address(RVA = "0x1AF9928", Offset = "0x1AF5928", Length = "0x104")]
	public void _0024CnNWGc()
	{
		bool flag = _0024RMAdzb != null;
		if (!flag)
		{
			return;
		}
		LobbyInterface lobbyInterface = ((RoomManager)flag)._0024PrXNTc;
		bool flag2 = lobbyInterface == null;
		bool flag3 = !flag2;
		object obj = !flag3;
		if (obj != null)
		{
			return;
		}
		bool flag4 = (byte)(~(_0024EeLtfN ? 1u : 0u)) != 0;
		object obj2 = !flag4;
		if (obj2 != null)
		{
			return;
		}
		bool flag5 = _0024lcpame;
		bool flag6 = !flag5;
		object obj3 = !flag6;
		if (obj3 == null)
		{
			float time = Time.time;
			if (!(time < _0024bEPrUw))
			{
				float time2 = Time.time;
				// not recovered: Unmanaged memory load: [3CDB008]
				object obj4 = 0;
				float num = time2 + 8f;
				_0024bEPrUw = num;
				object obj5 = default;
				Action<System.__Canon> _ = new Action<System.__Canon>(this, (IntPtr)obj5);
				// not recovered: Unmanaged memory load: [3CDB010]
				obj5 = 0;
				uint _2 = staffSlots + 1;
				_0024XBJRrN(null, null, _3: false, _4: false, 1, _2, (Action<List<LobbyDetails>>)_);
			}
		}
	}

	[Token(Token = "0x6000822")]
	[Address(RVA = "0x1B0160C", Offset = "0x1AFD60C", Length = "0x4B4")]
	private unsafe void _0024bsKSOl(List<LobbyDetails> _1)
	{
		List<_0024MSbhlf> servers = Servers;
		bool flag = Servers == null;
		string text = null;
		LobbyDetails lobbyDetails2 = default;
		LobbyDetails lobbyDetails = lobbyDetails2;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		List<LobbyDetails> list = _1;
		IntPtr intPtr = default;
		int num = (int)(nint)intPtr;
		bool flag9 = default;
		object obj19 = default;
		NullReferenceException ex3 = default;
		object obj20;
		object obj21;
		object obj22;
		NullReferenceException ex7;
		if (!flag)
		{
			num = servers._size;
			int version = servers._version + 1;
			servers._size = 0;
			servers._version = version;
			bool flag2 = servers._size < 1;
			list = _1;
			if (!flag2)
			{
				Array.Clear(servers._items, 0, servers._size);
				object obj = 0;
				list = null;
			}
			bool flag3 = _1 == null;
			text = null;
			lobbyDetails = lobbyDetails2;
			enumerator = (List<System.__Canon>.Enumerator)0;
			if (!flag3)
			{
				// not recovered: Unmanaged memory load: [3CDB0E0]
				object _2 = 0;
				// not recovered: Unmanaged memory load: [3CDB0F0]
				object obj2 = 0;
				// not recovered: Unmanaged memory load: [3CDB3F0]
				object obj3 = 0;
				List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_1).GetEnumerator();
				text = null;
				NullReferenceException ex = (NullReferenceException)(&enumerator);
				LobbyDetails lobbyDetails3 = lobbyDetails2;
				RoomManager roomManager = default;
				RoomManager roomManager2 = default;
				List<System.__Canon>.Enumerator enumerator3 = default;
				List<System.__Canon>.Enumerator enumerator4;
				while (true)
				{
					bool flag4 = enumerator.MoveNext();
					if (!flag4)
					{
						break;
					}
					string text2 = ((RoomManager)flag4)._0024IGntYT(lobbyDetails2, (string)_2);
					uint num2 = ((RoomManager)(object)text2)._0024pGVUht(lobbyDetails2, out text);
					bool flag5 = text2 == (string)obj2;
					bool flag6 = (int)num2 < 1;
					System.__Canon _Canon = (System.__Canon)obj2;
					num = 0;
					if (!flag6)
					{
						bool flag7 = _0024eGGBEG(text);
						bool flag8 = !flag7;
						object obj4 = !flag8;
						flag9 = flag5;
						_Canon = (System.__Canon)(object)text;
						num = 0;
						if (obj4 == null)
						{
							bool flag10 = !flag5;
							object obj5 = !flag10;
							int num3 = 0;
							if (obj5 == null)
							{
								// not recovered: Unmanaged memory load: [3CDB0E8]
								lobbyDetails3 = (LobbyDetails)0;
								bool flag11 = text2 == (string)(object)lobbyDetails3;
								bool flag12 = !flag11;
								num3 = 0;
								flag9 = flag5;
								_Canon = (System.__Canon)(object)lobbyDetails3;
								num = 0;
								if (flag12)
								{
									goto IL_059a;
								}
							}
							List<System.__Canon> servers2 = (List<System.__Canon>)(object)Servers;
							// not recovered: Unmanaged memory load: [3CDB400]
							object obj6 = 0;
							_0024MSbhlf obj7 = new _0024MSbhlf();
							string text3 = ((RoomManager)(object)obj7)._0024PWnMLr(lobbyDetails2);
							bool flag13 = obj7 == null;
							flag9 = flag5;
							_Canon = (System.__Canon)(object)text3;
							num = num3;
							if (!flag13)
							{
								object obj8 = obj7 + 16;
								obj8 = text3;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CDAD18]
								object _3 = 0;
								string text4 = roomManager._0024IGntYT(lobbyDetails2, (string)_3);
								// not recovered: Unmanaged memory load: [3CD4A78]
								object obj9 = 0;
								string text5 = (string)((text4 != null) ? text4 : obj9);
								object obj10 = obj7 + 24;
								obj10 = text5;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CDB1D0]
								object obj11 = 0;
								obj7._0024aVTkrm = flag5;
								string _4 = roomManager2._0024IGntYT(lobbyDetails2, (string)obj11);
								bool flag14 = _0024RcWYHz(_4);
								bool flag15 = !flag5;
								obj7._0024fZswoz = (int)num2;
								obj7._0024XGzfsu = flag14;
								object obj12 = !flag15;
								object obj13 = ~obj12;
								if (obj13 == null)
								{
									object obj14 = 360;
								}
								else
								{
									object obj14 = 40;
								}
								// not recovered: Unmanaged memory load: [this @ X0 (RoomManager)+v715 @ X8_v40]
								obj7._0024ZAvdOq = 0;
								bool flag16 = Servers == null;
								flag9 = flag5;
								_Canon = (System.__Canon)(object)lobbyDetails2;
								num = (int)obj11;
								if (!flag16)
								{
									System.__Canon[] items = servers2._items;
									ex = (NullReferenceException)obj3;
									int version2 = servers2._version + 1;
									servers2._version = version2;
									bool flag17 = servers2._items == null;
									flag9 = flag5;
									_Canon = (System.__Canon)(object)lobbyDetails2;
									num = (int)obj11;
									if (!flag17)
									{
										version2 = servers2._size;
										bool flag18 = servers2._size < items.Length;
										object obj15 = !flag18;
										if (obj15 == null)
										{
											int size = servers2._size + 1;
											servers2._size = size;
											ex = (NullReferenceException)items.Length;
											bool flag19 = servers2._size < items.Length;
											object obj16 = !flag19;
											flag9 = flag5;
											list = (List<LobbyDetails>)(object)lobbyDetails2;
											num = (int)obj11;
											if (obj16 != null)
											{
												goto IL_0797;
											}
											object obj17 = servers2._items + servers2._size;
											object obj18 = obj17 + 32;
											obj18 = obj7;
											// not recovered: Method not found @1833880
											flag9 = flag5;
											_Canon = (System.__Canon)(object)obj7;
											num = (int)obj11;
											lobbyDetails3 = (LobbyDetails)(object)servers2._items;
										}
										else
										{
											lobbyDetails3 = (LobbyDetails)((Exception)ex)._stackTrace;
											// not recovered: Unmanaged memory load: [v340 @ X8_v29 (Epic.OnlineServices.Lobby.LobbyDetails)+58]
											num = 0;
											((List<System.__Canon>)(object)Servers).AddWithResize((System.__Canon)(object)obj7);
											flag9 = flag5;
											_Canon = (System.__Canon)(object)obj7;
										}
										goto IL_059a;
									}
								}
								goto IL_0773;
							}
							goto IL_0781;
						}
					}
					goto IL_059a;
					IL_0797:
					IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
					lobbyDetails = null;
					enumerator = enumerator3;
					obj19 = 0;
					enumerator4 = enumerator3;
					ex3 = (NullReferenceException)(&enumerator);
					goto IL_07cd;
					IL_0781:
					NullReferenceException ex4 = new NullReferenceException();
					list = (List<LobbyDetails>)(object)_Canon;
					goto IL_0797;
					IL_059a:
					if ((object)lobbyDetails2 != null)
					{
						lobbyDetails2.Release();
						continue;
					}
					NullReferenceException ex5 = new NullReferenceException();
					goto IL_0773;
					IL_0773:
					NullReferenceException ex6 = new NullReferenceException();
					goto IL_0781;
				}
				// not recovered: Method not found @277284C
				// not recovered: Unmanaged memory load: [3CDB130]
				obj20 = 0;
				obj21 = flag9;
				lobbyDetails = null;
				enumerator = enumerator3;
				obj19 = 0;
				enumerator4 = enumerator3;
				ex3 = (NullReferenceException)(&enumerator);
				list = null;
				ex7 = (NullReferenceException)(&enumerator);
				obj22 = 9;
				goto IL_0aaf;
			}
		}
		goto IL_07cd;
		IL_0a8c:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_07db:
		// not recovered: Method not found @186C100
		// not recovered: Unmanaged memory load: [3CDB130]
		obj20 = 0;
		object obj23;
		OutOfMemoryException ex8;
		if ((nint)list == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			lobbyDetails = (LobbyDetails)1;
			obj23 = obj19;
		}
		else
		{
			bool flag20 = (nint)list != 1;
			OutOfMemoryException ex9 = default;
			ex8 = ex9;
			if (flag20)
			{
				goto IL_0a8c;
			}
			// not recovered: Method not found @3AE3D70
			object obj24 = default;
			obj23 = obj24;
			// not recovered: Method not found @3AE3D80
			obj19 = obj24;
		}
		// not recovered: Method not found @277284C
		bool flag21 = obj23 == null;
		object obj25 = !flag21;
		if (obj25 == null)
		{
			obj21 = flag9;
			list = null;
			ex7 = ex3;
			obj22 = 0;
			goto IL_0aaf;
		}
		OutOfMemoryException ex10 = new OutOfMemoryException();
		list = null;
		ex8 = ex10;
		goto IL_0a8c;
		IL_07cd:
		ex7 = new NullReferenceException();
		goto IL_07db;
		IL_0aaf:
		bool flag22 = (object)lobbyDetails == null;
		object obj26 = !flag22;
		flag9 = (byte)(int)obj21 != 0;
		if (obj26 == null)
		{
			if ((nint)obj22 != 9)
			{
				bool flag23 = obj22 == null;
				object obj27 = !flag23;
				if (obj27 != null)
				{
					return;
				}
			}
			object obj28 = obj20;
			// not recovered: Unmanaged memory load: [v581 @ X0_v5+98]
			object obj29 = 0;
			// not recovered: Unmanaged memory load: [v583 @ X8_v7+20]
			Comparison<System.__Canon> comparison = (Comparison<System.__Canon>)0;
			// not recovered: Unmanaged memory load: [v583 @ X8_v7+20]
			bool flag24 = (nint)0 == 0;
			object obj30 = !flag24;
			if (obj30 == null)
			{
				// not recovered: Unmanaged memory load: [3CDB3E8]
				object obj31 = 0;
				obj21 = obj29;
				object obj32 = default;
				Comparison<System.__Canon> comparison2 = new Comparison<System.__Canon>(obj29, (IntPtr)obj32);
				// not recovered: Unmanaged memory load: [3CDB408]
				obj32 = 0;
				object obj33 = obj20;
				// not recovered: Unmanaged memory load: [v682 @ X8_v14+98]
				object obj34 = 0;
				// not recovered: Unmanaged memory load: [v682 @ X8_v14+98]
				object obj35 = (nint)0 + (nint)32;
				// not recovered: Method not found @1833880
				object obj = 0;
				list = (List<LobbyDetails>)(object)comparison2;
				num = (int)obj32;
				comparison = comparison2;
			}
			bool flag25 = Servers == null;
			flag9 = (byte)(int)obj21 != 0;
			if (!flag25)
			{
				((List<System.__Canon>)(object)Servers).Sort(comparison);
				_0024YdsBBn = true;
				return;
			}
			goto IL_07cd;
		}
		goto IL_07db;
	}

	[Token(Token = "0x6000823")]
	[Address(RVA = "0x1AFC0D0", Offset = "0x1AF80D0", Length = "0xBC")]
	private void _0024WQkmwM()
	{
		LobbyInterface lobbyInterface = _0024PrXNTc;
		bool flag = lobbyInterface == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			bool flag3 = _0024lcpame;
			bool flag4 = !flag3;
			object obj2 = !flag4;
			if (obj2 == null)
			{
				// not recovered: Unmanaged memory load: [3CDB008]
				object obj3 = 0;
				object obj4 = default;
				Action<System.__Canon> _ = new Action<System.__Canon>(this, (IntPtr)obj4);
				// not recovered: Unmanaged memory load: [3CDB138]
				obj4 = 0;
				_0024XBJRrN(null, null, _3: false, _4: true, 0, 0u, (Action<List<LobbyDetails>>)_);
			}
		}
	}

	[Token(Token = "0x6000824")]
	[Address(RVA = "0x1B01C8C", Offset = "0x1AFDC8C", Length = "0x108")]
	private static void _0024pFEZdn(Dictionary<string, HashSet<string>> _1, string _2, string _3)
	{
		if (_3 != null)
		{
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)_1).TryGetValue((System.__Canon)(object)_2, out System.__Canon _);
			bool flag2 = !flag;
			object obj = !flag2;
			HashSet<System.__Canon> hashSet = default;
			if (obj == null)
			{
				// not recovered: Unmanaged memory load: [3CD7DD0]
				object obj2 = 0;
				hashSet = (HashSet<System.__Canon>)(object)(((Dictionary<System.__Canon, System.__Canon>)(object)_1)[(System.__Canon)(object)_2] = (System.__Canon)(object)new HashSet<System.__Canon>());
			}
			bool flag3 = hashSet.Add((System.__Canon)(object)_3);
		}
	}

	[Token(Token = "0x6000825")]
	[Address(RVA = "0x1B01D94", Offset = "0x1AFDD94", Length = "0x180")]
	private unsafe static string _0024CSiNhK(Dictionary<string, HashSet<string>> _1)
	{
		bool flag = _1 == null;
		string text2 = default;
		string text = text2;
		string text3 = (string)66646016;
		object obj3 = default;
		NullReferenceException ex3 = default;
		nint num = default;
		NullReferenceException ex4;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj = 0;
			text3 = (string)obj;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = ((Dictionary<System.__Canon, System.__Canon>)(object)_1).GetEnumerator();
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = default;
			object obj2 = default;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = default;
			string text4;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4;
			while (enumerator2.MoveNext())
			{
				if (obj2 != null)
				{
					// not recovered: Unmanaged memory load: [v198 @ stack_-38+20]
					if ((nint)0 < (nint)3)
					{
						continue;
					}
					if (text3 != null)
					{
						if (text3._stringLength == 0 || _0024MpQrlz(text2, text3))
						{
							text3 = text2;
						}
						continue;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
				}
				NullReferenceException ex2 = new NullReferenceException();
				text = null;
				enumerator2 = enumerator3;
				obj3 = 0;
				text4 = text2;
				enumerator4 = enumerator3;
				ex3 = (NullReferenceException)(&enumerator2);
				num = unchecked((nint)null);
				goto IL_01b3;
			}
			// not recovered: Method not found @27AFA94
			text = null;
			enumerator2 = enumerator3;
			obj3 = 0;
			text4 = text2;
			enumerator4 = enumerator3;
			ex3 = (NullReferenceException)(&enumerator2);
			num = unchecked((nint)null);
			ex4 = (NullReferenceException)(&enumerator2);
			goto IL_0136;
		}
		goto IL_01b3;
		IL_0136:
		bool flag2 = text == null;
		object obj4 = !flag2;
		if (obj4 == null)
		{
			return text3;
		}
		goto IL_01c1;
		IL_01c1:
		// not recovered: Method not found @186C100
		object obj5;
		OutOfMemoryException ex5;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			text = (string)1;
			obj5 = obj3;
		}
		else
		{
			bool flag3 = num != 1;
			OutOfMemoryException ex6 = default;
			ex5 = ex6;
			if (flag3)
			{
				goto IL_0321;
			}
			// not recovered: Method not found @3AE3D70
			object obj6 = default;
			obj5 = obj6;
			// not recovered: Method not found @3AE3D80
			obj3 = obj6;
		}
		// not recovered: Method not found @27AFA94
		bool flag4 = obj5 == null;
		num = unchecked((nint)null);
		ex4 = ex3;
		if (flag4)
		{
			goto IL_0136;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		num = unchecked((nint)null);
		ex5 = ex7;
		goto IL_0321;
		IL_0321:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		string result = default;
		return result;
		IL_01b3:
		ex4 = new NullReferenceException();
		goto IL_01c1;
	}

	[Token(Token = "0x6000826")]
	[Address(RVA = "0x1B02028", Offset = "0x1AFE028", Length = "0xA0")]
	private static string _0024NMeeVw(LobbyDetails _1)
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

	[Token(Token = "0x6000827")]
	[Address(RVA = "0x1B01F14", Offset = "0x1AFDF14", Length = "0x114")]
	public static bool _0024MpQrlz(string _1, string _2)
	{
		if (_1 != null)
		{
			string[] array = _1.Split('.');
			if (_2 != null)
			{
				string[] array2 = _2.Split('.');
				if (array != null && array2 != null)
				{
					object obj = array2.Length;
					object obj2 = array.Length - array2.Length;
					bool flag = (nint)obj2 < 0;
					bool flag2 = obj2 == null;
					object obj3 = array.Length ^ array2.Length;
					object obj4 = array.Length ^ obj2;
					object obj5 = obj3 & obj4;
					bool flag3 = (nint)obj5 < 0;
					bool flag4 = flag == flag3;
					object obj6 = !flag2;
					object obj7 = flag4 & obj6;
					object obj8 = ~obj7;
					object obj9 = ((obj8 != null) ? ((object)array2.Length) : ((object)array.Length));
					if ((nint)obj9 < 1)
					{
						goto IL_03bb;
					}
					object obj10 = array.Length & 0xFFFFFFFFL;
					object obj11 = array + 32;
					object obj12 = array2 + 32;
					object obj13 = 0;
					string[] array3 = array2;
					int result = default;
					while (true)
					{
						bool flag5 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10);
						bool flag6 = (byte)(int)array3 != 0;
						if (!flag5)
						{
							bool flag7 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10);
							object obj14 = !flag7;
							if (obj14 != null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v29 @ X22_v5+v31 @ X21_v6*8]
							flag6 = int.TryParse((string)0, out result);
							obj = array2.Length;
						}
						bool flag8 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
						int result2 = 0;
						array3 = (string[])flag6;
						if (!flag8)
						{
							bool flag9 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
							object obj15 = !flag9;
							if (obj15 != null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v27 @ X23_v5+v31 @ X21_v6*8]
							bool flag10 = int.TryParse((string)0, out result2);
							array3 = (string[])flag10;
						}
						object obj16 = result - 0;
						bool flag11 = (nint)obj16 < 0;
						bool flag12 = obj16 == null;
						int num = result ^ 0;
						int num2 = result ^ obj16;
						int num3 = num & num2;
						bool flag13 = num3 < 0;
						if (result == 0)
						{
							obj = array2.Length;
							obj13++;
							object obj17 = array.Length - array2.Length;
							bool flag14 = (nint)obj17 < 0;
							bool flag15 = obj17 == null;
							object obj18 = array.Length ^ array2.Length;
							object obj19 = array.Length ^ obj17;
							object obj20 = obj18 & obj19;
							bool flag16 = (nint)obj20 < 0;
							bool flag17 = flag14 == flag16;
							object obj21 = !flag15;
							object obj22 = flag17 & obj21;
							object obj23 = ~obj22;
							object obj24 = ((obj23 != null) ? ((object)array2.Length) : ((object)array.Length));
							obj10 = array.Length & 0xFFFFFFFFL;
							if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj24))
							{
								continue;
							}
							goto IL_03bb;
						}
						bool flag18 = flag11 == flag13;
						object obj25 = !flag12;
						return (byte)((flag18 & obj25) ? 1 : 0) != 0;
					}
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
				}
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		return (byte)(int)ex2 != 0;
		IL_03bb:
		return false;
	}

	[Token(Token = "0x6000828")]
	[Address(RVA = "0x1AFF1FC", Offset = "0x1AFB1FC", Length = "0x1B0")]
	private unsafe string _0024IGntYT(LobbyDetails _1, string _2)
	{
		string text = default;
		Utf8String utf8String = text;
		// not recovered: Method not found @1833880
		bool flag = (object)_1 == null;
		AttributeDataValue attributeDataValue = (AttributeDataValue)0;
		Utf8String utf8String2 = utf8String;
		if (flag)
		{
			goto IL_0193;
		}
		LobbyDetailsCopyAttributeByKeyOptions options = default;
		Result result = _1.CopyAttributeByKey(ref options, out var outAttribute);
		bool flag2 = result == Result.Success;
		object obj = !flag2;
		attributeDataValue = (AttributeDataValue)0;
		text = (string)(&outAttribute);
		utf8String2 = (Utf8String)(&options);
		string text2 = null;
		if (obj != null)
		{
			goto IL_01e4;
		}
		Utf8String utf8String3;
		if ((Epic.OnlineServices.Lobby.Attribute)outAttribute != (Epic.OnlineServices.Lobby.Attribute)(object)0)
		{
			object obj2 = (nint)(&outAttribute) | (nint)9;
			// not recovered: Method not found @3AE3D60
			object obj3 = default;
			if (obj3 != null)
			{
				AttributeDataValue attributeDataValue2 = default;
				Utf8String asUtf = attributeDataValue2.AsUtf8;
				AttributeDataValue attributeDataValue3 = default;
				attributeDataValue = attributeDataValue3;
				utf8String3 = asUtf;
				goto IL_0220;
			}
		}
		attributeDataValue = (AttributeDataValue)0;
		utf8String3 = null;
		goto IL_0220;
		IL_01d0:
		// not recovered: Method not found @3AE3E30
		string result2 = default;
		return result2;
		IL_0220:
		bool flag3 = utf8String3 != null;
		bool flag4 = !flag3;
		text = null;
		utf8String2 = null;
		text2 = null;
		nint num;
		NullReferenceException ex;
		if (!flag4)
		{
			bool flag5 = (object)utf8String3 == null;
			num = unchecked((nint)null);
			text = null;
			utf8String2 = null;
			ex = null;
			if (flag5)
			{
				goto IL_0193;
			}
			nint num2 = (nint)utf8String3;
			// not recovered: Unmanaged memory load: [v208 @ X8_v15 (Il2CppClass<Epic.OnlineServices.Utf8String>)+168]
			utf8String2 = (Utf8String)0;
			// not recovered: Indirect call: [v208 @ X8_v15 (Il2CppClass<Epic.OnlineServices.Utf8String>)+160] (should have been resolved before IL gen)
			text = null;
		}
		goto IL_01e4;
		IL_0193:
		// not recovered: Unmanaged memory load: [v15 @ SYSREG+28]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [v15 @ SYSREG+28]
		if (num3 == 0)
		{
			ex = new NullReferenceException();
		}
		goto IL_01d0;
		IL_01e4:
		// not recovered: Unmanaged memory load: [v15 @ SYSREG+28]
		nint num4 = 0;
		// not recovered: Unmanaged memory load: [v15 @ SYSREG+28]
		bool flag6 = num4 != 0;
		num = unchecked((nint)null);
		ex = (NullReferenceException)(object)text2;
		if (!flag6)
		{
			return text2;
		}
		goto IL_01d0;
	}

	[Token(Token = "0x6000829")]
	[Address(RVA = "0x1B01AC0", Offset = "0x1AFDAC0", Length = "0x1CC")]
	private unsafe string _0024PWnMLr(LobbyDetails _1)
	{
		// not recovered: Unmanaged memory load: [3CDB0D0]
		object obj = 0;
		Utf8String utf8String = (string)obj;
		// not recovered: Method not found @1833880
		bool flag = (object)_1 == null;
		AttributeDataValue attributeDataValue = (AttributeDataValue)0;
		Utf8String utf8String2 = utf8String;
		if (flag)
		{
			goto IL_01aa;
		}
		// not recovered: Unmanaged memory load: [3CDB410]
		object obj2 = 0;
		LobbyDetailsCopyAttributeByKeyOptions options = default;
		Result result = _1.CopyAttributeByKey(ref options, out var outAttribute);
		bool flag2 = result == Result.Success;
		object obj3 = !flag2;
		attributeDataValue = (AttributeDataValue)0;
		nint num = (nint)(&outAttribute);
		utf8String2 = (Utf8String)(&options);
		if (obj3 != null)
		{
			goto IL_0198;
		}
		Utf8String utf8String3;
		if ((Epic.OnlineServices.Lobby.Attribute)outAttribute != (Epic.OnlineServices.Lobby.Attribute)(object)0)
		{
			object obj4 = (nint)(&outAttribute) | (nint)9;
			// not recovered: Method not found @3AE3D60
			object obj5 = default;
			if (obj5 != null)
			{
				AttributeDataValue attributeDataValue2 = default;
				Utf8String asUtf = attributeDataValue2.AsUtf8;
				AttributeDataValue attributeDataValue3 = default;
				attributeDataValue = attributeDataValue3;
				utf8String3 = asUtf;
				goto IL_0213;
			}
		}
		attributeDataValue = (AttributeDataValue)0;
		utf8String3 = null;
		goto IL_0213;
		IL_0213:
		bool flag3 = utf8String3 != null;
		bool flag4 = !flag3;
		num = unchecked((nint)null);
		utf8String2 = null;
		if (flag4)
		{
			goto IL_0198;
		}
		bool flag5 = (object)utf8String3 == null;
		object obj6 = 0;
		num = unchecked((nint)null);
		utf8String2 = null;
		if (flag5)
		{
			goto IL_01aa;
		}
		nint num2 = (nint)utf8String3;
		// not recovered: Unmanaged memory load: [v252 @ X8_v14 (Il2CppClass<Epic.OnlineServices.Utf8String>)+168]
		utf8String2 = (Utf8String)0;
		// not recovered: Indirect call: [v252 @ X8_v14 (Il2CppClass<Epic.OnlineServices.Utf8String>)+160] (should have been resolved before IL gen)
		num = unchecked((nint)null);
		goto IL_0248;
		IL_0198:
		string text = (string)obj2;
		goto IL_0248;
		IL_01aa:
		// not recovered: Unmanaged memory load: [v13 @ SYSREG+28]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [v13 @ SYSREG+28]
		bool flag6 = num3 != 0;
		NullReferenceException ex = (NullReferenceException)flag3;
		if (!flag6)
		{
			ex = new NullReferenceException();
		}
		goto IL_01ef;
		IL_0248:
		// not recovered: Unmanaged memory load: [v13 @ SYSREG+28]
		nint num4 = 0;
		// not recovered: Unmanaged memory load: [v13 @ SYSREG+28]
		bool flag7 = num4 != 0;
		obj6 = 0;
		ex = (NullReferenceException)(object)text;
		if (!flag7)
		{
			return text;
		}
		goto IL_01ef;
		IL_01ef:
		// not recovered: Method not found @3AE3E30
		string result2 = default;
		return result2;
	}

	[Token(Token = "0x600082A")]
	[Address(RVA = "0x1B020C8", Offset = "0x1AFE0C8", Length = "0xE8")]
	private string _0024UVaRuM()
	{
		// not recovered: Unmanaged memory load: [3CD5F70]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		char[] array = default;
		if (array != null)
		{
			if (array.Length < 1)
			{
				goto IL_0102;
			}
			object obj2 = array + 32;
			// not recovered: Unmanaged memory load: [3CDB428]
			object obj3 = 0;
			object obj4 = 0;
			while (true)
			{
				object obj5 = obj3;
				if (obj3 == null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v102 @ X8_v8+10]
				int index = UnityEngine.Random.Range(0, 0);
				if (obj3 == null)
				{
					break;
				}
				char c = ((string)obj3)[index];
				bool flag = (nint)obj4 < array.Length;
				object obj6 = !flag;
				if (obj6 == null)
				{
					obj4++;
					if ((nint)obj4 < array.Length)
					{
						continue;
					}
					goto IL_0102;
				}
				goto IL_0123;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0123;
		IL_0102:
		return ((string)null).CreateString(array);
		IL_0123:
		return (string)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x600082B")]
	[Address(RVA = "0x1B021B0", Offset = "0x1AFE1B0", Length = "0x30C")]
	public RoomManager()
	{
		// not recovered: Unmanaged memory load: [3CDB370]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDAB60]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD99D0]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD51A0]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CD6328]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CDB430]
		object obj7 = 0;
		object obj8 = this + 32;
		obj8 = obj;
		// not recovered: Method not found @1833880
		refreshInterval = 2f;
		joinVolume = 0.8f;
		// not recovered: Unmanaged memory load: [A1CA18]
		maxPlayers = 0u;
		object obj9 = this + 72;
		obj9 = obj2;
		// not recovered: Method not found @1833880
		object obj10 = this + 80;
		obj10 = obj3;
		// not recovered: Method not found @1833880
		object obj11 = this + 96;
		obj11 = obj4;
		// not recovered: Method not found @1833880
		codeTries = 3;
		// not recovered: Unmanaged memory load: [A1F810]
		busyTimeout = 0f;
		object obj12 = this + 136;
		obj12 = obj3;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [A1C600]
		emptyRoomTime = 0f;
		Dictionary<System.__Canon, float> dictionary = new Dictionary<System.__Canon, float>();
		object obj13 = this + 232;
		obj13 = dictionary;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, int> dictionary2 = new Dictionary<System.__Canon, int>();
		object obj14 = this + 240;
		obj14 = dictionary2;
		// not recovered: Method not found @1833880
		List<KeyValuePair<System.__Canon, float>> list = new List<KeyValuePair<System.__Canon, float>>();
		object obj15 = this + 296;
		_0024zZyQmL = (List<KeyValuePair<string, float>>)(object)list;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD7DD0]
		object obj16 = 0;
		HashSet<System.__Canon> hashSet = new HashSet<System.__Canon>();
		object obj17 = this + 304;
		_0024bStCri = (HashSet<string>)(object)hashSet;
		// not recovered: Method not found @1833880
		object obj18 = this + 336;
		_0024TYOrEK = (string)obj3;
		// not recovered: Method not found @1833880
		object obj19 = this + 372;
		object obj20 = this + 432;
		obj19 = 12884901894L;
		gatherEvery = 16f;
		// not recovered: Unmanaged memory load: [A1FDB0]
		spareSlots = 0;
		// not recovered: Unmanaged memory load: [A1D090]
		gatherAfter = 0f;
		codeRoomTime = 150f;
		_0024zIdTaq = (string)obj3;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CDB448]
		object obj21 = 0;
		List<System.__Canon> servers = new List<System.__Canon>();
		object obj22 = this + 440;
		Servers = (List<_0024MSbhlf>)(object)servers;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
