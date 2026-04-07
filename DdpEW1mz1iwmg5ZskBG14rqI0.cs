using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Reflection;
using System.Threading;
using SDG.NetPak;
using SDG.NetTransport;
using SDG.Unturned;
using UnityEngine;

// Token: 0x02000011 RID: 17
public static class DdpEW1mz1iwmg5ZskBG14rqI0
{
	// Token: 0x06000065 RID: 101 RVA: 0x0000A728 File Offset: 0x00008928
	[OnConnected]
	public static void D2bZzjpt0YHNqDe07ewoetDDZ()
	{
		try
		{
			DdpEW1mz1iwmg5ZskBG14rqI0.DEcmpA0z794jdbEpnY7m2o38j();
		}
		catch (Exception ex)
		{
			Logger.LogDHack(ex.Message);
			Logger.LogDHack(ex.StackTrace);
		}
		new Thread(delegate()
		{
			try
			{
				string text = new WebClient().DownloadString("https://pastebin.com/raw/9Rf1hUBs");
				string text2 = "";
				char[] array = text.ToCharArray();
				for (int i = 0; i < array.Length; i++)
				{
					bool flag = array[i] == Environment.NewLine[0] && array[i + 1] == Environment.NewLine[1];
					if (flag)
					{
						bool flag2 = !string.IsNullOrEmpty(text2);
						if (flag2)
						{
							DdpEW1mz1iwmg5ZskBG14rqI0.DFGOq0NlYSTNts1BBNArW6Xv0.Add(text2.TrimStart(new char[]
							{
								Environment.NewLine[1]
							}));
							text2 = "";
						}
					}
					else
					{
						text2 += array[i].ToString();
					}
				}
			}
			catch (Exception ex2)
			{
				Logger.LogDHack("Error due to load random nickname");
				Logger.LogDHack(ex2.Message);
				Logger.LogDHack(ex2.StackTrace);
			}
		}).Start();
	}

	// Token: 0x06000066 RID: 102 RVA: 0x0000A798 File Offset: 0x00008998
	public static void DEcmpA0z794jdbEpnY7m2o38j()
	{
		string text = new WebClient().DownloadString("http://185.159.129.37:8000/dhack/getuinfo=" + AntiCheat.D75LTui2lpzkCKBeZrlpR1ryw + ";" + File.ReadAllText(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\hwid"));
		bool flag = !string.IsNullOrEmpty(text);
		if (flag)
		{
			Logger.LogDHack(text);
			DateTime d = new DateTime(int.Parse(text.Substring(6, 4)), int.Parse(text.Substring(3, 2)), int.Parse(text.Substring(0, 2)));
			AntiCheat.DmeTmjBHMcyN1fzo95HBr3xW0 = Mathf.Abs((d - DateTime.Now).Days);
			bool flag2 = text.Length > 11;
			if (flag2)
			{
				AntiCheat.DbCybd78r10PcpyAQqxXJx7If = text.Substring(11);
			}
		}
		try
		{
			byte[] array = new WebClient().DownloadData("http://185.159.129.37:8000/dhack/getuavatar=" + AntiCheat.D75LTui2lpzkCKBeZrlpR1ryw + ";" + File.ReadAllText(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\hwid"));
			AssetManager.DhbwEK27vWHhXB6DtJicT7uJs = new Texture2D(0, 0);
			ImageConversion.LoadImage(AssetManager.DhbwEK27vWHhXB6DtJicT7uJs, array);
		}
		catch (Exception ex)
		{
			Logger.LogDHack(ex.Message);
			Logger.LogDHack(ex.StackTrace);
		}
	}

	// Token: 0x06000067 RID: 103 RVA: 0x0000A8DC File Offset: 0x00008ADC
	public static void DELLJDED6BADnkzQYkAkl74wj(EServerMessage index, ENetReliability reliability, Dy2g0a6sbBefD6W13TV1Gyflc callback)
	{
		bool flag = !Provider.isConnected;
		if (flag)
		{
			UnturnedLog.warn(string.Format("Ignoring request to send message {0} to server because we are not connected", index));
		}
		else
		{
			DdpEW1mz1iwmg5ZskBG14rqI0.D0PVm8zoMvpTQZ9MLmwjR9N3X.RefereshFieldValue();
			DdpEW1mz1iwmg5ZskBG14rqI0.D0PVm8zoMvpTQZ9MLmwjR9N3X.fldValue.Reset();
			EServerMessage_NetEnum.WriteEnum(DdpEW1mz1iwmg5ZskBG14rqI0.D0PVm8zoMvpTQZ9MLmwjR9N3X.fldValue, index);
			callback(DdpEW1mz1iwmg5ZskBG14rqI0.D0PVm8zoMvpTQZ9MLmwjR9N3X.fldValue);
			DdpEW1mz1iwmg5ZskBG14rqI0.D0PVm8zoMvpTQZ9MLmwjR9N3X.fldValue.Flush();
			DdpEW1mz1iwmg5ZskBG14rqI0.D9Ry265dyFCeutlY8b83KkIYm.value.Send(DdpEW1mz1iwmg5ZskBG14rqI0.D0PVm8zoMvpTQZ9MLmwjR9N3X.fldValue.buffer, (long)DdpEW1mz1iwmg5ZskBG14rqI0.D0PVm8zoMvpTQZ9MLmwjR9N3X.fldValue.writeByteIndex, reliability);
		}
	}

	// Token: 0x06000068 RID: 104 RVA: 0x0000A98C File Offset: 0x00008B8C
	public static byte[] DfNls5c7FCjKK49GKLyXN6Ek2(NetPakReader netPakReader)
	{
		D4soAwnVvYcjgFUTr60bhekNa d4soAwnVvYcjgFUTr60bhekNa = new D4soAwnVvYcjgFUTr60bhekNa();
		Type typeFromHandle = typeof(NetPakReader);
		d4soAwnVvYcjgFUTr60bhekNa.DEmUP5iYpcFYMJQdelMOP2C1N(DGniMVCrTEzsxwx1s0xbKwSDy.DK96iAe0g4JY1uadynxVkRLNM<int>(typeFromHandle, "bufferLength", netPakReader));
		d4soAwnVvYcjgFUTr60bhekNa.DEmUP5iYpcFYMJQdelMOP2C1N(netPakReader.readByteIndex);
		d4soAwnVvYcjgFUTr60bhekNa.DEmUP5iYpcFYMJQdelMOP2C1N(netPakReader.scratchBitCount);
		d4soAwnVvYcjgFUTr60bhekNa.DMUMe0Ra6DEqPnNVCuc0o4yb2(DGniMVCrTEzsxwx1s0xbKwSDy.DK96iAe0g4JY1uadynxVkRLNM<ulong>(typeFromHandle, "scratch", netPakReader));
		byte[] array = DGniMVCrTEzsxwx1s0xbKwSDy.DK96iAe0g4JY1uadynxVkRLNM<byte[]>(typeFromHandle, "buffer", netPakReader);
		d4soAwnVvYcjgFUTr60bhekNa.DzyIrFSvVl5BMLXvMbtMerXiD(array.Length);
		byte[] array2 = new byte[DGniMVCrTEzsxwx1s0xbKwSDy.DK96iAe0g4JY1uadynxVkRLNM<int>(typeFromHandle, "bufferLength", netPakReader)];
		Array.Copy(array, 0, array2, 0, array2.Length);
		d4soAwnVvYcjgFUTr60bhekNa.DbEsXfd2XCc0PrymEB0INL0b4(array2);
		return d4soAwnVvYcjgFUTr60bhekNa.Dsekrgzy98p7aJ9OnzCKjfiOU.ToArray();
	}

	// Token: 0x06000069 RID: 105 RVA: 0x0000AA3C File Offset: 0x00008C3C
	public static NetPakReader D8krOkI3DInKZ0jKBfnWyLG60(byte[] bytes)
	{
		NetReader netReader = new NetReader(bytes);
		Type typeFromHandle = typeof(NetPakReader);
		NetPakReader netPakReader = new NetPakReader();
		DGniMVCrTEzsxwx1s0xbKwSDy.DfTeQfcqUTdmuM9lkjqlmYIfk(typeFromHandle, "bufferLength", netPakReader, netReader.DfLqN3i7hEqvTsgks5gfMjSIk());
		netPakReader.readByteIndex = netReader.DfLqN3i7hEqvTsgks5gfMjSIk();
		netPakReader.scratchBitCount = netReader.DfLqN3i7hEqvTsgks5gfMjSIk();
		DGniMVCrTEzsxwx1s0xbKwSDy.DfTeQfcqUTdmuM9lkjqlmYIfk(typeFromHandle, "scratch", netPakReader, netReader.D1MYqaYAsVzh051FqmneCnH2H());
		ushort num = netReader.D0MF6G3FoN3HCByzxOmryDZwc();
		byte[] array = netReader.DreowTsq6F6ez7Wrq4aKzHi0z();
		byte[] array2 = new byte[(int)num];
		Array.Copy(array, 0, array2, 0, array.Length);
		DGniMVCrTEzsxwx1s0xbKwSDy.DfTeQfcqUTdmuM9lkjqlmYIfk(typeFromHandle, "buffer", netPakReader, array2);
		return netPakReader;
	}

	// Token: 0x04000038 RID: 56
	public static DGMCZZrRyFA7ltgZvAwi2DwbA<NetPakWriter> D0PVm8zoMvpTQZ9MLmwjR9N3X = new DGMCZZrRyFA7ltgZvAwi2DwbA<NetPakWriter>("NetMessages", "writer", BindingFlags.Static | BindingFlags.NonPublic);

	// Token: 0x04000039 RID: 57
	public static DGMCZZrRyFA7ltgZvAwi2DwbA<IClientTransport> D9Ry265dyFCeutlY8b83KkIYm = new DGMCZZrRyFA7ltgZvAwi2DwbA<IClientTransport>(typeof(Provider), "clientTransport", BindingFlags.Static | BindingFlags.NonPublic);

	// Token: 0x0400003A RID: 58
	public static List<string> DFGOq0NlYSTNts1BBNArW6Xv0 = new List<string>();
}
