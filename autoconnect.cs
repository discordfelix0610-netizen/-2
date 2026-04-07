using System;
using System.IO;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading;
using SDG.Unturned;
using UnityEngine;

// Token: 0x020000CD RID: 205
public class autoconnect : MonoBehaviour
{
	// Token: 0x06000416 RID: 1046 RVA: 0x000399AC File Offset: 0x00037BAC
	[OnConnected]
	private static void DEmoOpkePROmWnXqkMSvsuxUl()
	{
		Provider.onClientDisconnected = (Provider.ClientDisconnected)Delegate.Combine(Provider.onClientDisconnected, new Provider.ClientDisconnected(autoconnect.D8ijbrfbVMNLKh87ZRvBrzfd9));
		autoconnect.DD1awprWF4qYsFDSPs5XpY0WI = CheatMain.DlP8uRZ0KvXVqDwE9uvJsE3KY.AddComponent<autoconnect>();
		autoconnect.DetlLZQJupCDLluJ1cDYcrhxD = Marshal.AllocHGlobal(65535);
	}

	// Token: 0x06000417 RID: 1047 RVA: 0x000399F8 File Offset: 0x00037BF8
	private void Awake()
	{
		autoconnect.DD1awprWF4qYsFDSPs5XpY0WI = this;
		base.enabled = false;
		bool flag = !File.Exists(Application.dataPath + "/autoconnectinfo.txt") || File.ReadAllText(Application.dataPath + "/autoconnectinfo.txt") == "185.228.234.122";
		if (flag)
		{
			File.WriteAllText(Application.dataPath + "/autoconnectinfo.txt", "185.159.129.37");
		}
		bool flag2 = File.Exists(Application.dataPath + "/autoconnectinfo.txt");
		if (flag2)
		{
			autoconnect.DgHU5q4i7KRIg5W1W40WCTcFr = File.ReadAllText(Application.dataPath + "/autoconnectinfo.txt");
			autoconnect.D7Z4z6yHQrrUqTW0dEy40h2Sr();
		}
	}

	// Token: 0x06000418 RID: 1048 RVA: 0x00039AA4 File Offset: 0x00037CA4
	public static void D8ijbrfbVMNLKh87ZRvBrzfd9()
	{
		BEBypassOptions.currentRejectedPacketsCount = 0;
		bool d5QEAxryLpZ14YonrMvJ0uPGX = autoconnect.D5QEAxryLpZ14YonrMvJ0uPGX;
		if (d5QEAxryLpZ14YonrMvJ0uPGX)
		{
			autoconnect.DohaCpl54I9eMg5nN3CO6jTqi(new D4soAwnVvYcjgFUTr60bhekNa(Dk7SuehtDmID08XeLvHhpiSb2.StopBE));
		}
	}

	// Token: 0x06000419 RID: 1049 RVA: 0x00039AD0 File Offset: 0x00037CD0
	public static void D7Z4z6yHQrrUqTW0dEy40h2Sr()
	{
		autoconnect.D5rEiNRg6kXsu9jAi48NPOqdk = "Connecting";
		Thread thread = new Thread(new ThreadStart(autoconnect.D0Yv7ySsO0RtqaZ7OefPkZh3H));
		thread.Start();
	}

	// Token: 0x0600041A RID: 1050 RVA: 0x00039B04 File Offset: 0x00037D04
	public static void D0Yv7ySsO0RtqaZ7OefPkZh3H()
	{
		autoconnect.DBI1zFiaGOMhvvfoj77T7UQf0 = new Socket(SocketType.Stream, ProtocolType.Tcp)
		{
			SendBufferSize = 65535,
			ReceiveBufferSize = 65535,
			NoDelay = true
		};
		try
		{
			autoconnect.DBI1zFiaGOMhvvfoj77T7UQf0.Connect(autoconnect.DgHU5q4i7KRIg5W1W40WCTcFr, int.Parse(autoconnect.DO3Z9aM5sNF0d6tZ6vYgtgAI4));
			autoconnect.D5QEAxryLpZ14YonrMvJ0uPGX = true;
			autoconnect.D5rEiNRg6kXsu9jAi48NPOqdk = "Connected";
			autoconnect.DD1awprWF4qYsFDSPs5XpY0WI.enabled = true;
		}
		catch
		{
			autoconnect.D5rEiNRg6kXsu9jAi48NPOqdk = "Disconnected";
		}
	}

	// Token: 0x0600041B RID: 1051 RVA: 0x00039B98 File Offset: 0x00037D98
	private void Update()
	{
		try
		{
			bool flag = autoconnect.DUdeoTqRNkeu38YgNo9IbVLHe != 0 && autoconnect.DBI1zFiaGOMhvvfoj77T7UQf0.Available >= (int)autoconnect.DUdeoTqRNkeu38YgNo9IbVLHe;
			if (flag)
			{
				byte[] array = new byte[(int)autoconnect.DUdeoTqRNkeu38YgNo9IbVLHe];
				autoconnect.DBI1zFiaGOMhvvfoj77T7UQf0.Receive(array, (int)autoconnect.DUdeoTqRNkeu38YgNo9IbVLHe, SocketFlags.None);
				autoconnect.D8hySDCGoH69p7fYaah8hmy3d(0, array);
				autoconnect.DUdeoTqRNkeu38YgNo9IbVLHe = 0;
			}
			else
			{
				bool flag2 = autoconnect.DUdeoTqRNkeu38YgNo9IbVLHe > 0;
				if (flag2)
				{
					return;
				}
			}
			bool flag3 = autoconnect.DBI1zFiaGOMhvvfoj77T7UQf0.Available >= 2;
			if (flag3)
			{
				bool flag5;
				do
				{
					autoconnect.DBI1zFiaGOMhvvfoj77T7UQf0.Receive(autoconnect.DMXm35aK0QaaWvuPSa6d0ihIB, 2, SocketFlags.None);
					autoconnect.DUdeoTqRNkeu38YgNo9IbVLHe = BitConverter.ToUInt16(autoconnect.DMXm35aK0QaaWvuPSa6d0ihIB, 0);
					bool flag4 = autoconnect.DUdeoTqRNkeu38YgNo9IbVLHe > 0 && (int)autoconnect.DUdeoTqRNkeu38YgNo9IbVLHe <= autoconnect.DBI1zFiaGOMhvvfoj77T7UQf0.Available;
					if (!flag4)
					{
						break;
					}
					byte[] array2 = new byte[(int)autoconnect.DUdeoTqRNkeu38YgNo9IbVLHe];
					autoconnect.DBI1zFiaGOMhvvfoj77T7UQf0.Receive(array2, (int)autoconnect.DUdeoTqRNkeu38YgNo9IbVLHe, SocketFlags.None);
					autoconnect.D8hySDCGoH69p7fYaah8hmy3d(0, array2);
					autoconnect.DUdeoTqRNkeu38YgNo9IbVLHe = 0;
					flag5 = (autoconnect.DBI1zFiaGOMhvvfoj77T7UQf0.Available < 2);
				}
				while (!flag5);
			}
			autoconnect.DsKc0x0ZnxMON3XsPXswLuSuk += Time.deltaTime;
			bool flag6 = autoconnect.DsKc0x0ZnxMON3XsPXswLuSuk > 1f;
			if (flag6)
			{
				autoconnect.DsKc0x0ZnxMON3XsPXswLuSuk = 0f;
				autoconnect.DohaCpl54I9eMg5nN3CO6jTqi(new D4soAwnVvYcjgFUTr60bhekNa(Dk7SuehtDmID08XeLvHhpiSb2.Ping));
			}
		}
		catch
		{
			autoconnect.DBI1zFiaGOMhvvfoj77T7UQf0.Dispose();
			autoconnect.DBI1zFiaGOMhvvfoj77T7UQf0 = null;
			autoconnect.D5QEAxryLpZ14YonrMvJ0uPGX = false;
			autoconnect.D5rEiNRg6kXsu9jAi48NPOqdk = "Disconnected";
			autoconnect.DD1awprWF4qYsFDSPs5XpY0WI.enabled = false;
		}
	}

	// Token: 0x0600041C RID: 1052 RVA: 0x00039D4C File Offset: 0x00037F4C
	public static void D8hySDCGoH69p7fYaah8hmy3d(int playerId, byte[] data)
	{
		NetReader netReader = new NetReader(data);
		switch (netReader.DYMN66nFPqT69yrD3lc0BMvsW())
		{
		case Dk7SuehtDmID08XeLvHhpiSb2.Ping:
			autoconnect.DGapA96bcu1qQnNiL0xnqLCEM++;
			break;
		case Dk7SuehtDmID08XeLvHhpiSb2.BEPacket:
			autoconnect.DHy2coEYSNEWN7FP52eYsfoKS(netReader);
			break;
		case Dk7SuehtDmID08XeLvHhpiSb2.BEStartState:
			autoconnect.Dlk0O9c6aulYl6VcDynpQGPKZ(netReader);
			break;
		case Dk7SuehtDmID08XeLvHhpiSb2.BEMessage:
			BEBypassOptions.beLogs.Add("[BattlEye] " + netReader.DXPYodJ7aHxG0xi5YWau4aAiO());
			break;
		}
	}

	// Token: 0x0600041D RID: 1053 RVA: 0x00039DCC File Offset: 0x00037FCC
	public static void DohaCpl54I9eMg5nN3CO6jTqi(D4soAwnVvYcjgFUTr60bhekNa writer)
	{
		byte[] bytes = BitConverter.GetBytes((ushort)writer.Dsekrgzy98p7aJ9OnzCKjfiOU.Count);
		autoconnect.DBI1zFiaGOMhvvfoj77T7UQf0.Send(bytes, 2, SocketFlags.None);
		autoconnect.DBI1zFiaGOMhvvfoj77T7UQf0.Send(writer.Dsekrgzy98p7aJ9OnzCKjfiOU.ToArray(), writer.Dsekrgzy98p7aJ9OnzCKjfiOU.Count, SocketFlags.None);
	}

	// Token: 0x0600041E RID: 1054 RVA: 0x00039E1C File Offset: 0x0003801C
	public static void DHy2coEYSNEWN7FP52eYsfoKS(NetReader reader)
	{
		/*
An exception occurred when decompiling this method (0600041E)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void autoconnect::DHy2coEYSNEWN7FP52eYsfoKS(NetReader)

 ---> System.NullReferenceException: Object reference not set to an instance of an object.
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.IntroducePropertyAccessInstructions(ILExpression expr, ILExpression parentExpr, Int32 posInParent) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1589
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.IntroducePropertyAccessInstructions(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1579
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 244
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 88
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 92
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x0600041F RID: 1055 RVA: 0x00039E4C File Offset: 0x0003804C
	public static void Dlk0O9c6aulYl6VcDynpQGPKZ(NetReader reader)
	{
		bool flag = !reader.D4mFXIBCMfyd2AM67fB00vZA5();
		if (flag)
		{
			Provider._connectionFailureInfo = 4;
			DGniMVCrTEzsxwx1s0xbKwSDy.DfTeQfcqUTdmuM9lkjqlmYIfk(typeof(Provider), "_connectionFailureReason", null, reader.DXPYodJ7aHxG0xi5YWau4aAiO());
			UnturnedLog.error(Provider.connectionFailureReason);
			Provider.RequestDisconnect(reader.DXPYodJ7aHxG0xi5YWau4aAiO());
			BEBypassOptions.beLogs.Add("[BEState] Recieved negative reaction");
		}
		else
		{
			BEBypassOptions.beLogs.Add("[BEState] Recieved positive reaction");
		}
	}

	// Token: 0x06000420 RID: 1056 RVA: 0x00005FEF File Offset: 0x000041EF
	public static void DP823qXSVtMZlrDmNf2CU2Yd4()
	{
		autoconnect.DBI1zFiaGOMhvvfoj77T7UQf0.Dispose();
		autoconnect.DBI1zFiaGOMhvvfoj77T7UQf0 = null;
		autoconnect.D5QEAxryLpZ14YonrMvJ0uPGX = false;
		autoconnect.D5rEiNRg6kXsu9jAi48NPOqdk = "Disconnected";
		autoconnect.DD1awprWF4qYsFDSPs5XpY0WI.enabled = false;
	}

	// Token: 0x04000414 RID: 1044
	public static autoconnect DD1awprWF4qYsFDSPs5XpY0WI;

	// Token: 0x04000415 RID: 1045
	public static Socket DBI1zFiaGOMhvvfoj77T7UQf0;

	// Token: 0x04000416 RID: 1046
	public static ushort DUdeoTqRNkeu38YgNo9IbVLHe = 0;

	// Token: 0x04000417 RID: 1047
	public static int DGapA96bcu1qQnNiL0xnqLCEM = 0;

	// Token: 0x04000418 RID: 1048
	public static byte[] DMXm35aK0QaaWvuPSa6d0ihIB = new byte[2];

	// Token: 0x04000419 RID: 1049
	public static string DgHU5q4i7KRIg5W1W40WCTcFr = "127.0.0.1";

	// Token: 0x0400041A RID: 1050
	public static string DO3Z9aM5sNF0d6tZ6vYgtgAI4 = "38391";

	// Token: 0x0400041B RID: 1051
	public static string D5rEiNRg6kXsu9jAi48NPOqdk = "Disconnected";

	// Token: 0x0400041C RID: 1052
	public static float DsKc0x0ZnxMON3XsPXswLuSuk = 0f;

	// Token: 0x0400041D RID: 1053
	public static bool D5QEAxryLpZ14YonrMvJ0uPGX = false;

	// Token: 0x0400041E RID: 1054
	public static IntPtr DetlLZQJupCDLluJ1cDYcrhxD;
}
