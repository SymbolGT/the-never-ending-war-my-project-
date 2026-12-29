using System;
using System.Collections.Generic;
using System.Threading;
using Cpp2ILInjected;

namespace PlayEveryWare.Common.Extensions;

[Token(Token = "0x2000009")]
public static class ListExtensions
{
	[Token(Token = "0x200000A")]
	private static class ThreadSafeRandom
	{
		[Token(Token = "0x4000011")]
		private static readonly ThreadLocal<Random> threadLocalRandom;

		[Token(Token = "0x17000002")]
		public static Random Instance
		{
			[Token(Token = "0x6000020")]
			[Address(RVA = "0x1BD310C", Offset = "0x1BCF10C", Length = "0x78")]
			get
			{
				return null;
			}
		}
	}

	[Token(Token = "0x600001F")]
	[Address(RVA = "0x1F2B064", Offset = "0x1F27064", Length = "0x608")]
	public static void Shuffle<T>(this IList<T> list)
	{
	}
}
