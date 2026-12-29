using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using Epic.OnlineServices;
using Epic.OnlineServices.Connect;
using Oculus.Platform;
using Oculus.Platform.Models;
using PlayEveryWare.EpicOnlineServices;
using UnityEngine;
using UnityEngine.Networking;

[Token(Token = "0x2000062")]
public class _0024SQNFQT : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000063")]
	private class Begun
	{
		[Token(Token = "0x4000420")]
		[FieldOffset(Offset = "0x10")]
		public bool ok;

		[Token(Token = "0x4000421")]
		[FieldOffset(Offset = "0x18")]
		public string code;

		[Token(Token = "0x4000422")]
		[FieldOffset(Offset = "0x20")]
		public bool meta;

		[Token(Token = "0x4000423")]
		[FieldOffset(Offset = "0x21")]
		public bool proof;

		[Token(Token = "0x4000424")]
		[FieldOffset(Offset = "0x22")]
		public bool need_pass;

		[Token(Token = "0x60002E8")]
		[Address(RVA = "0x1A8BDCC", Offset = "0x1A87DCC", Length = "0x8")]
		public Begun()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000064")]
	private class Sent
	{
		[Token(Token = "0x4000425")]
		[FieldOffset(Offset = "0x10")]
		public string code;

		[Token(Token = "0x4000426")]
		[FieldOffset(Offset = "0x18")]
		public string meta;

		[Token(Token = "0x4000427")]
		[FieldOffset(Offset = "0x20")]
		public string version;

		[Token(Token = "0x4000428")]
		[FieldOffset(Offset = "0x28")]
		public string name;

		[Token(Token = "0x4000429")]
		[FieldOffset(Offset = "0x30")]
		public string headset;

		[Token(Token = "0x400042A")]
		[FieldOffset(Offset = "0x38")]
		public int kit;

		[Token(Token = "0x400042B")]
		[FieldOffset(Offset = "0x40")]
		public string found;

		[Token(Token = "0x400042C")]
		[FieldOffset(Offset = "0x48")]
		public string signs;

		[Token(Token = "0x400042D")]
		[FieldOffset(Offset = "0x50")]
		public string stamp;

		[Token(Token = "0x400042E")]
		[FieldOffset(Offset = "0x58")]
		public string badge;

		[Token(Token = "0x400042F")]
		[FieldOffset(Offset = "0x60")]
		public long listed;

		[Token(Token = "0x4000430")]
		[FieldOffset(Offset = "0x68")]
		public string[] proof;

		[Token(Token = "0x4000431")]
		[FieldOffset(Offset = "0x70")]
		public string proof_why;

		[Token(Token = "0x60002E9")]
		[Address(RVA = "0x1A8BDD4", Offset = "0x1A87DD4", Length = "0x8")]
		public Sent()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000065")]
	private class Got
	{
		[Token(Token = "0x4000432")]
		[FieldOffset(Offset = "0x10")]
		public bool ok;

		[Token(Token = "0x4000433")]
		[FieldOffset(Offset = "0x11")]
		public bool let_in;

		[Token(Token = "0x4000434")]
		[FieldOffset(Offset = "0x18")]
		public string why;

		[Token(Token = "0x4000435")]
		[FieldOffset(Offset = "0x20")]
		public string reason;

		[Token(Token = "0x4000436")]
		[FieldOffset(Offset = "0x28")]
		public string[] @out;

		[Token(Token = "0x4000437")]
		[FieldOffset(Offset = "0x30")]
		public string pass;

		[Token(Token = "0x4000438")]
		[FieldOffset(Offset = "0x38")]
		public string kind;

		[Token(Token = "0x4000439")]
		[FieldOffset(Offset = "0x40")]
		public long until;

		[Token(Token = "0x400043A")]
		[FieldOffset(Offset = "0x48")]
		public long now;

		[Token(Token = "0x400043B")]
		[FieldOffset(Offset = "0x50")]
		public int role;

		[Token(Token = "0x400043C")]
		[FieldOffset(Offset = "0x58")]
		public long role_at;

		[Token(Token = "0x400043D")]
		[FieldOffset(Offset = "0x60")]
		public long role_until;

		[Token(Token = "0x400043E")]
		[FieldOffset(Offset = "0x68")]
		public string role_sign;

		[Token(Token = "0x400043F")]
		[FieldOffset(Offset = "0x70")]
		public string[] crew;

		[Token(Token = "0x4000440")]
		[FieldOffset(Offset = "0x78")]
		public string[] orders;

		[Token(Token = "0x4000441")]
		[FieldOffset(Offset = "0x80")]
		public bool orders_full;

		[Token(Token = "0x4000442")]
		[FieldOffset(Offset = "0x88")]
		public string list;

		[Token(Token = "0x4000443")]
		[FieldOffset(Offset = "0x90")]
		public bool direct;

		[Token(Token = "0x4000444")]
		[FieldOffset(Offset = "0x91")]
		public bool strict;

		[Token(Token = "0x60002EA")]
		[Address(RVA = "0x1A8BDDC", Offset = "0x1A87DDC", Length = "0x8")]
		public Got()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000066")]
	private class Asked
	{
		[Token(Token = "0x4000445")]
		[FieldOffset(Offset = "0x10")]
		public string text;

		[Token(Token = "0x4000446")]
		[FieldOffset(Offset = "0x18")]
		public string badge;

		[Token(Token = "0x60002EB")]
		[Address(RVA = "0x1A8BDE4", Offset = "0x1A87DE4", Length = "0x8")]
		public Asked()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000067")]
	private class Spotted
	{
		[Token(Token = "0x4000447")]
		[FieldOffset(Offset = "0x10")]
		public bool ok;

		[Token(Token = "0x4000448")]
		[FieldOffset(Offset = "0x18")]
		public _0024YOiDJv.Seat[] players;

		[Token(Token = "0x60002EC")]
		[Address(RVA = "0x1A8BDEC", Offset = "0x1A87DEC", Length = "0x8")]
		public Spotted()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000068")]
	private class Told
	{
		[Token(Token = "0x4000449")]
		[FieldOffset(Offset = "0x10")]
		public bool ok;

		[Token(Token = "0x400044A")]
		[FieldOffset(Offset = "0x14")]
		public int every;

		[Token(Token = "0x400044B")]
		[FieldOffset(Offset = "0x18")]
		public string[] asked;

		[Token(Token = "0x400044C")]
		[FieldOffset(Offset = "0x20")]
		public string[] @out;

		[Token(Token = "0x400044D")]
		[FieldOffset(Offset = "0x28")]
		public string[] crew;

		[Token(Token = "0x400044E")]
		[FieldOffset(Offset = "0x30")]
		public string[] orders;

		[Token(Token = "0x400044F")]
		[FieldOffset(Offset = "0x38")]
		public string list;

		[Token(Token = "0x60002ED")]
		[Address(RVA = "0x1A8BDF4", Offset = "0x1A87DF4", Length = "0x8")]
		public Told()
		{
		}
	}

	[Token(Token = "0x2000069")]
	private class _0024sWrJcn
	{
		[Token(Token = "0x4000450")]
		[FieldOffset(Offset = "0x10")]
		public string _0024lZzPIg;

		[Token(Token = "0x4000451")]
		[FieldOffset(Offset = "0x18")]
		public string _0024SXnTcl;

		[Token(Token = "0x4000452")]
		[FieldOffset(Offset = "0x20")]
		public Badge _0024jbdOkt;

		[Token(Token = "0x4000453")]
		[FieldOffset(Offset = "0x28")]
		public Action<string> _0024ofZfsZ;

		[Token(Token = "0x60002EE")]
		[Address(RVA = "0x1A8B8E4", Offset = "0x1A878E4", Length = "0x8")]
		public _0024sWrJcn()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200006A")]
	private class Giving
	{
		[Token(Token = "0x4000454")]
		[FieldOffset(Offset = "0x10")]
		public string id;

		[Token(Token = "0x4000455")]
		[FieldOffset(Offset = "0x18")]
		public string name;

		[Token(Token = "0x4000456")]
		[FieldOffset(Offset = "0x20")]
		public int role;

		[Token(Token = "0x4000457")]
		[FieldOffset(Offset = "0x28")]
		public string badge;

		[Token(Token = "0x4000458")]
		[FieldOffset(Offset = "0x30")]
		public string seal;

		[Token(Token = "0x60002EF")]
		[Address(RVA = "0x1A8BDFC", Offset = "0x1A87DFC", Length = "0x8")]
		public Giving()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200006B")]
	private class Given
	{
		[Token(Token = "0x4000459")]
		[FieldOffset(Offset = "0x10")]
		public bool ok;

		[Token(Token = "0x400045A")]
		[FieldOffset(Offset = "0x18")]
		public string why;

		[Token(Token = "0x400045B")]
		[FieldOffset(Offset = "0x20")]
		public long now;

		[Token(Token = "0x400045C")]
		[FieldOffset(Offset = "0x28")]
		public long role_at;

		[Token(Token = "0x400045D")]
		[FieldOffset(Offset = "0x30")]
		public long role_until;

		[Token(Token = "0x400045E")]
		[FieldOffset(Offset = "0x38")]
		public string role_sign;

		[Token(Token = "0x60002F0")]
		[Address(RVA = "0x1A8BE04", Offset = "0x1A87E04", Length = "0x8")]
		public Given()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200006C")]
	private sealed class _0024wSffsS
	{
		[Token(Token = "0x400045F")]
		[FieldOffset(Offset = "0x10")]
		public string _0024TBryfP;

		[Token(Token = "0x4000460")]
		[FieldOffset(Offset = "0x18")]
		public string _0024cLVDJx;

		[Token(Token = "0x60002F1")]
		[Address(RVA = "0x1A8BE0C", Offset = "0x1A87E0C", Length = "0x8")]
		public _0024wSffsS()
		{
		}

		[Token(Token = "0x60002F2")]
		[Address(RVA = "0x1A8BE14", Offset = "0x1A87E14", Length = "0xEC")]
		internal void _0024EPwTJp(Message<PlatformInitialize> _1)
		{
			if (_1.IsError)
			{
				string text = _0024heeIMv._0024GSIWlx(179);
				nint num = (nint)_1;
				// not recovered: Indirect call: [v83 @ X8_v6 (Il2CppClass<Oculus.Platform.Message`1<Oculus.Platform.Models.PlatformInitialize>>)+520] (should have been resolved before IL gen)
				Error _2 = default;
				string text2 = _0024kfYswv(_2);
				string text3 = text + text2;
				object obj = this + 16;
				obj = text3;
				// not recovered: Method not found @1833880
			}
		}

		[Token(Token = "0x60002F3")]
		[Address(RVA = "0x1A8BF00", Offset = "0x1A87F00", Length = "0xEC")]
		internal void _0024zRtdKq(Message<string> _1)
		{
			if (_1.IsError)
			{
				string text = _0024heeIMv._0024GSIWlx(180);
				nint num = (nint)_1;
				// not recovered: Indirect call: [v95 @ X8_v7 (Il2CppClass<Oculus.Platform.Message`1<System.String>>)+520] (should have been resolved before IL gen)
				Error _2 = default;
				string text2 = _0024kfYswv(_2);
				string text3 = text + text2;
				object obj = this + 16;
				obj = text3;
				string text4 = text3;
			}
			else
			{
				string text4 = _1.Data;
				object obj = this + 24;
				obj = _1.Data;
			}
			// not recovered: Method not found @1833880
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200006D")]
	private sealed class _0024nCriwp : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000461")]
		[FieldOffset(Offset = "0x10")]
		private int _0024LSJSZl;

		[Token(Token = "0x4000462")]
		[FieldOffset(Offset = "0x18")]
		private object _0024IMDIFZ;

		[Token(Token = "0x4000463")]
		[FieldOffset(Offset = "0x20")]
		public _0024SQNFQT _0024fGpmMY;

		[Token(Token = "0x4000464")]
		[FieldOffset(Offset = "0x28")]
		public string _0024jNRcix;

		[Token(Token = "0x4000465")]
		[FieldOffset(Offset = "0x30")]
		public string _0024DvNfXr;

		[Token(Token = "0x4000466")]
		[FieldOffset(Offset = "0x38")]
		private Begun _0024kAalJb;

		[Token(Token = "0x4000467")]
		[FieldOffset(Offset = "0x40")]
		private float _0024ViTbTy;

		[Token(Token = "0x4000468")]
		[FieldOffset(Offset = "0x48")]
		private string _0024XuuaCD;

		[Token(Token = "0x4000469")]
		[FieldOffset(Offset = "0x50")]
		private string _0024gfPIEI;

		[Token(Token = "0x17000060")]
		private object _0024ZMneaX
		{
			[DebuggerHidden]
			[Token(Token = "0x60002F7")]
			[Address(RVA = "0x1A8CFFC", Offset = "0x1A88FFC", Length = "0x8")]
			get
			{
				return _0024IMDIFZ;
			}
		}

		[Token(Token = "0x17000061")]
		private object _0024TuhcKq
		{
			[DebuggerHidden]
			[Token(Token = "0x60002F9")]
			[Address(RVA = "0x1A8D03C", Offset = "0x1A8903C", Length = "0x8")]
			get
			{
				return _0024IMDIFZ;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x60002F4")]
		[Address(RVA = "0x1A8B914", Offset = "0x1A87914", Length = "0x28")]
		public _0024nCriwp(int _1)
		{
			_0024LSJSZl = _1;
		}

		[DebuggerHidden]
		[Token(Token = "0x60002F5")]
		[Address(RVA = "0x1A8BFEC", Offset = "0x1A87FEC", Length = "0x4")]
		private void _0024lcTiQA()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $lcTiQA
			this._0024lcTiQA();
		}

		[Token(Token = "0x60002F6")]
		[Address(RVA = "0x1A8BFF0", Offset = "0x1A87FF0", Length = "0xC7C")]
		private unsafe bool MoveNext()
		{
			_0024SQNFQT obj = _0024fGpmMY;
			object obj4;
			bool result;
			object obj5;
			object obj7 = default;
			if (_0024LSJSZl > 1)
			{
				object obj2 = _0024LSJSZl - 2;
				bool flag = (nint)obj2 < 2;
				object obj3 = !flag;
				if (obj3 == null)
				{
					_0024LSJSZl = -1;
					obj4 = 1;
					goto IL_0e4b;
				}
				bool flag2 = _0024LSJSZl != 4;
				result = false;
				if (!flag2)
				{
					_0024LSJSZl = -1;
					if ((object)_0024fGpmMY != null)
					{
						// not recovered: Unmanaged memory load: [3CD8258]
						obj5 = 0;
						// not recovered: Unmanaged memory load: [3CD9360]
						object obj6 = 0;
						// not recovered: Method not found @1DA7E14
						if (obj7 != null)
						{
							// not recovered: Unmanaged memory load: [v454 @ X0_v201+10]
							if ((nint)0 != 0)
							{
								goto IL_0cfc;
							}
							// not recovered: Unmanaged memory load: [3F8F011]
							bool flag3 = (nint)0 == 0;
							object obj8 = !flag3;
							if (obj8 == null)
							{
								// not recovered: Unmanaged memory load: [3F8F018]
								if (!string.IsNullOrEmpty((string)0))
								{
									goto IL_0cfc;
								}
							}
						}
						goto IL_0b97;
					}
					goto IL_0c0d;
				}
			}
			else if (_0024LSJSZl != 0)
			{
				bool flag4 = _0024LSJSZl != 1;
				result = false;
				if (!flag4)
				{
					_0024LSJSZl = -1;
					if ((object)_0024fGpmMY != null)
					{
						// not recovered: Unmanaged memory load: [3CD8258]
						object obj9 = 0;
						// not recovered: Unmanaged memory load: [3CD9358]
						object obj10 = 0;
						// not recovered: Method not found @1DA7E14
						object obj11 = this + 56;
						object obj12 = default;
						obj11 = obj12;
						// not recovered: Method not found @1833880
						object obj13 = obj11;
						if (obj11 != null)
						{
							// not recovered: Unmanaged memory load: [v549 @ X8_v73+10]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [v549 @ X8_v73+18]
								bool flag5 = string.IsNullOrEmpty((string)0);
								bool flag6 = !flag5;
								object obj14 = !flag6;
								if (obj14 == null)
								{
									string key = _0024heeIMv._0024GSIWlx(172);
									int num = PlayerPrefs.GetInt(key);
									object obj15 = obj11;
									if (obj11 != null)
									{
										object obj16 = num - 1;
										bool flag7 = obj16 == null;
										// not recovered: Unmanaged memory load: [v358 @ X8_v77+22]
										if ((nint)0 != (flag7 ? 1 : 0))
										{
											string key2 = _0024heeIMv._0024GSIWlx(172);
											object obj17 = obj11;
											if (obj11 == null)
											{
												goto IL_0c0d;
											}
											// not recovered: Unmanaged memory load: [v359 @ X8_v88+22]
											PlayerPrefs.SetInt(key2, 0);
											object obj18 = 0;
										}
										object obj19 = obj9;
										// not recovered: Unmanaged memory load: [v802 @ X8_v80+98]
										object obj20 = 0;
										int num14 = 0;
										// not recovered: Unmanaged memory load: [v802 @ X8_v80+98]
										object obj21 = (nint)0 + (nint)8;
										// not recovered: Method not found @1833880
										_0024VSupdm._0024lGmtha();
										object obj22 = obj11;
										if (obj11 != null)
										{
											// not recovered: Unmanaged memory load: [v360 @ X8_v85+21]
											if ((nint)0 != 0)
											{
												// not recovered: Unmanaged memory load: [v360 @ X8_v85+18]
												_0024VSupdm._0024KghFEc((string)0);
											}
											float realtimeSinceStartup = Time.realtimeSinceStartup;
											Begun begun = _0024kAalJb;
											_0024ViTbTy = realtimeSinceStartup;
											if (_0024kAalJb != null)
											{
												if (~(begun.meta ? 1u : 0u) == 0)
												{
													IEnumerator enumerator = ((_0024SQNFQT)null)._0024sHEBWy(begun.code);
													object obj23 = this + 24;
													obj23 = enumerator;
													// not recovered: Method not found @1833880
													object obj24 = 2;
													goto IL_0c47;
												}
												obj4 = 0;
												goto IL_0e4b;
											}
										}
									}
									goto IL_0c0d;
								}
							}
						}
						goto IL_0b97;
					}
					goto IL_0c0d;
				}
			}
			else
			{
				_0024LSJSZl = -1;
				if ((object)_0024fGpmMY == null)
				{
					goto IL_0c0d;
				}
				// not recovered: Unmanaged memory load: [3CD8258]
				object obj25 = 0;
				obj._0024qArujc = true;
				object obj26 = obj25;
				// not recovered: Unmanaged memory load: [v497 @ X0_v147+98]
				object obj27 = 0;
				int num15 = 0;
				// not recovered: Unmanaged memory load: [v497 @ X0_v147+98]
				object obj28 = (nint)0 + (nint)80;
				// not recovered: Method not found @1833880
				string _ = _0024heeIMv._0024GSIWlx(181);
				string _2 = _0024heeIMv._0024GSIWlx(21);
				IEnumerator enumerator2 = _0024fGpmMY._0024tpvgvN(_, _2, _0024jNRcix);
				object obj29 = this + 24;
				obj29 = enumerator2;
				// not recovered: Method not found @1833880
				int num16 = 1;
				result = true;
			}
			goto IL_0c5a;
			IL_0e4b:
			if (_0024VSupdm._0024ZMneaX)
			{
				float realtimeSinceStartup2 = Time.realtimeSinceStartup;
				float realtimeSinceStartup = realtimeSinceStartup2 - _0024ViTbTy;
				if ((double)realtimeSinceStartup < 12.0)
				{
					object obj23 = this + 24;
					obj23 = 0;
					// not recovered: Method not found @1833880
					object obj24 = 3;
					goto IL_0c47;
				}
			}
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj30 = 0;
			if (obj4 != null)
			{
			}
			object obj31 = obj30;
			// not recovered: Unmanaged memory load: [v602 @ X0_v10+98]
			object obj32 = 0;
			object obj33 = this + 72;
			// not recovered: Unmanaged memory load: [v604 @ X8_v9+50]
			obj33 = 0;
			// not recovered: Method not found @1833880
			ulong num2 = _0024uJNaVh._0024rBVOZE;
			// not recovered: Unmanaged memory load: [3CD6E20]
			object obj34 = 0;
			object obj35 = obj34;
			// not recovered: Unmanaged memory load: [v764 @ X0_v21+98]
			object obj36 = 0;
			object obj37 = this + 80;
			// not recovered: Unmanaged memory load: [v766 @ X8_v17+80]
			obj37 = 0;
			// not recovered: Method not found @1833880
			if (obj4 != null)
			{
			}
			string _3 = _0024heeIMv._0024GSIWlx(183);
			// not recovered: Unmanaged memory load: [3CD9350]
			object obj38 = 0;
			object obj39 = new object();
			Begun begun2 = _0024kAalJb;
			if (_0024kAalJb != null && obj39 != null)
			{
				object obj40 = obj39 + 16;
				obj40 = begun2.code;
				// not recovered: Method not found @1833880
				object obj41 = obj30;
				// not recovered: Unmanaged memory load: [v890 @ X8_v23+98]
				object obj42 = 0;
				// not recovered: Unmanaged memory load: [3CD4A78]
				object obj43 = 0;
				// not recovered: Unmanaged memory load: [v893 @ X8_v24+8]
				object obj44;
				if ((nint)0 == 0)
				{
					obj44 = obj43;
				}
				else
				{
					// not recovered: Unmanaged memory load: [v893 @ X8_v24+8]
					obj44 = 0;
				}
				object obj45 = obj39 + 24;
				obj45 = obj44;
				// not recovered: Method not found @1833880
				string text = RoomManager._0024nlBMfZ;
				object obj46 = obj39 + 32;
				obj46 = text;
				// not recovered: Method not found @1833880
				object obj47 = obj39 + 40;
				obj47 = _0024DvNfXr;
				// not recovered: Method not found @1833880
				string text4;
				if (num2 != 0)
				{
					string text2 = _0024heeIMv._0024GSIWlx(184);
					ulong num3 = default;
					string text3 = num3.ToString(text2);
					object obj18 = 0;
					text4 = text3;
				}
				else
				{
					text4 = (string)obj43;
				}
				object obj48 = obj39 + 48;
				obj48 = text4;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD7560]
				object obj49 = 0;
				object obj50 = obj49;
				// not recovered: Unmanaged memory load: [v1054 @ X0_v52+98]
				object obj51 = 0;
				// not recovered: Unmanaged memory load: [v1056 @ X8_v30+5C]
				int num17 = 0;
				string text5 = _0024rmOuMZ;
				object obj52 = obj39 + 64;
				obj52 = text5;
				// not recovered: Method not found @1833880
				string text6 = _0024AVkwZA._0024TuhcKq;
				object obj53 = obj39 + 72;
				obj53 = text6;
				// not recovered: Method not found @1833880
				Begun begun3 = _0024kAalJb;
				if (_0024kAalJb != null)
				{
					string text7 = _0024SABtZc._0024AZIlUn(begun3.code);
					object obj54 = obj39 + 80;
					obj54 = text7;
					// not recovered: Method not found @1833880
					string text8 = _0024bBlagq._0024RNniif;
					object obj55 = obj39 + 88;
					obj55 = text8;
					// not recovered: Method not found @1833880
					uint num4 = _0024asCRaI._0024yOjqiO;
					string[] array = _0024VSupdm._0024TuhcKq;
					object obj56 = obj39 + 104;
					obj56 = array;
					// not recovered: Method not found @1833880
					string text9 = _0024VSupdm._0024RNniif;
					object obj57 = obj39 + 112;
					obj57 = text9;
					// not recovered: Method not found @1833880
					string _4 = JsonUtility.ToJson(obj39);
					if ((object)_0024fGpmMY != null)
					{
						IEnumerator enumerator3 = _0024fGpmMY._0024tpvgvN(_3, _4, _0024jNRcix);
						object obj23 = this + 24;
						obj23 = enumerator3;
						// not recovered: Method not found @1833880
						object obj24 = 4;
						goto IL_0c47;
					}
				}
			}
			goto IL_0c0d;
			IL_0bec:
			result = false;
			goto IL_0c5a;
			IL_0c47:
			result = true;
			goto IL_0c5a;
			IL_0c0d:
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
			IL_0b97:
			string text10 = _0024heeIMv._0024GSIWlx(182);
			long num5 = _0024fGpmMY + 48;
			string text11 = ((long*)num5)->ToString();
			string _5 = text10 + text11;
			_0024fGpmMY._0024PeIsvq(_5);
			goto IL_0bec;
			IL_0cfc:
			object obj58 = obj5;
			// not recovered: Unmanaged memory load: [v649 @ X0_v207+98]
			object obj59 = 0;
			string text12 = _0024XuuaCD;
			// not recovered: Unmanaged memory load: [v649 @ X0_v207+98]
			object obj60 = (nint)0 + (nint)80;
			// not recovered: Method not found @1833880
			object obj61 = obj5;
			// not recovered: Unmanaged memory load: [v820 @ X0_v214+98]
			object obj62 = 0;
			object obj63 = obj7 + 24;
			int num18 = 1;
			// not recovered: Unmanaged memory load: [v820 @ X0_v214+98]
			object obj64 = 0;
			int num19 = 0;
			// not recovered: Unmanaged memory load: [v454 @ X0_v201+10]
			if ((nint)0 == 0)
			{
				object obj65 = obj63;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4A78]
				object obj65 = 0;
			}
			// not recovered: Unmanaged memory load: [v820 @ X0_v214+98]
			object obj66 = 0;
			// not recovered: Unmanaged memory load: [v820 @ X0_v214+98]
			object obj67 = (nint)0 + (nint)72;
			// not recovered: Method not found @1833880
			object obj68 = obj5;
			// not recovered: Unmanaged memory load: [v837 @ X8_v111+98]
			object obj69 = 0;
			// not recovered: Unmanaged memory load: [v454 @ X0_v201+20]
			int num20 = 0;
			// not recovered: Unmanaged memory load: [v837 @ X8_v111+98]
			object obj70 = (nint)0 + (nint)16;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v454 @ X0_v201+28]
			_0024gBEMuS((string[])0);
			// not recovered: Unmanaged memory load: [v454 @ X0_v201+10]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v454 @ X0_v201+90]
				bool flag8 = (nint)0 == 0;
				bool _6 = !flag8;
				PlayerNetwork._0024qpRVuG = _6;
				object obj71 = obj5;
				// not recovered: Unmanaged memory load: [v930 @ X0_v244+98]
				object obj72 = 0;
				// not recovered: Unmanaged memory load: [v454 @ X0_v201+91]
				int num21 = 0;
				// not recovered: Unmanaged memory load: [v454 @ X0_v201+48]
				_0024GLSFKg._0024uHYyJm(0L);
				// not recovered: Unmanaged memory load: [v454 @ X0_v201+70]
				_0024GLSFKg._0024NXlGFu((string[])0);
				// not recovered: Unmanaged memory load: [v454 @ X0_v201+88]
				_0024asCRaI._0024uObFVE((string)0);
				// not recovered: Unmanaged memory load: [v454 @ X0_v201+80]
				bool flag9 = (nint)0 == 0;
				bool _7 = !flag9;
				// not recovered: Unmanaged memory load: [v454 @ X0_v201+78]
				_0024fEzwKg._0024VsPeYO((string[])0, _7);
				string _8 = _0024gfPIEI;
				// not recovered: Unmanaged memory load: [v454 @ X0_v201+50]
				nint num6 = 0;
				// not recovered: Unmanaged memory load: [v454 @ X0_v201+58]
				nint num7 = 0;
				// not recovered: Unmanaged memory load: [v454 @ X0_v201+60]
				nint num8 = 0;
				// not recovered: Unmanaged memory load: [v454 @ X0_v201+68]
				_0024bBlagq._0024dRgsNs(_8, (int)num6, num7, num8, (string)0);
				long val = _0024GLSFKg._0024FDRPQk(_0024gfPIEI);
				// not recovered: Unmanaged memory load: [v454 @ X0_v201+58]
				long num9 = Math.Max(0L, val);
				obj._0024AZIlUn = num9;
				object obj73 = obj5;
				// not recovered: Unmanaged memory load: [v1103 @ X0_v265+98]
				object obj74 = 0;
				// not recovered: Unmanaged memory load: [v454 @ X0_v201+30]
				int num22 = 0;
				// not recovered: Unmanaged memory load: [v1103 @ X0_v265+98]
				object obj75 = (nint)0 + (nint)56;
				// not recovered: Method not found @1833880
				object obj76 = obj5;
				// not recovered: Unmanaged memory load: [v1132 @ X0_v270+98]
				object obj77 = 0;
				// not recovered: Unmanaged memory load: [v454 @ X0_v201+38]
				int num23 = 0;
				// not recovered: Unmanaged memory load: [v1132 @ X0_v270+98]
				object obj78 = (nint)0 + (nint)64;
				// not recovered: Method not found @1833880
				object obj79 = obj5;
				// not recovered: Unmanaged memory load: [v1163 @ X0_v275+98]
				object obj80 = 0;
				// not recovered: Unmanaged memory load: [v454 @ X0_v201+40]
				int num24 = 0;
				obj._0024pSLzKp = 0;
				float realtimeSinceStartup3 = Time.realtimeSinceStartup;
				// not recovered: Unmanaged memory load: [v454 @ X0_v201+40]
				nint num10 = 0;
				// not recovered: Unmanaged memory load: [v454 @ X0_v201+48]
				object obj81 = num10 - 0;
				double num11 = (double)obj81 * 0.75;
				bool flag10 = num11 < 1114636288.0;
				double num12 = 1114636288.0;
				if (!flag10)
				{
					// not recovered: Unmanaged memory load: [A1D984]
					bool flag11 = !(num11 > 0.0);
					num12 = num11;
					if (!flag11)
					{
						// not recovered: Unmanaged memory load: [A1D984]
						num12 = 0.0;
					}
				}
				float num13 = realtimeSinceStartup3 + (float)num12;
				obj._0024qArujc = false;
				obj._0024sIRjtq = num13;
				result = false;
				goto IL_0c5a;
			}
			object obj82 = obj5;
			// not recovered: Unmanaged memory load: [v903 @ X0_v222+98]
			object obj83 = 0;
			int num25 = 0;
			// not recovered: Unmanaged memory load: [v903 @ X0_v222+98]
			object obj84 = (nint)0 + (nint)56;
			// not recovered: Method not found @1833880
			object obj85 = obj5;
			// not recovered: Unmanaged memory load: [v957 @ X0_v227+98]
			object obj86 = 0;
			// not recovered: Unmanaged memory load: [v454 @ X0_v201+40]
			int num26 = 0;
			_0024fGpmMY._0024theTnG();
			goto IL_0bec;
			IL_0c5a:
			return result;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002F8")]
		[Address(RVA = "0x1A8D004", Offset = "0x1A89004", Length = "0x38")]
		private void _0024KvtHMK()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $KvtHMK
			this._0024KvtHMK();
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200006E")]
	private sealed class _0024HdtHwr : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400046A")]
		[FieldOffset(Offset = "0x10")]
		private int _0024xBkHoK;

		[Token(Token = "0x400046B")]
		[FieldOffset(Offset = "0x18")]
		private object _0024bIzplP;

		[Token(Token = "0x400046C")]
		[FieldOffset(Offset = "0x20")]
		private _0024wSffsS _0024GGLjSv;

		[Token(Token = "0x400046D")]
		[FieldOffset(Offset = "0x28")]
		public string _0024UGbRFg;

		[Token(Token = "0x400046E")]
		[FieldOffset(Offset = "0x30")]
		private float _0024wyQqwn;

		[Token(Token = "0x17000062")]
		private object _0024ZMneaX
		{
			[DebuggerHidden]
			[Token(Token = "0x60002FD")]
			[Address(RVA = "0x1A8D794", Offset = "0x1A89794", Length = "0x8")]
			get
			{
				return _0024bIzplP;
			}
		}

		[Token(Token = "0x17000063")]
		private object _0024TuhcKq
		{
			[DebuggerHidden]
			[Token(Token = "0x60002FF")]
			[Address(RVA = "0x1A8D7D4", Offset = "0x1A897D4", Length = "0x8")]
			get
			{
				return _0024bIzplP;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x60002FA")]
		[Address(RVA = "0x1A8BC54", Offset = "0x1A87C54", Length = "0x28")]
		public _0024HdtHwr(int _1)
		{
			_0024xBkHoK = _1;
		}

		[DebuggerHidden]
		[Token(Token = "0x60002FB")]
		[Address(RVA = "0x1A8D044", Offset = "0x1A89044", Length = "0x4")]
		private void _0024pGYUdG()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $pGYUdG
			this._0024pGYUdG();
		}

		[Token(Token = "0x60002FC")]
		[Address(RVA = "0x1A8D048", Offset = "0x1A89048", Length = "0x74C")]
		private bool MoveNext()
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj10;
			double num2 = default;
			float num = default;
			object obj5;
			object obj14;
			if (_0024xBkHoK != 2)
			{
				if (_0024xBkHoK != 1)
				{
					bool flag = _0024xBkHoK == 0;
					object obj2 = !flag;
					if (obj2 != null)
					{
						goto IL_0758;
					}
					// not recovered: Unmanaged memory load: [3CD93B8]
					object obj3 = 0;
					_0024xBkHoK = -1;
					object obj4 = new object();
					obj5 = this + 32;
					obj5 = obj4;
					// not recovered: Method not found @1833880
					float realtimeSinceStartup = Time.realtimeSinceStartup;
					num = realtimeSinceStartup + 20f;
					bool flag2 = obj5 == null;
					num2 = 20.0;
					nint num3 = (nint)obj4;
					if (flag2)
					{
						goto IL_0909;
					}
					object obj6 = obj5 + 16;
					obj6 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CD8FA0]
					object obj7 = 0;
					object obj8 = obj7;
					// not recovered: Unmanaged memory load: [v630 @ X0_v129+98]
					object obj9 = 0;
					if (obj9 != null)
					{
						obj10 = 0;
						num2 = 20.0;
						num3 = unchecked((nint)null);
						goto IL_0359;
					}
					string appId = _0024heeIMv._0024GSIWlx(185);
					Request<PlatformInitialize> request = Core.AsyncInitialize(appId);
					// not recovered: Unmanaged memory load: [3CD9388]
					object obj11 = 0;
					object obj12 = default;
					Message<System.__Canon>.Callback callback = new Message<System.__Canon>.Callback(obj5, (IntPtr)obj12);
					// not recovered: Unmanaged memory load: [3CD93A8]
					obj12 = 0;
					nint num4 = (nint)obj12;
					bool flag3 = request == null;
					object obj13 = 0;
					num2 = 20.0;
					obj14 = obj5;
					if (flag3)
					{
						goto IL_077c;
					}
					// not recovered: Unmanaged memory load: [3CD93A0]
					object obj15 = 0;
					num4 = (nint)obj15;
					Request<System.__Canon> request2 = ((Request<System.__Canon>)(object)request).OnComplete(callback);
					obj13 = 0;
					obj10 = 1;
					num2 = 20.0;
					num3 = (nint)callback;
					obj5 = null;
				}
				else
				{
					_0024xBkHoK = -1;
					obj10 = 0;
					obj5 = 1;
				}
				// not recovered: Unmanaged memory load: [3CD8FA0]
				object obj16 = 0;
				object obj17 = obj16;
				// not recovered: Unmanaged memory load: [v315 @ X0_v47+98]
				object obj18 = 0;
				bool flag4 = obj18 == null;
				object obj19 = !flag4;
				if (obj19 == null)
				{
					_0024wSffsS obj20 = _0024GGLjSv;
					if (_0024GGLjSv == null)
					{
						goto IL_0909;
					}
					bool flag5 = obj20._0024TBryfP == null;
					object obj21 = !flag5;
					if (obj21 == null)
					{
						num = Time.realtimeSinceStartup;
						num2 = _0024wyQqwn;
						if (num < _0024wyQqwn)
						{
							object obj22 = this + 24;
							obj22 = 0;
							// not recovered: Method not found @1833880
							_ = 1;
							return true;
						}
					}
				}
				object obj23 = obj16;
				// not recovered: Unmanaged memory load: [v317 @ X0_v51+98]
				object obj24 = 0;
				if (obj24 == null)
				{
					_0024wSffsS obj25 = _0024GGLjSv;
					if (_0024GGLjSv == null)
					{
						goto IL_0909;
					}
					string text = obj25._0024TBryfP;
					bool flag6 = obj25._0024TBryfP == null;
					object obj26 = !flag6;
					if (obj26 == null)
					{
						if (obj5 != null)
						{
						}
						string text2 = _0024heeIMv._0024GSIWlx(186);
						text = text2;
					}
					double num5 = num2;
					float num6 = num;
					goto IL_0bb6;
				}
				goto IL_0359;
			}
			_0024xBkHoK = -1;
			obj10 = 0;
			obj5 = 66646016;
			goto IL_09c3;
			IL_09c3:
			_0024wSffsS obj27 = _0024GGLjSv;
			if (_0024GGLjSv != null)
			{
				bool flag7 = obj27._0024cLVDJx == null;
				object obj28 = !flag7;
				double num5 = num2;
				float num6 = num;
				if (obj28 == null)
				{
					bool flag8 = obj27._0024TBryfP == null;
					object obj29 = !flag8;
					num5 = num2;
					num6 = num;
					if (obj29 == null)
					{
						num6 = Time.realtimeSinceStartup;
						num5 = _0024wyQqwn;
						if (num6 < _0024wyQqwn)
						{
							object obj30 = this + 24;
							obj30 = 0;
							// not recovered: Method not found @1833880
							_ = 2;
							return true;
						}
						obj27 = _0024GGLjSv;
						bool flag9 = _0024GGLjSv == null;
						num2 = _0024wyQqwn;
						num = num6;
						if (flag9)
						{
							goto IL_0909;
						}
					}
				}
				object obj31 = obj;
				// not recovered: Unmanaged memory load: [v521 @ X0_v17+98]
				object obj32 = 0;
				_ = obj27._0024cLVDJx;
				// not recovered: Unmanaged memory load: [v521 @ X0_v17+98]
				object obj33 = (nint)0 + (nint)8;
				// not recovered: Method not found @1833880
				_0024wSffsS obj34 = _0024GGLjSv;
				bool flag10 = _0024GGLjSv == null;
				num2 = num5;
				num = num6;
				nint num3 = (nint)obj27._0024cLVDJx;
				obj5 = obj27._0024cLVDJx;
				if (!flag10)
				{
					bool flag11 = obj34._0024cLVDJx == null;
					object obj35 = !flag11;
					if (obj35 != null)
					{
						goto IL_0758;
					}
					string text = obj34._0024TBryfP;
					bool flag12 = obj34._0024TBryfP == null;
					object obj36 = !flag12;
					if (obj36 == null)
					{
						bool flag13 = obj10 == null;
						object obj37 = !flag13;
						if (obj37 == null)
						{
						}
						string text3 = _0024heeIMv._0024GSIWlx(188);
						text = text3;
					}
					goto IL_0bb6;
				}
			}
			goto IL_0909;
			IL_04d3:
			obj10 = 1;
			goto IL_09c3;
			IL_0359:
			if (_0024GGLjSv == null)
			{
				goto IL_0909;
			}
			object obj38 = _0024GGLjSv + 24;
			obj38 = 0;
			// not recovered: Method not found @1833880
			Request<string> integrityToken = DeviceApplicationIntegrity.GetIntegrityToken(_0024UGbRFg);
			obj5 = _0024GGLjSv;
			if (integrityToken != null)
			{
				// not recovered: Unmanaged memory load: [3CD9390]
				object obj39 = 0;
				object obj40 = default;
				Message<System.__Canon>.Callback callback2 = new Message<System.__Canon>.Callback(_0024GGLjSv, (IntPtr)obj40);
				// not recovered: Unmanaged memory load: [3CD93B0]
				obj40 = 0;
				// not recovered: Unmanaged memory load: [3CD9398]
				object obj41 = 0;
				nint num4 = (nint)obj41;
				Request<System.__Canon> request3 = ((Request<System.__Canon>)(object)integrityToken).OnComplete(callback2);
				object obj13 = 0;
				nint num3 = (nint)callback2;
				goto IL_09c3;
			}
			bool flag14 = obj10 == null;
			object obj42 = !flag14;
			if (obj42 == null)
			{
			}
			string text4 = _0024heeIMv._0024GSIWlx(187);
			if (obj5 != null)
			{
				obj5 += 16;
				obj5 = text4;
				// not recovered: Method not found @1833880
				nint num3 = (nint)text4;
				goto IL_04d3;
			}
			NullReferenceException ex = new NullReferenceException();
			obj14 = text4;
			goto IL_077c;
			IL_0758:
			return false;
			IL_0bb6:
			object obj43 = obj;
			// not recovered: Unmanaged memory load: [v671 @ X0_v5+98]
			object obj44 = 0;
			// not recovered: Unmanaged memory load: [v671 @ X0_v5+98]
			object obj45 = (nint)0 + (nint)80;
			// not recovered: Method not found @1833880
			goto IL_0758;
			IL_0909:
			throw new NullReferenceException();
			IL_077c:
			NullReferenceException ex2 = new NullReferenceException();
			bool flag15 = (nint)obj14 != 1;
			NullReferenceException ex3 = ex2;
			if (!flag15)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj46 = 0;
				object obj47 = default;
				nint num7 = (nint)obj47;
				nint num3 = num7;
				// not recovered: Method not found @1834088
				object obj49 = default;
				object obj48 = obj49 & 1;
				bool flag16 = obj48 == null;
				obj5 = obj47;
				nint num4;
				if (!flag16)
				{
					// not recovered: Method not found @3AE3D80
					obj5 = _0024GGLjSv;
					// not recovered: Method not found @18338E0
					string text5 = _0024heeIMv._0024GSIWlx(180);
					bool flag17 = obj47 == null;
					num3 = unchecked((nint)null);
					if (!flag17)
					{
						Type type = ((Exception)obj47).GetType();
						bool flag18 = (object)type == null;
						num3 = unchecked((nint)null);
						if (!flag18)
						{
							nint num8 = (nint)type;
							// not recovered: Indirect call: [v338 @ X8_v57 (Il2CppClass<System.Type>)+1B0] (should have been resolved before IL gen)
							string text7 = default;
							string text6 = text5 + text7;
							bool flag19 = obj5 == null;
							num4 = 0;
							num3 = (nint)text7;
							if (!flag19)
							{
								obj5 += 16;
								obj5 = text6;
								// not recovered: Method not found @1833880
								num4 = 0;
								num3 = (nint)text6;
								goto IL_04d3;
							}
						}
					}
					goto IL_0909;
				}
				// not recovered: Method not found @3AE3E10
				object obj50 = obj5;
				obj14 = 61775872 + 568;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				num4 = 0;
				NullReferenceException ex4 = default;
				ex3 = ex4;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			bool result = default;
			return result;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002FE")]
		[Address(RVA = "0x1A8D79C", Offset = "0x1A8979C", Length = "0x38")]
		private void _0024LqOlIi()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $LqOlIi
			this._0024LqOlIi();
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x200006F")]
	private sealed class _0024znZxFM : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400046F")]
		[FieldOffset(Offset = "0x10")]
		private int _0024fGxtZX;

		[Token(Token = "0x4000470")]
		[FieldOffset(Offset = "0x18")]
		private object _0024mQddwP;

		[Token(Token = "0x4000471")]
		[FieldOffset(Offset = "0x20")]
		public _0024SQNFQT _0024hmtmbE;

		[Token(Token = "0x4000472")]
		[FieldOffset(Offset = "0x28")]
		public string _0024YuNdwv;

		[Token(Token = "0x4000473")]
		[FieldOffset(Offset = "0x30")]
		private _0024sWrJcn _0024alhRQu;

		[Token(Token = "0x17000064")]
		private object _0024ZMneaX
		{
			[DebuggerHidden]
			[Token(Token = "0x6000303")]
			[Address(RVA = "0x1A8DBB4", Offset = "0x1A89BB4", Length = "0x8")]
			get
			{
				return _0024mQddwP;
			}
		}

		[Token(Token = "0x17000065")]
		private object _0024TuhcKq
		{
			[DebuggerHidden]
			[Token(Token = "0x6000305")]
			[Address(RVA = "0x1A8DBF4", Offset = "0x1A89BF4", Length = "0x8")]
			get
			{
				return _0024mQddwP;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6000300")]
		[Address(RVA = "0x1A8B8EC", Offset = "0x1A878EC", Length = "0x28")]
		public _0024znZxFM(int _1)
		{
			_0024fGxtZX = _1;
		}

		[DebuggerHidden]
		[Token(Token = "0x6000301")]
		[Address(RVA = "0x1A8D7DC", Offset = "0x1A897DC", Length = "0x4")]
		private void _0024slaoAT()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $slaoAT
			this._0024slaoAT();
		}

		[Token(Token = "0x6000302")]
		[Address(RVA = "0x1A8D7E0", Offset = "0x1A897E0", Length = "0x3D4")]
		private bool MoveNext()
		{
			_0024SQNFQT obj = _0024hmtmbE;
			if (_0024fGxtZX != 1)
			{
				bool flag = _0024fGxtZX == 0;
				object obj2 = !flag;
				if (obj2 != null)
				{
					goto IL_05dd;
				}
				_0024fGxtZX = -1;
				if ((object)_0024hmtmbE != null)
				{
					object obj3 = _0024hmtmbE + 64;
					obj3 = 0;
					int num5 = 1;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CD8258]
					object obj4 = 0;
					object obj5 = obj4;
					// not recovered: Unmanaged memory load: [v316 @ X0_v42+98]
					object obj6 = 0;
					object obj7 = this + 48;
					// not recovered: Unmanaged memory load: [v318 @ X8_v41+28]
					obj7 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v137 @ X23_v10-8]
					if ((nint)0 == 0)
					{
						string text = (string)obj3;
						goto IL_064a;
					}
					string _ = _0024heeIMv._0024GSIWlx(189);
					// not recovered: Unmanaged memory load: [3CD93C8]
					object obj8 = 0;
					object obj9 = new object();
					object obj10 = obj7;
					if (obj7 != null && obj9 != null)
					{
						object obj11 = obj9 + 16;
						// not recovered: Unmanaged memory load: [v199 @ X8_v49+10]
						obj11 = 0;
						// not recovered: Method not found @1833880
						object obj12 = obj7;
						if (obj7 != null)
						{
							object obj13 = obj9 + 24;
							// not recovered: Unmanaged memory load: [v200 @ X8_v50+18]
							obj13 = 0;
							// not recovered: Method not found @1833880
							object obj14 = obj7;
							if (obj7 != null)
							{
								// not recovered: Unmanaged memory load: [v201 @ X8_v51+20]
								int num6 = 0;
								string text2 = _0024bBlagq._0024RNniif;
								object obj15 = obj9 + 40;
								obj15 = text2;
								// not recovered: Method not found @1833880
								string text3 = _0024bBlagq._0024eBNpgR;
								object obj16 = obj9 + 48;
								obj16 = text3;
								// not recovered: Method not found @1833880
								string _2 = JsonUtility.ToJson(obj9);
								IEnumerator enumerator = _0024hmtmbE._0024tpvgvN(_, _2, _0024YuNdwv);
								object obj17 = this + 24;
								obj17 = enumerator;
								// not recovered: Method not found @1833880
								int num7 = 1;
								return true;
							}
						}
					}
				}
			}
			else
			{
				_0024fGxtZX = -1;
				if ((object)_0024hmtmbE != null)
				{
					string text = obj._0024KVTvNr;
					goto IL_064a;
				}
			}
			goto IL_05a6;
			IL_064a:
			// not recovered: Unmanaged memory load: [3CD93D0]
			object obj18 = 0;
			// not recovered: Method not found @1DA7E14
			object obj19 = default;
			if (obj19 != null)
			{
				object obj20 = obj19 + 24;
				// not recovered: Unmanaged memory load: [3CD4A78]
				object obj21 = 0;
				// not recovered: Unmanaged memory load: [v274 @ X0_v4+10]
				object obj22;
				if ((nint)0 == 0)
				{
					obj22 = obj20;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD4A78]
					obj22 = 0;
				}
				string text4 = (string)obj22;
				bool flag2 = (string)obj22 == (string)obj21;
				bool flag3 = !flag2;
				long num = 0L;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [v274 @ X0_v4+20]
					_0024GLSFKg._0024uHYyJm(0L);
					_0024sWrJcn obj23 = _0024alhRQu;
					if (_0024alhRQu == null)
					{
						goto IL_05a6;
					}
					string _3 = obj23._0024lZzPIg;
					Badge _4 = obj23._0024jbdOkt;
					// not recovered: Unmanaged memory load: [v274 @ X0_v4+28]
					nint num2 = 0;
					// not recovered: Unmanaged memory load: [v274 @ X0_v4+30]
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [v274 @ X0_v4+38]
					bool flag4 = _0024bBlagq._0024RLjrFC(_3, _4, num2, num3, (string)0);
					bool flag5 = !flag4;
					object obj24 = !flag5;
					object obj25 = 0;
					// not recovered: Unmanaged memory load: [v274 @ X0_v4+38]
					string text5 = (string)0;
					// not recovered: Unmanaged memory load: [v274 @ X0_v4+28]
					num = 0L;
					// not recovered: Unmanaged memory load: [v274 @ X0_v4+30]
					long num4 = 0L;
					if (obj24 == null)
					{
						string text6 = _0024heeIMv._0024GSIWlx(190);
						obj25 = 0;
						// not recovered: Unmanaged memory load: [v274 @ X0_v4+38]
						text5 = (string)0;
						// not recovered: Unmanaged memory load: [v274 @ X0_v4+28]
						num = 0L;
						// not recovered: Unmanaged memory load: [v274 @ X0_v4+30]
						num4 = 0L;
						text4 = text6;
					}
				}
			}
			else
			{
				string text7 = _0024heeIMv._0024GSIWlx(190);
				// not recovered: Unmanaged memory load: [3CD4A78]
				object obj26 = 0;
				bool flag6 = text7 == (string)obj26;
				bool flag7 = !flag6;
				object obj27 = !flag7;
				long num = 0L;
				string text4 = text7;
				if (obj27 != null)
				{
					goto IL_05a6;
				}
			}
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj28 = 0;
			object obj29 = obj28;
			// not recovered: Unmanaged memory load: [v395 @ X8_v10+98]
			object obj30 = 0;
			int num8 = 0;
			// not recovered: Unmanaged memory load: [v395 @ X8_v10+98]
			object obj31 = (nint)0 + (nint)40;
			// not recovered: Method not found @1833880
			obj._0024qArujc = false;
			_0024sWrJcn obj32 = _0024alhRQu;
			if (_0024alhRQu != null)
			{
				Action<string> action = obj32._0024ofZfsZ;
				if (obj32._0024ofZfsZ != null)
				{
					// not recovered: Indirect call: v122.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
					goto IL_05dd;
				}
			}
			goto IL_05a6;
			IL_05dd:
			return false;
			IL_05a6:
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000304")]
		[Address(RVA = "0x1A8DBBC", Offset = "0x1A89BBC", Length = "0x38")]
		private void _0024DcKcHf()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $DcKcHf
			this._0024DcKcHf();
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000070")]
	private sealed class _0024saNLxd : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000474")]
		[FieldOffset(Offset = "0x10")]
		private int _0024VNfhzt;

		[Token(Token = "0x4000475")]
		[FieldOffset(Offset = "0x18")]
		private object _0024LwNVQe;

		[Token(Token = "0x4000476")]
		[FieldOffset(Offset = "0x20")]
		public _0024SQNFQT _0024KBpCre;

		[Token(Token = "0x4000477")]
		[FieldOffset(Offset = "0x28")]
		public string _0024VsPeYO;

		[Token(Token = "0x4000478")]
		[FieldOffset(Offset = "0x30")]
		public string _0024ctJfcT;

		[Token(Token = "0x4000479")]
		[FieldOffset(Offset = "0x38")]
		public string _0024uZUssQ;

		[Token(Token = "0x400047A")]
		[FieldOffset(Offset = "0x40")]
		private UnityWebRequest _0024fvhcyL;

		[Token(Token = "0x17000066")]
		private object _0024ZMneaX
		{
			[DebuggerHidden]
			[Token(Token = "0x600030A")]
			[Address(RVA = "0x1A8E0D8", Offset = "0x1A8A0D8", Length = "0x8")]
			get
			{
				return _0024LwNVQe;
			}
		}

		[Token(Token = "0x17000067")]
		private object _0024TuhcKq
		{
			[DebuggerHidden]
			[Token(Token = "0x600030C")]
			[Address(RVA = "0x1A8E118", Offset = "0x1A8A118", Length = "0x8")]
			get
			{
				return _0024LwNVQe;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6000306")]
		[Address(RVA = "0x1A8BBC0", Offset = "0x1A87BC0", Length = "0x28")]
		public _0024saNLxd(int _1)
		{
			_0024VNfhzt = _1;
		}

		[DebuggerHidden]
		[Token(Token = "0x6000307")]
		[Address(RVA = "0x1A8DBFC", Offset = "0x1A89BFC", Length = "0x1C")]
		private void _0024tVqikQ()
		{
			if (_0024VNfhzt != 1)
			{
				object obj = _0024VNfhzt + 3;
				bool flag = obj == null;
				object obj2 = !flag;
				if (obj2 != null)
				{
					return;
				}
			}
			_0024SdLlLJ();
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $tVqikQ
			this._0024tVqikQ();
		}

		[Token(Token = "0x6000308")]
		[Address(RVA = "0x1A8DC18", Offset = "0x1A89C18", Length = "0x410")]
		private bool MoveNext()
		{
			_0024SQNFQT obj = _0024KBpCre;
			bool result;
			_0024saNLxd obj4 = default;
			nint num = default;
			if (_0024VNfhzt != 1)
			{
				bool flag = _0024VNfhzt == 0;
				object obj2 = !flag;
				result = false;
				if (obj2 != null)
				{
					goto IL_0752;
				}
				_0024VNfhzt = -1;
				if ((object)_0024KBpCre != null)
				{
					object obj3 = _0024KBpCre + 64;
					obj3 = 0;
					// not recovered: Method not found @1833880
					obj._0024CsqkyX = 0L;
					string text = _0024heeIMv._0024GSIWlx(191);
					string url = text + obj4._0024VsPeYO;
					string text2 = _0024heeIMv._0024GSIWlx(192);
					// not recovered: Unmanaged memory load: [3CD93E8]
					object obj5 = 0;
					UnityWebRequest unityWebRequest = new UnityWebRequest(url, text2);
					object obj6 = obj4 + 64;
					obj6 = unityWebRequest;
					// not recovered: Method not found @1833880
					obj4._0024VNfhzt = -3;
					Encoding uTF = Encoding.UTF8;
					bool flag2 = uTF == null;
					object obj7 = 0;
					string text3 = text2;
					num = (nint)unityWebRequest;
					if (flag2)
					{
						goto IL_0631;
					}
					nint num2 = (nint)uTF;
					// not recovered: Indirect call: [v152 @ X9_v17 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
					// not recovered: Unmanaged memory load: [3CD93F0]
					object obj8 = 0;
					byte[] data = default;
					UploadHandlerRaw uploadHandlerRaw = new UploadHandlerRaw(data);
					string text4 = _0024heeIMv._0024GSIWlx(193);
					bool flag3 = uploadHandlerRaw == null;
					text3 = null;
					if (!flag3)
					{
						uploadHandlerRaw.contentType = text4;
						bool flag4 = obj4._0024fvhcyL == null;
						text3 = null;
						if (!flag4)
						{
							obj4._0024fvhcyL.uploadHandler = uploadHandlerRaw;
							// not recovered: Unmanaged memory load: [3CD93E0]
							object obj9 = 0;
							DownloadHandlerBuffer downloadHandler = new DownloadHandlerBuffer();
							bool flag5 = obj4._0024fvhcyL == null;
							obj7 = 0;
							text3 = null;
							num = unchecked((nint)null);
							if (flag5)
							{
								goto IL_063f;
							}
							obj4._0024fvhcyL.downloadHandler = downloadHandler;
							string text5 = _0024heeIMv._0024GSIWlx(194);
							string text6 = _0024heeIMv._0024GSIWlx(195);
							string text7 = text6 + obj4._0024uZUssQ;
							bool flag6 = obj4._0024fvhcyL == null;
							obj7 = 0;
							text3 = null;
							num = (nint)obj4._0024uZUssQ;
							if (flag6)
							{
								goto IL_064d;
							}
							obj4._0024fvhcyL.SetRequestHeader(text5, text7);
							bool flag7 = obj4._0024fvhcyL == null;
							obj7 = 0;
							text3 = text7;
							num = (nint)text5;
							if (flag7)
							{
								goto IL_065b;
							}
							obj4._0024fvhcyL.timeout = 15;
							bool flag8 = obj4._0024fvhcyL == null;
							obj7 = 0;
							text3 = null;
							num = 15;
							if (flag8)
							{
								goto IL_0669;
							}
							UnityWebRequestAsyncOperation unityWebRequestAsyncOperation = obj4._0024fvhcyL.SendWebRequest();
							object obj10 = obj4 + 24;
							obj10 = unityWebRequestAsyncOperation;
							// not recovered: Method not found @1833880
							obj4._0024VNfhzt = 1;
							result = true;
							goto IL_0752;
						}
					}
					NullReferenceException ex = new NullReferenceException();
					obj7 = 0;
					num = (nint)text4;
				}
				NullReferenceException ex2 = new NullReferenceException();
			}
			else
			{
				_0024VNfhzt = -3;
				if (_0024fvhcyL != null)
				{
					long responseCode = _0024fvhcyL.responseCode;
					bool flag9 = (object)_0024KBpCre == null;
					num = unchecked((nint)null);
					if (flag9)
					{
						goto IL_0615;
					}
					obj._0024CsqkyX = responseCode;
					bool flag10 = obj4._0024fvhcyL == null;
					num = unchecked((nint)null);
					if (flag10)
					{
						goto IL_0623;
					}
					UnityWebRequest.Result result2 = obj4._0024fvhcyL.result;
					bool flag11 = result2 == UnityWebRequest.Result.Success;
					num = unchecked((nint)null);
					if (!flag11)
					{
						bool flag12 = obj4._0024fvhcyL == null;
						num = unchecked((nint)null);
						if (flag12)
						{
							goto IL_0693;
						}
						UnityWebRequest.Result result3 = obj4._0024fvhcyL.result;
						bool flag13 = result3 != UnityWebRequest.Result.ProtocolError;
						num = unchecked((nint)null);
						if (flag13)
						{
							goto IL_059d;
						}
					}
					UnityWebRequest unityWebRequest2 = obj4._0024fvhcyL;
					if (obj4._0024fvhcyL == null)
					{
						goto IL_0677;
					}
					if (unityWebRequest2.m_DownloadHandler != null)
					{
						string text8 = unityWebRequest2.m_DownloadHandler.text;
						object obj11 = _0024KBpCre + 64;
						obj11 = text8;
						// not recovered: Method not found @1833880
						goto IL_059d;
					}
					goto IL_0685;
				}
			}
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_0615;
			IL_0631:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_063f;
			IL_064d:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_065b;
			IL_0669:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_0677;
			IL_0677:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_0685;
			IL_0693:
			NullReferenceException ex8 = new NullReferenceException();
			bool flag14 = num != 1;
			NullReferenceException ex9 = ex8;
			if (!flag14)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				object obj12 = default;
				if (obj12 == null)
				{
					goto IL_05cc;
				}
				// not recovered: Method not found @15D5994
				OutOfMemoryException ex10 = new OutOfMemoryException();
				ex9 = (NullReferenceException)(object)ex10;
			}
			// not recovered: Method not found @15D588C
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			bool result4 = default;
			return result4;
			IL_065b:
			NullReferenceException ex11 = new NullReferenceException();
			goto IL_0669;
			IL_0685:
			NullReferenceException ex12 = new NullReferenceException();
			goto IL_0693;
			IL_05cc:
			result = false;
			goto IL_0752;
			IL_0752:
			return result;
			IL_059d:
			obj4._0024SdLlLJ();
			object obj13 = obj4 + 64;
			obj13 = 0;
			// not recovered: Method not found @1833880
			goto IL_05cc;
			IL_063f:
			NullReferenceException ex13 = new NullReferenceException();
			goto IL_064d;
			IL_0623:
			NullReferenceException ex14 = new NullReferenceException();
			goto IL_0631;
			IL_0615:
			NullReferenceException ex15 = new NullReferenceException();
			goto IL_0623;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[Token(Token = "0x6000309")]
		[Address(RVA = "0x1A8E028", Offset = "0x1A8A028", Length = "0xB0")]
		private void _0024SdLlLJ()
		{
			UnityWebRequest unityWebRequest = _0024fvhcyL;
			_0024VNfhzt = -1;
			if (_0024fvhcyL == null)
			{
				return;
			}
			nint num = (nint)unityWebRequest;
			// not recovered: Unmanaged memory load: [3CD4D08]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v38 @ X8_v4 (Il2CppClass<UnityEngine.Networking.UnityWebRequest>)+126]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v38 @ X8_v4 (Il2CppClass<UnityEngine.Networking.UnityWebRequest>)+126]
			if ((nint)0 == 0)
			{
				goto IL_00a9;
			}
			// not recovered: Unmanaged memory load: [v38 @ X8_v4 (Il2CppClass<UnityEngine.Networking.UnityWebRequest>)+90]
			object obj3 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v137 @ X10_v7-8]
				if (0 == (nint)obj)
				{
					break;
				}
				obj2--;
				obj3 += 16;
				if ((nint)obj2 != 1)
				{
					continue;
				}
				goto IL_00a9;
			}
			object obj4 = num + obj3;
			object obj5 = obj4 + 304;
			goto IL_0135;
			IL_0135:
			// not recovered: Indirect jump: [v152 @ X0_v2] (should have been resolved before IL gen)
			/*Error: End of method reached without returning.*/;
			IL_00a9:
			// not recovered: Method not found @186D9C8
			goto IL_0135;
		}

		[DebuggerHidden]
		[Token(Token = "0x600030B")]
		[Address(RVA = "0x1A8E0E0", Offset = "0x1A8A0E0", Length = "0x38")]
		private void _0024NVjZrY()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $NVjZrY
			this._0024NVjZrY();
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000071")]
	private sealed class _0024TeRlCa : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400047B")]
		[FieldOffset(Offset = "0x10")]
		private int _0024YNpUEa;

		[Token(Token = "0x400047C")]
		[FieldOffset(Offset = "0x18")]
		private object _0024flDROk;

		[Token(Token = "0x400047D")]
		[FieldOffset(Offset = "0x20")]
		public _0024SQNFQT _0024IkBxaR;

		[Token(Token = "0x400047E")]
		[FieldOffset(Offset = "0x28")]
		public string _0024tSsIWr;

		[Token(Token = "0x17000068")]
		private object _0024ZMneaX
		{
			[DebuggerHidden]
			[Token(Token = "0x6000310")]
			[Address(RVA = "0x1A8E378", Offset = "0x1A8A378", Length = "0x8")]
			get
			{
				return _0024flDROk;
			}
		}

		[Token(Token = "0x17000069")]
		private object _0024TuhcKq
		{
			[DebuggerHidden]
			[Token(Token = "0x6000312")]
			[Address(RVA = "0x1A8E3B8", Offset = "0x1A8A3B8", Length = "0x8")]
			get
			{
				return _0024flDROk;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x600030D")]
		[Address(RVA = "0x1A8B770", Offset = "0x1A87770", Length = "0x28")]
		public _0024TeRlCa(int _1)
		{
			_0024YNpUEa = _1;
		}

		[DebuggerHidden]
		[Token(Token = "0x600030E")]
		[Address(RVA = "0x1A8E120", Offset = "0x1A8A120", Length = "0x4")]
		private void _0024UNoGqs()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $UNoGqs
			this._0024UNoGqs();
		}

		[Token(Token = "0x600030F")]
		[Address(RVA = "0x1A8E124", Offset = "0x1A8A124", Length = "0x254")]
		private bool MoveNext()
		{
			_0024SQNFQT obj = _0024IkBxaR;
			if (_0024YNpUEa != 0)
			{
				if (_0024YNpUEa != 1)
				{
					goto IL_027f;
				}
				_0024YNpUEa = -1;
				if ((object)_0024IkBxaR != null)
				{
					// not recovered: Unmanaged memory load: [3CD9408]
					object obj2 = 0;
					// not recovered: Method not found @1DA7E14
					object obj3 = default;
					if (obj3 != null)
					{
						// not recovered: Unmanaged memory load: [v207 @ X0_v39+10]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v207 @ X0_v39+18]
							_0024YOiDJv._0024CHGyUz((_0024YOiDJv.Seat[])0);
							goto IL_0235;
						}
					}
					_0024YOiDJv._0024eDuvLK();
					goto IL_0235;
				}
			}
			else
			{
				_0024YNpUEa = -1;
				if ((object)_0024IkBxaR != null)
				{
					// not recovered: Unmanaged memory load: [3CD8258]
					object obj4 = 0;
					obj._0024qArujc = true;
					object obj5 = obj4;
					// not recovered: Unmanaged memory load: [v191 @ X0_v7+98]
					object obj6 = 0;
					int num = 0;
					// not recovered: Unmanaged memory load: [v191 @ X0_v7+98]
					object obj7 = (nint)0 + (nint)32;
					// not recovered: Method not found @1833880
					string _ = _0024heeIMv._0024GSIWlx(196);
					// not recovered: Unmanaged memory load: [3CD9400]
					object obj8 = 0;
					object obj9 = new object();
					if (obj9 != null)
					{
						object obj10 = obj9 + 16;
						// not recovered: Unmanaged memory load: [v193 @ X8_v8+20]
						obj10 = 0;
						// not recovered: Method not found @1833880
						string text = _0024bBlagq._0024RNniif;
						object obj11 = obj9 + 24;
						obj11 = text;
						// not recovered: Method not found @1833880
						string _2 = JsonUtility.ToJson(obj9);
						IEnumerator enumerator = _0024IkBxaR._0024tpvgvN(_, _2, _0024tSsIWr);
						object obj12 = this + 24;
						obj12 = enumerator;
						// not recovered: Method not found @1833880
						int num2 = 1;
						goto IL_027f;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
			IL_027f:
			return _0024YNpUEa == 0;
			IL_0235:
			obj._0024qArujc = false;
			goto IL_027f;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000311")]
		[Address(RVA = "0x1A8E380", Offset = "0x1A8A380", Length = "0x38")]
		private void _0024PgnBMr()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $PgnBMr
			this._0024PgnBMr();
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000072")]
	private sealed class _0024BICpun : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400047F")]
		[FieldOffset(Offset = "0x10")]
		private int _0024frWIab;

		[Token(Token = "0x4000480")]
		[FieldOffset(Offset = "0x18")]
		private object _0024XrzVJo;

		[Token(Token = "0x4000481")]
		[FieldOffset(Offset = "0x20")]
		public _0024SQNFQT _0024skcKxH;

		[Token(Token = "0x4000482")]
		[FieldOffset(Offset = "0x28")]
		public string _0024UIQpqg;

		[Token(Token = "0x1700006A")]
		private object _0024ZMneaX
		{
			[DebuggerHidden]
			[Token(Token = "0x6000316")]
			[Address(RVA = "0x1A8F444", Offset = "0x1A8B444", Length = "0x8")]
			get
			{
				return _0024XrzVJo;
			}
		}

		[Token(Token = "0x1700006B")]
		private object _0024TuhcKq
		{
			[DebuggerHidden]
			[Token(Token = "0x6000318")]
			[Address(RVA = "0x1A8F484", Offset = "0x1A8B484", Length = "0x8")]
			get
			{
				return _0024XrzVJo;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6000313")]
		[Address(RVA = "0x1A8B6E0", Offset = "0x1A876E0", Length = "0x28")]
		public _0024BICpun(int _1)
		{
			_0024frWIab = _1;
		}

		[DebuggerHidden]
		[Token(Token = "0x6000314")]
		[Address(RVA = "0x1A8E3C0", Offset = "0x1A8A3C0", Length = "0x4")]
		private void _0024BRAKSR()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $BRAKSR
			this._0024BRAKSR();
		}

		[Token(Token = "0x6000315")]
		[Address(RVA = "0x1A8E3C4", Offset = "0x1A8A3C4", Length = "0x144")]
		private bool MoveNext()
		{
			_0024SQNFQT obj = _0024skcKxH;
			if (_0024frWIab != 0)
			{
				if (_0024frWIab == 1)
				{
					_0024frWIab = -1;
					if ((object)_0024skcKxH == null)
					{
						goto IL_012f;
					}
					float realtimeSinceStartup = Time.realtimeSinceStartup;
					_0024fEzwKg._0024KBpCre(obj._0024KVTvNr, realtimeSinceStartup);
					obj._0024qArujc = false;
				}
			}
			else
			{
				_0024frWIab = -1;
				if ((object)_0024skcKxH == null)
				{
					goto IL_012f;
				}
				obj._0024qArujc = true;
				string _ = _0024heeIMv._0024GSIWlx(197);
				string _2 = _0024fEzwKg._0024VNfhzt();
				IEnumerator enumerator = _0024skcKxH._0024tpvgvN(_, _2, _0024UIQpqg);
				object obj2 = this + 24;
				obj2 = enumerator;
				// not recovered: Method not found @1833880
				int num = 1;
			}
			return _0024frWIab == 0;
			IL_012f:
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000317")]
		[Address(RVA = "0x1A8F44C", Offset = "0x1A8B44C", Length = "0x38")]
		private void _0024nVMIIF()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $nVMIIF
			this._0024nVMIIF();
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000073")]
	private sealed class _0024iEDFeV : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000483")]
		[FieldOffset(Offset = "0x10")]
		private int _0024whmYjH;

		[Token(Token = "0x4000484")]
		[FieldOffset(Offset = "0x18")]
		private object _0024QbDFEI;

		[Token(Token = "0x4000485")]
		[FieldOffset(Offset = "0x20")]
		public _0024SQNFQT _0024JRItIg;

		[Token(Token = "0x4000486")]
		[FieldOffset(Offset = "0x28")]
		public string _0024RmQhQJ;

		[Token(Token = "0x1700006C")]
		private object _0024ZMneaX
		{
			[DebuggerHidden]
			[Token(Token = "0x600031C")]
			[Address(RVA = "0x1A90FD4", Offset = "0x1A8CFD4", Length = "0x8")]
			get
			{
				return _0024QbDFEI;
			}
		}

		[Token(Token = "0x1700006D")]
		private object _0024TuhcKq
		{
			[DebuggerHidden]
			[Token(Token = "0x600031E")]
			[Address(RVA = "0x1A91014", Offset = "0x1A8D014", Length = "0x8")]
			get
			{
				return _0024QbDFEI;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6000319")]
		[Address(RVA = "0x1A8B6B8", Offset = "0x1A876B8", Length = "0x28")]
		public _0024iEDFeV(int _1)
		{
			_0024whmYjH = _1;
		}

		[DebuggerHidden]
		[Token(Token = "0x600031A")]
		[Address(RVA = "0x1A8F48C", Offset = "0x1A8B48C", Length = "0x4")]
		private void _0024KayfHx()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $KayfHx
			this._0024KayfHx();
		}

		[Token(Token = "0x600031B")]
		[Address(RVA = "0x1A8F490", Offset = "0x1A8B490", Length = "0x330")]
		private bool MoveNext()
		{
			_0024SQNFQT obj = _0024JRItIg;
			if (_0024whmYjH != 1)
			{
				bool flag = _0024whmYjH == 0;
				object obj2 = !flag;
				if (obj2 != null)
				{
					return false;
				}
				_0024whmYjH = -1;
				string text = _0024wpUROy._0024mIMdbD();
				if (text != null)
				{
					if ((object)_0024JRItIg != null)
					{
						obj._0024qArujc = true;
						string _ = _0024heeIMv._0024GSIWlx(198);
						IEnumerator enumerator = _0024JRItIg._0024tpvgvN(_, text, _0024RmQhQJ);
						object obj3 = this + 24;
						obj3 = enumerator;
						// not recovered: Method not found @1833880
						int num4 = 1;
						return true;
					}
				}
				else
				{
					float realtimeSinceStartup = Time.realtimeSinceStartup;
					if ((object)_0024JRItIg != null)
					{
						float num = realtimeSinceStartup + 10f;
						obj._0024gzpgAH = num;
						return false;
					}
				}
			}
			else
			{
				_0024whmYjH = -1;
				if ((object)_0024JRItIg != null)
				{
					// not recovered: Unmanaged memory load: [3CD9450]
					object obj4 = 0;
					// not recovered: Method not found @1DA7E14
					object obj5 = default;
					if (obj5 != null)
					{
						// not recovered: Unmanaged memory load: [v159 @ X0_v9+10]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v159 @ X0_v9+20]
							_0024gBEMuS((string[])0);
							// not recovered: Unmanaged memory load: [v159 @ X0_v9+14]
							nint num2 = 0;
							// not recovered: Unmanaged memory load: [v159 @ X0_v9+18]
							_0024wpUROy._0024YCtVcC((int)num2, (string[])0);
							float realtimeSinceStartup2 = Time.realtimeSinceStartup;
							_0024vTxfQv._0024dtZdCT(realtimeSinceStartup2);
							// not recovered: Unmanaged memory load: [v159 @ X0_v9+28]
							_0024GLSFKg._0024NXlGFu((string[])0);
							// not recovered: Unmanaged memory load: [v159 @ X0_v9+38]
							_0024asCRaI._0024uObFVE((string)0);
							// not recovered: Unmanaged memory load: [v159 @ X0_v9+30]
							_0024fEzwKg._0024VsPeYO((string[])0, _2: false);
							// not recovered: Unmanaged memory load: [3CD6E20]
							object obj6 = 0;
							object obj7 = obj6;
							// not recovered: Unmanaged memory load: [v322 @ X0_v35+98]
							object obj8 = 0;
							// not recovered: Unmanaged memory load: [v324 @ X8_v37+80]
							long num3 = _0024GLSFKg._0024FDRPQk((string)0);
							if (num3 > obj._0024AZIlUn)
							{
								obj._0024AZIlUn = num3;
								obj._0024sIRjtq = 0f;
							}
							goto IL_027a;
						}
					}
					_0024wpUROy._0024UtfJDD();
					goto IL_027a;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
			IL_027a:
			obj._0024qArujc = false;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x600031D")]
		[Address(RVA = "0x1A90FDC", Offset = "0x1A8CFDC", Length = "0x38")]
		private void _0024zNHtAV()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $zNHtAV
			this._0024zNHtAV();
		}
	}

	[Token(Token = "0x4000401")]
	private const string _0024NKNoOQ = "";

	[Token(Token = "0x4000402")]
	private const float _0024LPbOEl = 20f;

	[Token(Token = "0x4000403")]
	private const float _0024yGQkum = 12f;

	[Token(Token = "0x4000404")]
	private const float _0024eZwbrF = 60f;

	[Token(Token = "0x4000405")]
	private const float _0024FZzGWu = 18000f;

	[Token(Token = "0x4000406")]
	private const float _0024oxOfCn = 900f;

	[Token(Token = "0x4000407")]
	private const string _0024LWlZIw = "";

	[Token(Token = "0x4000408")]
	private const int _0024ZAPZVm = 4;

	[Token(Token = "0x4000409")]
	private const string _0024ALmMrI = "";

	[Token(Token = "0x400040A")]
	private static _0024SQNFQT _0024iITnvh;

	[Token(Token = "0x400040B")]
	private static string _0024JNGcpb;

	[Token(Token = "0x400040C")]
	private static string _0024hjtUue;

	[Token(Token = "0x400040D")]
	private static int _0024RzNfIf;

	[Token(Token = "0x400040E")]
	private static bool _0024GqqWxJ;

	[Token(Token = "0x400040F")]
	private static string _0024uUPHoX;

	[Token(Token = "0x4000410")]
	private static _0024sWrJcn _0024dGqWJC;

	[Token(Token = "0x4000411")]
	private static readonly Dictionary<string, float> _0024PTxZtx;

	[Token(Token = "0x4000412")]
	[FieldOffset(Offset = "0x20")]
	private bool _0024qArujc;

	[Token(Token = "0x4000413")]
	[FieldOffset(Offset = "0x24")]
	private float _0024sIRjtq = 5f;

	[Token(Token = "0x4000414")]
	[FieldOffset(Offset = "0x28")]
	private float _0024gzpgAH;

	[Token(Token = "0x4000415")]
	[FieldOffset(Offset = "0x2C")]
	private int _0024pSLzKp;

	[Token(Token = "0x4000416")]
	[FieldOffset(Offset = "0x30")]
	private long _0024CsqkyX;

	[Token(Token = "0x4000417")]
	[FieldOffset(Offset = "0x38")]
	private long _0024AZIlUn;

	[Token(Token = "0x4000418")]
	[FieldOffset(Offset = "0x40")]
	private string _0024KVTvNr;

	[CompilerGenerated]
	[Token(Token = "0x4000419")]
	private static string _0024JDdZpf;

	[CompilerGenerated]
	[Token(Token = "0x400041A")]
	private static string _0024wUlWzw;

	[CompilerGenerated]
	[Token(Token = "0x400041B")]
	private static string _0024WzKmdn;

	[CompilerGenerated]
	[Token(Token = "0x400041C")]
	private static string _0024abQbYA;

	[CompilerGenerated]
	[Token(Token = "0x400041D")]
	private static long _0024YXIOfv;

	[CompilerGenerated]
	[Token(Token = "0x400041E")]
	private static bool _0024QenCdt;

	[CompilerGenerated]
	[Token(Token = "0x400041F")]
	private static bool _0024SfBsUS;

	[Token(Token = "0x17000051")]
	public static string _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x60002B9")]
		[Address(RVA = "0x1A88B58", Offset = "0x1A84B58", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+38]
			return (string)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60002BA")]
		[Address(RVA = "0x1A88BB0", Offset = "0x1A84BB0", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj4 = (nint)0 + (nint)56;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000052")]
	public static string _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x60002BB")]
		[Address(RVA = "0x1A88C18", Offset = "0x1A84C18", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+40]
			return (string)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60002BC")]
		[Address(RVA = "0x1A88C70", Offset = "0x1A84C70", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj4 = (nint)0 + (nint)64;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000053")]
	public static string _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x60002BD")]
		[Address(RVA = "0x1A88CD8", Offset = "0x1A84CD8", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+48]
			return (string)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60002BE")]
		[Address(RVA = "0x1A88D30", Offset = "0x1A84D30", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj4 = (nint)0 + (nint)72;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000054")]
	public static string _0024rBVOZE
	{
		[CompilerGenerated]
		[Token(Token = "0x60002BF")]
		[Address(RVA = "0x1A88D98", Offset = "0x1A84D98", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+50]
			return (string)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60002C0")]
		[Address(RVA = "0x1A88DF0", Offset = "0x1A84DF0", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj4 = (nint)0 + (nint)80;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000055")]
	public static long _0024RDPaOs
	{
		[CompilerGenerated]
		[Token(Token = "0x60002C1")]
		[Address(RVA = "0x1A88E58", Offset = "0x1A84E58", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+58]
			return 0L;
		}
		[CompilerGenerated]
		[Token(Token = "0x60002C2")]
		[Address(RVA = "0x1A88EB0", Offset = "0x1A84EB0", Length = "0x5C")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x17000056")]
	public static bool _0024yOjqiO
	{
		[CompilerGenerated]
		[Token(Token = "0x60002C3")]
		[Address(RVA = "0x1A88F0C", Offset = "0x1A84F0C", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+60]
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x60002C4")]
		[Address(RVA = "0x1A88F64", Offset = "0x1A84F64", Length = "0x60")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x17000057")]
	public static bool _0024WGppCI
	{
		[CompilerGenerated]
		[Token(Token = "0x60002C5")]
		[Address(RVA = "0x1A88FC4", Offset = "0x1A84FC4", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+61]
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x60002C6")]
		[Address(RVA = "0x1A8901C", Offset = "0x1A8501C", Length = "0x60")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x17000058")]
	public static bool _0024OrCBuW
	{
		[Token(Token = "0x60002C7")]
		[Address(RVA = "0x1A8907C", Offset = "0x1A8507C", Length = "0xC8")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v61 @ X0_v6+98]
			object obj3 = 0;
			string text = _0024heeIMv._0024GSIWlx(171);
			// not recovered: Unmanaged memory load: [v64 @ X9_v1+48]
			return (string)0 == text;
		}
	}

	[Token(Token = "0x17000059")]
	public static bool _0024IVYkWz
	{
		[Token(Token = "0x60002C8")]
		[Address(RVA = "0x1A89144", Offset = "0x1A85144", Length = "0xE0")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v59 @ X0_v6+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v61 @ X8_v7+38]
			bool flag = (nint)0 == 0;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [v61 @ X8_v7+18]
				if ((nint)0 >= (nint)4)
				{
					string key = _0024heeIMv._0024GSIWlx(172);
					int num = PlayerPrefs.GetInt(key);
					object obj5 = num - 1;
					return obj5 == null;
				}
			}
			return false;
		}
	}

	[Token(Token = "0x1700005A")]
	public static bool _0024qpRVuG
	{
		[Token(Token = "0x60002C9")]
		[Address(RVA = "0x1A89224", Offset = "0x1A85224", Length = "0xD0")]
		get
		{
			bool isEditor = UnityEngine.Application.isEditor;
			bool flag = !isEditor;
			object obj = !flag;
			if (obj != null || Debug.isDebugBuild)
			{
				return false;
			}
			string key = _0024heeIMv._0024GSIWlx(172);
			int num = PlayerPrefs.GetInt(key);
			object obj2 = num - 1;
			return obj2 == null;
		}
	}

	[Token(Token = "0x1700005B")]
	public static bool _0024eBNpgR
	{
		[Token(Token = "0x60002CA")]
		[Address(RVA = "0x1A892F4", Offset = "0x1A852F4", Length = "0xB8")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj6;
			if (_0024qpRVuG)
			{
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v50 @ X0_v10+98]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v82 @ X8_v10+38]
				bool flag = (nint)0 == 0;
				object obj4 = !flag;
				if (obj4 == null)
				{
					bool flag2 = _0024FWzkhM;
					bool flag3 = !flag2;
					object obj5 = !flag3;
					if (obj5 == null && !_0024vnTxuA)
					{
						bool flag4 = _0024lcpame;
						obj6 = (flag4 ? 1 : 0) ^ 1;
						goto IL_00d3;
					}
				}
			}
			obj6 = 0;
			goto IL_00d3;
			IL_00d3:
			return (byte)(obj6 & 1) != 0;
		}
	}

	[Token(Token = "0x1700005C")]
	public static bool _0024vnTxuA
	{
		[Token(Token = "0x60002CB")]
		[Address(RVA = "0x1A894B8", Offset = "0x1A854B8", Length = "0x10C")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v64 @ X0_v6+98]
			object obj3 = 0;
			string text = _0024heeIMv._0024GSIWlx(173);
			// not recovered: Unmanaged memory load: [v67 @ X9_v1+48]
			if ((string)0 == text)
			{
				Badge badge = _0024bBlagq._0024ZMneaX;
				object obj4 = badge - 1;
				bool flag = obj4 == null;
				return !flag;
			}
			return false;
		}
	}

	[Token(Token = "0x1700005D")]
	public static bool _0024lcpame
	{
		[Token(Token = "0x60002CC")]
		[Address(RVA = "0x1A895C4", Offset = "0x1A855C4", Length = "0xC8")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v61 @ X0_v6+98]
			object obj3 = 0;
			string text = _0024heeIMv._0024GSIWlx(174);
			// not recovered: Unmanaged memory load: [v64 @ X9_v1+48]
			return (string)0 == text;
		}
	}

	[Token(Token = "0x1700005E")]
	public static bool _0024FWzkhM
	{
		[Token(Token = "0x60002CD")]
		[Address(RVA = "0x1A893AC", Offset = "0x1A853AC", Length = "0x10C")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v64 @ X0_v6+98]
			object obj3 = 0;
			string text = _0024heeIMv._0024GSIWlx(175);
			// not recovered: Unmanaged memory load: [v67 @ X9_v1+48]
			if ((string)0 == text)
			{
				Badge badge = _0024bBlagq._0024ZMneaX;
				object obj4 = badge - 1;
				bool flag = obj4 == null;
				return !flag;
			}
			return false;
		}
	}

	[Token(Token = "0x1700005F")]
	private static string _0024rmOuMZ
	{
		[Token(Token = "0x60002D5")]
		[Address(RVA = "0x1A8B33C", Offset = "0x1A8733C", Length = "0x148")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v66 @ X0_v6+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v68 @ X8_v7+54]
			int num = 0;
			if (num != 0)
			{
				string text = _0024rLwSEC._0024vEzfFe(num);
				string text2 = _0024heeIMv._0024GSIWlx(136);
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v136 @ X0_v15+98]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v110 @ X8_v15+60]
				return text + text2 + (string)0;
			}
			// not recovered: Unmanaged memory load: [3CD4A78]
			return (string)0;
		}
	}

	[Token(Token = "0x60002CE")]
	[Address(RVA = "0x1A8968C", Offset = "0x1A8568C", Length = "0x388")]
	public static void _0024wxKxiN()
	{
		// not recovered: Unmanaged memory load: [3CD8258]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v44 @ X0_v3+98]
		object obj3 = 0;
		obj3 = 0;
		object obj4 = obj;
		// not recovered: Method not found @1833880
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v54 @ X8_v6+98]
		object obj6 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v54 @ X8_v6+98]
		object obj7 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [v63 @ X8_v8+98]
		object obj9 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v63 @ X8_v8+98]
		object obj10 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		object obj11 = obj;
		// not recovered: Unmanaged memory load: [v71 @ X8_v10+98]
		object obj12 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v71 @ X8_v10+98]
		object obj13 = (nint)0 + (nint)32;
		// not recovered: Method not found @1833880
		object obj14 = obj;
		// not recovered: Unmanaged memory load: [v77 @ X8_v12+98]
		object obj15 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v77 @ X8_v12+98]
		object obj16 = (nint)0 + (nint)40;
		// not recovered: Method not found @1833880
		object obj17 = obj;
		// not recovered: Unmanaged memory load: [v83 @ X8_v14+98]
		object obj18 = 0;
		// not recovered: Method not found @26BF84C
		object obj19 = obj;
		// not recovered: Unmanaged memory load: [v120 @ X0_v18+98]
		object obj20 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v120 @ X0_v18+98]
		object obj21 = (nint)0 + (nint)56;
		// not recovered: Method not found @1833880
		object obj22 = obj;
		// not recovered: Unmanaged memory load: [v142 @ X0_v23+98]
		object obj23 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v142 @ X0_v23+98]
		object obj24 = (nint)0 + (nint)64;
		// not recovered: Method not found @1833880
		object obj25 = obj;
		// not recovered: Unmanaged memory load: [v164 @ X0_v28+98]
		object obj26 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v164 @ X0_v28+98]
		object obj27 = (nint)0 + (nint)72;
		// not recovered: Method not found @1833880
		object obj28 = obj;
		// not recovered: Unmanaged memory load: [v186 @ X0_v33+98]
		object obj29 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v186 @ X0_v33+98]
		object obj30 = (nint)0 + (nint)80;
		// not recovered: Method not found @1833880
		object obj31 = obj;
		// not recovered: Unmanaged memory load: [v242 @ X0_v42+98]
		object obj32 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v242 @ X0_v42+98]
		object obj33 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v242 @ X0_v42+98]
		object obj34 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v242 @ X0_v42+98]
		object obj35 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v242 @ X0_v42+98]
		object obj36 = 0;
		_ = 0;
		_0024AVkwZA._0024YcqAwe();
		_0024SABtZc._0024JNGcpb();
		_0024oMNVzF._0024FZzGWu();
		_0024VSupdm._0024lGmtha();
		_0024vTxfQv._0024tFPOYC();
	}

	[Token(Token = "0x60002CF")]
	[Address(RVA = "0x1A89D50", Offset = "0x1A85D50", Length = "0x160")]
	public static void _0024NoumCn()
	{
		// not recovered: Unmanaged memory load: [3CD8258]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v48 @ X0_v3+98]
		object obj3 = 0;
		if (!(UnityEngine.Object)obj3)
		{
			// not recovered: Unmanaged memory load: [3CD4940]
			object obj4 = 0;
			string text = _0024heeIMv._0024GSIWlx(176);
			GameObject gameObject = new GameObject(text);
			// not recovered: Unmanaged memory load: [3CD92F0]
			object obj5 = 0;
			// not recovered: Method not found @1E8AC94
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v126 @ X8_v12+98]
			object obj7 = 0;
			object obj8 = default;
			obj7 = obj8;
			object obj9 = obj;
			// not recovered: Method not found @1833880
			object obj10 = obj;
			// not recovered: Unmanaged memory load: [v131 @ X8_v15+98]
			object obj11 = 0;
			GameObject target = ((Component)obj11).gameObject;
			UnityEngine.Object.DontDestroyOnLoad(target);
		}
	}

	[Token(Token = "0x60002D0")]
	[Address(RVA = "0x1A89EB0", Offset = "0x1A85EB0", Length = "0x380")]
	private void Update()
	{
		bool flag = (byte)(~(_0024qArujc ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj != null || UnityEngine.Application.isEditor)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD8258]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v273 @ X0_v67+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v255 @ X8_v10+1C]
		if ((nint)0 != 0)
		{
			int num3 = 0;
			// not recovered: Unmanaged memory load: [v273 @ X0_v67+98]
			object obj5 = 0;
			int num4 = 0;
			// not recovered: Unmanaged memory load: [v273 @ X0_v67+98]
			object obj6 = (nint)0 + (nint)56;
			// not recovered: Method not found @1833880
			object obj7 = obj2;
			_0024sIRjtq = 0f;
			// not recovered: Unmanaged memory load: [v282 @ X8_v42+98]
			obj4 = 0;
		}
		// not recovered: Unmanaged memory load: [v255 @ X8_v10+20]
		IEnumerator routine;
		float realtimeSinceStartup;
		if ((nint)0 != 0)
		{
			string text = _0024zkzHNj();
			if (text == null)
			{
				object obj8 = obj2;
				// not recovered: Unmanaged memory load: [v285 @ X8_v33+98]
				object obj9 = 0;
				int num5 = 0;
				// not recovered: Unmanaged memory load: [v285 @ X8_v33+98]
				object obj10 = (nint)0 + (nint)32;
				// not recovered: Method not found @1833880
				_0024YOiDJv._0024eDuvLK();
				return;
			}
			routine = _0024CJAbDF(text);
		}
		else
		{
			// not recovered: Unmanaged memory load: [v255 @ X8_v10+28]
			if ((nint)0 != 0)
			{
				string _ = _0024zkzHNj();
				routine = _0024bBUvTt(_);
			}
			else
			{
				realtimeSinceStartup = Time.realtimeSinceStartup;
				bool flag2 = _0024SABtZc._0024hjtUue(realtimeSinceStartup);
				bool flag3 = _0024AVkwZA._0024PFnPyi(realtimeSinceStartup);
				object obj11 = flag2 | flag3;
				object obj12 = obj11 & 1;
				if (obj12 != null)
				{
					// not recovered: Method not found @1AA22A4
					object obj13 = default;
					if (obj13 != null)
					{
						_0024sIRjtq = 0f;
					}
				}
				if (realtimeSinceStartup < _0024sIRjtq)
				{
					if (_0024fEzwKg._0024alhRQu(realtimeSinceStartup))
					{
						string text2 = _0024zkzHNj();
						if (text2 == null)
						{
							_0024fEzwKg._0024LwNVQe(realtimeSinceStartup);
							return;
						}
						routine = _0024QFsBRu(text2);
					}
					else
					{
						// not recovered: Method not found @1AA22A4
						object obj14 = default;
						if (obj14 == null || realtimeSinceStartup < _0024gzpgAH || !_0024wpUROy._0024yOjqiO)
						{
							return;
						}
						string text3 = _0024zkzHNj();
						if (text3 == null)
						{
							goto IL_0478;
						}
						routine = _0024LzKpyf(text3);
					}
				}
				else
				{
					// not recovered: Method not found @1A580DC
					bool flag4 = default;
					if (flag4)
					{
						flag4 = _0024mgHCdO._0024RDPaOs;
						if (realtimeSinceStartup < 1.1146363E+09f)
						{
							bool flag5 = !flag4;
							object obj15 = !flag5;
							if (obj15 != null)
							{
								return;
							}
						}
					}
					else if (realtimeSinceStartup < 1.1146363E+09f)
					{
						return;
					}
					string text4 = _0024zkzHNj();
					if (text4 == null)
					{
						float num = realtimeSinceStartup + 2f;
						_0024sIRjtq = num;
						goto IL_0478;
					}
					string _2 = PlayerStats._0024JjvyOM();
					routine = _0024RzEwUY(text4, _2);
				}
			}
		}
		Coroutine coroutine = StartCoroutine(routine);
		return;
		IL_0478:
		float num2 = realtimeSinceStartup + 2f;
		_0024gzpgAH = num2;
	}

	[Token(Token = "0x60002D1")]
	[Address(RVA = "0x1A8ADC0", Offset = "0x1A86DC0", Length = "0x5C")]
	public static void _0024jkGHfV()
	{
		// not recovered: Unmanaged memory load: [3CD8258]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		_ = 1;
	}

	[Token(Token = "0x60002D2")]
	[Address(RVA = "0x1A8AE1C", Offset = "0x1A86E1C", Length = "0x128")]
	private void OnApplicationPause(bool _1)
	{
		if (!_1)
		{
			return;
		}
		bool flag = (byte)(~(_0024qArujc ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj != null)
		{
			return;
		}
		bool isEditor = UnityEngine.Application.isEditor;
		bool flag2 = !isEditor;
		object obj2 = !flag2;
		if (obj2 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD8258]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v48 @ X0_v11+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v118 @ X8_v12+38]
		if ((nint)0 != 0 && _0024wpUROy._0024ZMneaX)
		{
			string text = _0024zkzHNj();
			if (text != null)
			{
				IEnumerator routine = _0024LzKpyf(text);
				Coroutine coroutine = StartCoroutine(routine);
			}
		}
	}

	[Token(Token = "0x60002D3")]
	[Address(RVA = "0x1A8AFB0", Offset = "0x1A86FB0", Length = "0xE8")]
	public static bool _0024VZBShi(string _1)
	{
		if (_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD8258]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v97 @ X0_v6+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v99 @ X8_v6+30]
			if ((nint)0 == 0)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			// not recovered: Unmanaged memory load: [v99 @ X8_v6+30]
			if (((Dictionary<System.__Canon, float>)0).TryGetValue((System.__Canon)(object)_1, out var value))
			{
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				if (realtimeSinceStartup < value)
				{
					Badge badge = _0024bBlagq._0024YSajSS(_1);
					object obj4 = badge - 1;
					bool flag = obj4 == null;
					return !flag;
				}
			}
		}
		return false;
	}

	[Token(Token = "0x60002D4")]
	[Address(RVA = "0x1A8B098", Offset = "0x1A87098", Length = "0x2A4")]
	public unsafe static bool _0024wTyKFh(out int _1, out string _2)
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8258]
		object obj2 = 0;
		_1.m_value = 0;
		ref string reference = ref *(string*)obj;
		// not recovered: Method not found @1833880
		bool flag = _0024FWzkhM;
		if (!flag)
		{
			goto IL_027a;
		}
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v214 @ X0_v11+98]
		object obj4 = 0;
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		DateTimeOffset dateTimeOffset = default;
		long num = dateTimeOffset.ToUnixTimeSeconds();
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v243 @ X0_v19+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v245 @ X8_v12+58]
		long num2;
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [v217 @ X9_v2+58]
			object obj7 = -num;
			object obj8 = obj7 + 59;
			// not recovered: Not implemented instruction: "Instruction SMULH not yet implemented."
			object obj9 = -8608480567731124087L + obj8;
			object obj10 = obj9 >> 5;
			long val = (long)(obj10 + obj9);
			long val2 = Math.Max(1L, val);
			num2 = Math.Min(65534L, val2);
		}
		else
		{
			num2 = 65535L;
		}
		_1.m_value = (int)num2;
		object obj11 = obj2;
		// not recovered: Unmanaged memory load: [v287 @ X8_v15+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v289 @ X8_v16+10]
		string text;
		if ((nint)0 == 0)
		{
			text = (string)obj;
		}
		else
		{
			// not recovered: Unmanaged memory load: [v289 @ X8_v16+10]
			text = (string)0;
		}
		string oldValue = _0024heeIMv._0024GSIWlx(177);
		if (text != null)
		{
			string text2 = text.Replace(oldValue, (string)obj);
			if (text2 != null)
			{
				string text3 = text2.Trim();
				if (text3 != null)
				{
					string text4 = text3.ToUpperInvariant();
					reference = ref *(string*)text4;
					// not recovered: Method not found @1833880
					string text5 = _2;
					if (_2 != null)
					{
						if (text5._stringLength >= 25)
						{
							string text6 = _2.Substring(0, 24);
							if (text6 == null)
							{
								goto IL_027f;
							}
							string text7 = text6.Trim();
							reference = ref *(string*)text7;
							// not recovered: Method not found @1833880
						}
						goto IL_027a;
					}
				}
			}
		}
		goto IL_027f;
		IL_027f:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_027a:
		return flag;
	}

	[Token(Token = "0x60002D6")]
	[Address(RVA = "0x1A8B484", Offset = "0x1A87484", Length = "0x10C")]
	private static void _0024gBEMuS(string[] _1)
	{
		if (_1 == null || _1.Length < 1)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD8258]
		object obj = 0;
		object obj2 = _1.Length & 0xFFFFFFFFL;
		object obj3 = _1 + 32;
		object obj4 = 0;
		object obj5 = 0;
		while (true)
		{
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2);
			object obj6 = !flag;
			if (obj6 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v77 @ X26_v3+v152 @ X22_v4*8]
			bool flag2 = string.IsNullOrEmpty((string)0);
			bool flag3 = !flag2;
			object obj7 = !flag3;
			if (obj7 == null)
			{
				object obj8 = obj;
				bool flag4 = obj4 == null;
				object obj9 = !flag4;
				if (obj9 == null)
				{
					obj4 = 1;
				}
				// not recovered: Unmanaged memory load: [v229 @ X0_v14+98]
				object obj10 = 0;
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				float value = realtimeSinceStartup + 1.1472077E+09f;
				// not recovered: Unmanaged memory load: [v212 @ X8_v11+30]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v77 @ X26_v3+v152 @ X22_v4*8]
				((Dictionary<System.__Canon, float>)num)[(System.__Canon)0] = value;
			}
			obj2 = _1.Length;
			obj5++;
			if ((nint)obj5 >= _1.Length)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x60002D7")]
	[Address(RVA = "0x1A8A230", Offset = "0x1A86230", Length = "0x114")]
	private static string _0024zkzHNj()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v64 @ X0_v6+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			if (obj3 == null)
			{
				return (string)(object)new NullReferenceException();
			}
			string text = ((PlayerNetwork)obj3)._0024RNniif;
			if (text != null)
			{
				return _0024KfdsNz(text);
			}
		}
		return null;
	}

	[IteratorStateMachine(typeof(_0024iEDFeV))]
	[Token(Token = "0x60002D8")]
	[Address(RVA = "0x1A8AC9C", Offset = "0x1A86C9C", Length = "0x88")]
	private IEnumerator _0024LzKpyf(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD9328]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 40;
		obj4 = _1;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[IteratorStateMachine(typeof(_0024BICpun))]
	[Token(Token = "0x60002D9")]
	[Address(RVA = "0x1A8A994", Offset = "0x1A86994", Length = "0x88")]
	private IEnumerator _0024QFsBRu(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD9320]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 40;
		obj4 = _1;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x60002DA")]
	[Address(RVA = "0x1A8B708", Offset = "0x1A87708", Length = "0x68")]
	public static void _0024WOsIow(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD8258]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
		object obj4 = (nint)0 + (nint)32;
		// not recovered: Method not found @1833880
	}

	[IteratorStateMachine(typeof(_0024TeRlCa))]
	[Token(Token = "0x60002DB")]
	[Address(RVA = "0x1A8A344", Offset = "0x1A86344", Length = "0x88")]
	private IEnumerator _0024CJAbDF(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD9300]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 40;
		obj4 = _1;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x60002DC")]
	[Address(RVA = "0x1A8B798", Offset = "0x1A87798", Length = "0x14C")]
	public static bool _0024QbrEcw(string _1, string _2, Badge _3, Action<string> _4)
	{
		// not recovered: Unmanaged memory load: [3CD8258]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v58 @ X0_v3+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v76 @ X8_v7+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v77 @ X8_v8+28]
			if ((nint)0 == 0)
			{
				// not recovered: Unmanaged memory load: [3CD9338]
				object obj6 = 0;
				object obj7 = new object();
				if (obj7 != null)
				{
					object obj8 = obj7 + 16;
					obj8 = _1;
					// not recovered: Method not found @1833880
					object obj9 = obj7 + 24;
					obj9 = _2;
					// not recovered: Method not found @1833880
					object obj10 = obj7 + 40;
					obj10 = _4;
					// not recovered: Method not found @1833880
					object obj11 = obj;
					// not recovered: Unmanaged memory load: [v132 @ X8_v12+98]
					object obj12 = 0;
					// not recovered: Unmanaged memory load: [v132 @ X8_v12+98]
					object obj13 = (nint)0 + (nint)40;
					// not recovered: Method not found @1833880
					return true;
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
		}
		return false;
	}

	[IteratorStateMachine(typeof(_0024znZxFM))]
	[Token(Token = "0x60002DD")]
	[Address(RVA = "0x1A8A3CC", Offset = "0x1A863CC", Length = "0x88")]
	private IEnumerator _0024bBUvTt(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD9308]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 40;
		obj4 = _1;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x60002DE")]
	[Address(RVA = "0x1A8B590", Offset = "0x1A87590", Length = "0x128")]
	private static string _0024KfdsNz(string _1)
	{
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		if (instance != null)
		{
			ConnectInterface eOSConnectInterface = instance.GetEOSConnectInterface();
			bool flag = eOSConnectInterface == null;
			bool flag2 = !flag;
			object obj = !flag2;
			string result = null;
			if (obj == null)
			{
				Utf8String productUserIdString = _1;
				ProductUserId productUserId = ProductUserId.FromString(productUserIdString);
				// not recovered: Method not found @1833880
				if ((object)eOSConnectInterface == null)
				{
					goto IL_0148;
				}
				CopyIdTokenOptions options = default;
				Result result2 = eOSConnectInterface.CopyIdToken(ref options, out var outIdToken);
				bool flag3 = result2 == Result.Success;
				object obj2 = !flag3;
				result = null;
				if (obj2 == null)
				{
					bool flag4 = (IdToken)outIdToken == (IdToken)(object)0;
					result = null;
					if (!flag4)
					{
						IdToken value = outIdToken.Value;
						result = (Utf8String)null;
					}
				}
			}
			return result;
		}
		goto IL_0148;
		IL_0148:
		return (string)(object)new NullReferenceException();
	}

	[IteratorStateMachine(typeof(_0024nCriwp))]
	[Token(Token = "0x60002DF")]
	[Address(RVA = "0x1A8AD24", Offset = "0x1A86D24", Length = "0x9C")]
	private IEnumerator _0024RzEwUY(string _1, string _2)
	{
		// not recovered: Unmanaged memory load: [3CD9330]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 40;
		obj4 = _1;
		// not recovered: Method not found @1833880
		object obj5 = obj2 + 48;
		obj5 = _2;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x60002E0")]
	[Address(RVA = "0x1A8B93C", Offset = "0x1A8793C", Length = "0xC0")]
	private void _0024PeIsvq(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD8258]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v62 @ X0_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v62 @ X0_v6+98]
		object obj4 = (nint)0 + (nint)80;
		// not recovered: Method not found @1833880
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v69 @ X8_v9+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v73 @ X8_v10+18]
		object obj7 = (nint)0 + (nint)1;
		_0024theTnG();
	}

	[Token(Token = "0x60002E1")]
	[Address(RVA = "0x1A8B9FC", Offset = "0x1A879FC", Length = "0x10C")]
	private void _0024theTnG()
	{
		// not recovered: Unmanaged memory load: [3CD8258]
		object obj = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		double num;
		if (!_0024eBNpgR)
		{
			num = 1142292480.0;
		}
		else
		{
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v106 @ X0_v9+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v131 @ X8_v11+60]
			num = (((nint)0 != 0) ? 1142292480.0 : 1114636288.0);
		}
		_0024qArujc = false;
		object obj4 = _0024pSLzKp - 6;
		bool flag = (nint)obj4 < 0;
		int num2 = _0024pSLzKp ^ 6;
		int num3 = _0024pSLzKp ^ obj4;
		int num4 = num2 & num3;
		bool flag2 = num4 < 0;
		bool flag3 = flag == flag2;
		object obj5 = !flag3;
		object obj6 = ~obj5;
		int num5 = ((obj6 != null) ? 6 : _0024pSLzKp);
		int num6 = _0024pSLzKp + 1;
		int num7 = 1 << num5;
		_0024pSLzKp = num6;
		double num8 = (double)num7 * 15.0;
		if (!(num < num8))
		{
			num = num8;
		}
		float num9 = realtimeSinceStartup + (float)num;
		_0024sIRjtq = num9;
	}

	[Token(Token = "0x60002E2")]
	[Address(RVA = "0x1DA7E14", Offset = "0x1DA3E14", Length = "0xC8")]
	private static T _0024PUtzuD<T>(string _1) where T : class
	{
		bool flag = string.IsNullOrEmpty(_1);
		bool flag2 = !flag;
		object obj = !flag2;
		T result = null;
		if (obj == null)
		{
			System.__Canon _Canon = JsonUtility.FromJson<System.__Canon>(_1);
			result = (T)(object)_Canon;
		}
		return result;
	}

	[IteratorStateMachine(typeof(_0024saNLxd))]
	[Token(Token = "0x60002E3")]
	[Address(RVA = "0x1A8BB08", Offset = "0x1A87B08", Length = "0xB8")]
	private IEnumerator _0024tpvgvN(string _1, string _2, string _3)
	{
		// not recovered: Unmanaged memory load: [3CD9340]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = this;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 40;
		obj4 = _1;
		// not recovered: Method not found @1833880
		object obj5 = obj2 + 48;
		obj5 = _2;
		// not recovered: Method not found @1833880
		object obj6 = obj2 + 56;
		obj6 = _3;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[IteratorStateMachine(typeof(_0024HdtHwr))]
	[Token(Token = "0x60002E4")]
	[Address(RVA = "0x1A8BBE8", Offset = "0x1A87BE8", Length = "0x6C")]
	private IEnumerator _0024sHEBWy(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD9348]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 40;
		obj3 = _1;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x60002E5")]
	[Address(RVA = "0x1A8BC7C", Offset = "0x1A87C7C", Length = "0xA8")]
	private unsafe static string _0024kfYswv(Error _1)
	{
		if (_1 != null)
		{
			int num = _1 + 16;
			string text = ((int*)num)->ToString();
			string text2 = _0024heeIMv._0024GSIWlx(136);
			return text + text2 + _1.Message;
		}
		return _0024heeIMv._0024GSIWlx(178);
	}

	[Token(Token = "0x60002E6")]
	[Address(RVA = "0x1A8BD24", Offset = "0x1A87D24", Length = "0x10")]
	public _0024SQNFQT()
	{
	}

	[Token(Token = "0x60002E7")]
	[Address(RVA = "0x1A8BD34", Offset = "0x1A87D34", Length = "0x98")]
	static _0024SQNFQT()
	{
		// not recovered: Unmanaged memory load: [3CD51A0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8258]
		object obj2 = 0;
		Dictionary<System.__Canon, float> dictionary = new Dictionary<System.__Canon, float>();
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v53 @ X8_v3+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v53 @ X8_v3+98]
		object obj5 = (nint)0 + (nint)48;
		// not recovered: Method not found @1833880
	}
}
