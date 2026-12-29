using System;
using System.Runtime.InteropServices;
using System.Text;

namespace PlayEveryWare.EpicOnlineServices;

[StructLayout((LayoutKind)0, Pack = 8, Size = 16)]
[Token(Token = "0x200007C")]
internal struct SteamInternal : IDisposable
{
	[Token(Token = "0x4000150")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	public int ApiVersion;

	[Token(Token = "0x4000151")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
	public IntPtr m_OverrideLibraryPath;

	[Token(Token = "0x17000037")]
	public string OverrideLibraryPath
	{
		[Token(Token = "0x600025F")]
		[Address(RVA = "0x1BE8C3C", Offset = "0x1BE4C3C", Length = "0xE4")]
		set
		{
			if (m_OverrideLibraryPath != (IntPtr)0)
			{
				Marshal.FreeHGlobal(m_OverrideLibraryPath);
			}
			if (value != null)
			{
				Encoding uTF = Encoding.UTF8;
				nint num = (nint)uTF;
				// not recovered: Indirect call: [v92 @ X8_v3 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
				bool flag = m_OverrideLibraryPath == (IntPtr)0;
				object obj = !flag;
				if (obj == null)
				{
				}
				byte[] array = default;
				int cb = array.Length + 1;
				Marshal.Copy(array, 0, m_OverrideLibraryPath = Marshal.AllocCoTaskMem(cb), array.Length);
				Marshal.WriteByte(m_OverrideLibraryPath, array.Length, 0);
			}
			else
			{
				m_OverrideLibraryPath = (IntPtr)0;
			}
		}
	}

	[Token(Token = "0x6000260")]
	[Address(RVA = "0x1BE8D20", Offset = "0x1BE4D20", Length = "0x3C")]
	public void Dispose()
	{
		if (m_OverrideLibraryPath != (IntPtr)0)
		{
			Marshal.FreeHGlobal(m_OverrideLibraryPath);
		}
	}
}
