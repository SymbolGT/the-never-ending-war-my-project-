using System;

namespace PlayEveryWare.Common;

[Token(Token = "0x2000005")]
public static class VersionUtility
{
	[Token(Token = "0x6000018")]
	[Address(RVA = "0x1BD26D8", Offset = "0x1BCE6D8", Length = "0x88")]
	public static bool AreVersionsEqual(Version v1, Version v2)
	{
		bool flag = (object)v1 == null;
		if ((object)v2 == null && (object)v2 != null)
		{
			if (v1._Major == v2._Major && v1._Minor == v2._Minor)
			{
				object obj = v1._Build + 1;
				if (obj != null)
				{
					if (v1._Build == v2._Build)
					{
						goto IL_0122;
					}
				}
				else
				{
					object obj2 = v2._Build + 1;
					bool flag2 = obj2 == null;
					object obj3 = !flag2;
					if (obj3 == null)
					{
						goto IL_0122;
					}
				}
			}
			goto IL_01b9;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0122:
		object obj4 = v1._Revision + 1;
		if (obj4 != null)
		{
			if (v1._Revision == v2._Revision)
			{
				goto IL_017b;
			}
		}
		else
		{
			object obj5 = v2._Revision + 1;
			if (obj5 == null)
			{
				goto IL_017b;
			}
		}
		goto IL_01b9;
		IL_01b9:
		return false;
		IL_017b:
		return true;
	}
}
