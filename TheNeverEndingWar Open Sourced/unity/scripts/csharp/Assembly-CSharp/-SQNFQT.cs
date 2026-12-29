using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Oculus.Platform;
using Oculus.Platform.Models;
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
		}

		[Token(Token = "0x60002F3")]
		[Address(RVA = "0x1A8BF00", Offset = "0x1A87F00", Length = "0xEC")]
		internal void _0024zRtdKq(Message<string> _1)
		{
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
				return null;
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
				return null;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x60002F4")]
		[Address(RVA = "0x1A8B914", Offset = "0x1A87914", Length = "0x28")]
		public _0024nCriwp(int _1)
		{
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
		private bool MoveNext()
		{
			return false;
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
				return null;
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
				return null;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x60002FA")]
		[Address(RVA = "0x1A8BC54", Offset = "0x1A87C54", Length = "0x28")]
		public _0024HdtHwr(int _1)
		{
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
			return false;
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
				return null;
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
				return null;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6000300")]
		[Address(RVA = "0x1A8B8EC", Offset = "0x1A878EC", Length = "0x28")]
		public _0024znZxFM(int _1)
		{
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
			return false;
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
				return null;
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
				return null;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6000306")]
		[Address(RVA = "0x1A8BBC0", Offset = "0x1A87BC0", Length = "0x28")]
		public _0024saNLxd(int _1)
		{
		}

		[DebuggerHidden]
		[Token(Token = "0x6000307")]
		[Address(RVA = "0x1A8DBFC", Offset = "0x1A89BFC", Length = "0x1C")]
		private void _0024tVqikQ()
		{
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
			return false;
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
		}

		[DebuggerHidden]
		[Token(Token = "0x600030B")]
		[Address(RVA = "0x1A8E0E0", Offset = "0x1A8A0E0", Length = "0x38")]
		private void _0024NVjZrY()
		{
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
				return null;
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
				return null;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x600030D")]
		[Address(RVA = "0x1A8B770", Offset = "0x1A87770", Length = "0x28")]
		public _0024TeRlCa(int _1)
		{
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
			return false;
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
				return null;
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
				return null;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6000313")]
		[Address(RVA = "0x1A8B6E0", Offset = "0x1A876E0", Length = "0x28")]
		public _0024BICpun(int _1)
		{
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
			return false;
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
				return null;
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
				return null;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6000319")]
		[Address(RVA = "0x1A8B6B8", Offset = "0x1A876B8", Length = "0x28")]
		public _0024iEDFeV(int _1)
		{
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
	private float _0024sIRjtq;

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
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x60002BA")]
		[Address(RVA = "0x1A88BB0", Offset = "0x1A84BB0", Length = "0x68")]
		private set
		{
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
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x60002BC")]
		[Address(RVA = "0x1A88C70", Offset = "0x1A84C70", Length = "0x68")]
		private set
		{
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
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x60002BE")]
		[Address(RVA = "0x1A88D30", Offset = "0x1A84D30", Length = "0x68")]
		private set
		{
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
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x60002C0")]
		[Address(RVA = "0x1A88DF0", Offset = "0x1A84DF0", Length = "0x68")]
		private set
		{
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
			return 0L;
		}
		[CompilerGenerated]
		[Token(Token = "0x60002C2")]
		[Address(RVA = "0x1A88EB0", Offset = "0x1A84EB0", Length = "0x5C")]
		private set
		{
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
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x60002C4")]
		[Address(RVA = "0x1A88F64", Offset = "0x1A84F64", Length = "0x60")]
		private set
		{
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
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x60002C6")]
		[Address(RVA = "0x1A8901C", Offset = "0x1A8501C", Length = "0x60")]
		private set
		{
		}
	}

	[Token(Token = "0x17000058")]
	public static bool _0024OrCBuW
	{
		[Token(Token = "0x60002C7")]
		[Address(RVA = "0x1A8907C", Offset = "0x1A8507C", Length = "0xC8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000059")]
	public static bool _0024IVYkWz
	{
		[Token(Token = "0x60002C8")]
		[Address(RVA = "0x1A89144", Offset = "0x1A85144", Length = "0xE0")]
		get
		{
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
			return false;
		}
	}

	[Token(Token = "0x1700005B")]
	public static bool _0024eBNpgR
	{
		[Token(Token = "0x60002CA")]
		[Address(RVA = "0x1A892F4", Offset = "0x1A852F4", Length = "0xB8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x1700005C")]
	public static bool _0024vnTxuA
	{
		[Token(Token = "0x60002CB")]
		[Address(RVA = "0x1A894B8", Offset = "0x1A854B8", Length = "0x10C")]
		get
		{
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
			return false;
		}
	}

	[Token(Token = "0x1700005E")]
	public static bool _0024FWzkhM
	{
		[Token(Token = "0x60002CD")]
		[Address(RVA = "0x1A893AC", Offset = "0x1A853AC", Length = "0x10C")]
		get
		{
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
			return null;
		}
	}

	[Token(Token = "0x60002CE")]
	[Address(RVA = "0x1A8968C", Offset = "0x1A8568C", Length = "0x388")]
	public static void _0024wxKxiN()
	{
	}

	[Token(Token = "0x60002CF")]
	[Address(RVA = "0x1A89D50", Offset = "0x1A85D50", Length = "0x160")]
	public static void _0024NoumCn()
	{
	}

	[Token(Token = "0x60002D0")]
	[Address(RVA = "0x1A89EB0", Offset = "0x1A85EB0", Length = "0x380")]
	private void Update()
	{
	}

	[Token(Token = "0x60002D1")]
	[Address(RVA = "0x1A8ADC0", Offset = "0x1A86DC0", Length = "0x5C")]
	public static void _0024jkGHfV()
	{
	}

	[Token(Token = "0x60002D2")]
	[Address(RVA = "0x1A8AE1C", Offset = "0x1A86E1C", Length = "0x128")]
	private void OnApplicationPause(bool _1)
	{
	}

	[Token(Token = "0x60002D3")]
	[Address(RVA = "0x1A8AFB0", Offset = "0x1A86FB0", Length = "0xE8")]
	public static bool _0024VZBShi(string _1)
	{
		return false;
	}

	[Token(Token = "0x60002D4")]
	[Address(RVA = "0x1A8B098", Offset = "0x1A87098", Length = "0x2A4")]
	public static bool _0024wTyKFh(out int _1, out string _2)
	{
		_1 = default;
		_2 = null;
		return false;
	}

	[Token(Token = "0x60002D6")]
	[Address(RVA = "0x1A8B484", Offset = "0x1A87484", Length = "0x10C")]
	private static void _0024gBEMuS(string[] _1)
	{
	}

	[Token(Token = "0x60002D7")]
	[Address(RVA = "0x1A8A230", Offset = "0x1A86230", Length = "0x114")]
	private static string _0024zkzHNj()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_0024iEDFeV))]
	[Token(Token = "0x60002D8")]
	[Address(RVA = "0x1A8AC9C", Offset = "0x1A86C9C", Length = "0x88")]
	private IEnumerator _0024LzKpyf(string _1)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_0024BICpun))]
	[Token(Token = "0x60002D9")]
	[Address(RVA = "0x1A8A994", Offset = "0x1A86994", Length = "0x88")]
	private IEnumerator _0024QFsBRu(string _1)
	{
		return null;
	}

	[Token(Token = "0x60002DA")]
	[Address(RVA = "0x1A8B708", Offset = "0x1A87708", Length = "0x68")]
	public static void _0024WOsIow(string _1)
	{
	}

	[IteratorStateMachine(typeof(_0024TeRlCa))]
	[Token(Token = "0x60002DB")]
	[Address(RVA = "0x1A8A344", Offset = "0x1A86344", Length = "0x88")]
	private IEnumerator _0024CJAbDF(string _1)
	{
		return null;
	}

	[Token(Token = "0x60002DC")]
	[Address(RVA = "0x1A8B798", Offset = "0x1A87798", Length = "0x14C")]
	public static bool _0024QbrEcw(string _1, string _2, Badge _3, Action<string> _4)
	{
		return false;
	}

	[IteratorStateMachine(typeof(_0024znZxFM))]
	[Token(Token = "0x60002DD")]
	[Address(RVA = "0x1A8A3CC", Offset = "0x1A863CC", Length = "0x88")]
	private IEnumerator _0024bBUvTt(string _1)
	{
		return null;
	}

	[Token(Token = "0x60002DE")]
	[Address(RVA = "0x1A8B590", Offset = "0x1A87590", Length = "0x128")]
	private static string _0024KfdsNz(string _1)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_0024nCriwp))]
	[Token(Token = "0x60002DF")]
	[Address(RVA = "0x1A8AD24", Offset = "0x1A86D24", Length = "0x9C")]
	private IEnumerator _0024RzEwUY(string _1, string _2)
	{
		return null;
	}

	[Token(Token = "0x60002E0")]
	[Address(RVA = "0x1A8B93C", Offset = "0x1A8793C", Length = "0xC0")]
	private void _0024PeIsvq(string _1)
	{
	}

	[Token(Token = "0x60002E1")]
	[Address(RVA = "0x1A8B9FC", Offset = "0x1A879FC", Length = "0x10C")]
	private void _0024theTnG()
	{
	}

	[Token(Token = "0x60002E2")]
	[Address(RVA = "0x1DA7E14", Offset = "0x1DA3E14", Length = "0xC8")]
	private static T _0024PUtzuD<T>(string _1) where T : class
	{
		return null;
	}

	[IteratorStateMachine(typeof(_0024saNLxd))]
	[Token(Token = "0x60002E3")]
	[Address(RVA = "0x1A8BB08", Offset = "0x1A87B08", Length = "0xB8")]
	private IEnumerator _0024tpvgvN(string _1, string _2, string _3)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_0024HdtHwr))]
	[Token(Token = "0x60002E4")]
	[Address(RVA = "0x1A8BBE8", Offset = "0x1A87BE8", Length = "0x6C")]
	private IEnumerator _0024sHEBWy(string _1)
	{
		return null;
	}

	[Token(Token = "0x60002E5")]
	[Address(RVA = "0x1A8BC7C", Offset = "0x1A87C7C", Length = "0xA8")]
	private static string _0024kfYswv(Error _1)
	{
		return null;
	}

	[Token(Token = "0x60002E6")]
	[Address(RVA = "0x1A8BD24", Offset = "0x1A87D24", Length = "0x10")]
	public _0024SQNFQT()
	{
	}
}
