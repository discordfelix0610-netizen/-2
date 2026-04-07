using System;
using System.Collections.Generic;
using System.Reflection;
using SDG.Unturned;

// Token: 0x02000095 RID: 149
public class D9BkkWuStZkNL0K7BICZvAef2
{
	// Token: 0x060002B7 RID: 695 RVA: 0x00023864 File Offset: 0x00021A64
	public static void Dz42wFue3VVNB7trlUcn6hpQS()
	{
		D9BkkWuStZkNL0K7BICZvAef2.D9xFM0PH9ZgrRlbccP5Czbms9.Clear();
		D9BkkWuStZkNL0K7BICZvAef2.D313NbeEQ9vDuG3nVye7gOeMw.Clear();
		D9BkkWuStZkNL0K7BICZvAef2.DU6eEXO7EETspvY4UCzj8GBBG.Clear();
		D9BkkWuStZkNL0K7BICZvAef2.DjFbmbNwxq0KYmO3KMZD3aube.Clear();
		D9BkkWuStZkNL0K7BICZvAef2.DATiSk3wOM4C7SziogBQ523tL.Clear();
		D9BkkWuStZkNL0K7BICZvAef2.Dqn7NcNwebcYh0Spfn4Uty5aa.Clear();
		D9BkkWuStZkNL0K7BICZvAef2.DUXDJ2aX843Pn3R1WlPJLCbpj.Clear();
	}

	// Token: 0x060002B8 RID: 696 RVA: 0x000056E5 File Offset: 0x000038E5
	[OnConnected]
	public static void DywjFngu2WwMPad0Myi2b99u1()
	{
		D9BkkWuStZkNL0K7BICZvAef2.DU0PHc5KYyM0TEtt7Ga9L5Etd = typeof(Interactable).GetField("_netId", BindingFlags.Instance | BindingFlags.NonPublic);
		Provider.onClientDisconnected = (Provider.ClientDisconnected)Delegate.Combine(Provider.onClientDisconnected, new Provider.ClientDisconnected(D9BkkWuStZkNL0K7BICZvAef2.Dz42wFue3VVNB7trlUcn6hpQS));
	}

	// Token: 0x060002B9 RID: 697 RVA: 0x00005723 File Offset: 0x00003923
	[Override(typeof(Interactable), "AssignNetId", BindingFlags.Instance | BindingFlags.NonPublic, new Type[]
	{

	})]
	public static void D3wDkcqSCXW58m0El2fG0dBdH(Interactable instance, NetId netId)
	{
		D9BkkWuStZkNL0K7BICZvAef2.DU0PHc5KYyM0TEtt7Ga9L5Etd.SetValue(instance, netId);
		NetIdRegistry.Assign(netId, instance);
		D9BkkWuStZkNL0K7BICZvAef2.DkBTzCvKLlmo1V2UYvp9fvgtS(instance);
	}

	// Token: 0x060002BA RID: 698 RVA: 0x000238C0 File Offset: 0x00021AC0
	[Override(typeof(Interactable), "ReleaseNetId", BindingFlags.Instance | BindingFlags.NonPublic, new Type[]
	{

	})]
	public static void D2zQWWDazKjuso8vE8FSy87gF(Interactable instance, NetId netId)
	{
		NetIdRegistry.Release(netId);
		((NetId)D9BkkWuStZkNL0K7BICZvAef2.DU0PHc5KYyM0TEtt7Ga9L5Etd.GetValue(instance)).Clear();
		D9BkkWuStZkNL0K7BICZvAef2.DshsTcK6VNYQ6gGf9W2k3qbCD(instance);
	}

	// Token: 0x060002BB RID: 699 RVA: 0x000238F8 File Offset: 0x00021AF8
	public static void DkBTzCvKLlmo1V2UYvp9fvgtS(Interactable i)
	{
		bool flag = i is InteractableStorage;
		if (flag)
		{
			D9BkkWuStZkNL0K7BICZvAef2.D9xFM0PH9ZgrRlbccP5Czbms9.Add(i as InteractableStorage);
		}
		else
		{
			bool flag2 = i is InteractableBed;
			if (flag2)
			{
				D9BkkWuStZkNL0K7BICZvAef2.D313NbeEQ9vDuG3nVye7gOeMw.Add(i as InteractableBed);
			}
			else
			{
				bool flag3 = i is InteractableClaim;
				if (flag3)
				{
					D9BkkWuStZkNL0K7BICZvAef2.DU6eEXO7EETspvY4UCzj8GBBG.Add(i as InteractableClaim);
				}
				else
				{
					bool flag4 = i is InteractableGenerator;
					if (flag4)
					{
						D9BkkWuStZkNL0K7BICZvAef2.DjFbmbNwxq0KYmO3KMZD3aube.Add(i as InteractableGenerator);
					}
					else
					{
						bool flag5 = i is InteractableSentry;
						if (flag5)
						{
							D9BkkWuStZkNL0K7BICZvAef2.DATiSk3wOM4C7SziogBQ523tL.Add(i as InteractableSentry);
						}
						else
						{
							bool flag6 = i is InteractableForage;
							if (flag6)
							{
								D9BkkWuStZkNL0K7BICZvAef2.Dqn7NcNwebcYh0Spfn4Uty5aa.Add(i as InteractableForage);
							}
							else
							{
								bool flag7 = i is InteractableMannequin;
								if (flag7)
								{
									D9BkkWuStZkNL0K7BICZvAef2.DUXDJ2aX843Pn3R1WlPJLCbpj.Add(i as InteractableMannequin);
								}
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x060002BC RID: 700 RVA: 0x000239F4 File Offset: 0x00021BF4
	public static void DshsTcK6VNYQ6gGf9W2k3qbCD(Interactable i)
	{
		bool flag = i is InteractableStorage;
		if (flag)
		{
			D9BkkWuStZkNL0K7BICZvAef2.D9xFM0PH9ZgrRlbccP5Czbms9.Remove(i as InteractableStorage);
		}
		else
		{
			bool flag2 = i is InteractableBed;
			if (flag2)
			{
				D9BkkWuStZkNL0K7BICZvAef2.D313NbeEQ9vDuG3nVye7gOeMw.Remove(i as InteractableBed);
			}
			else
			{
				bool flag3 = i is InteractableClaim;
				if (flag3)
				{
					D9BkkWuStZkNL0K7BICZvAef2.DU6eEXO7EETspvY4UCzj8GBBG.Remove(i as InteractableClaim);
				}
				else
				{
					bool flag4 = i is InteractableGenerator;
					if (flag4)
					{
						D9BkkWuStZkNL0K7BICZvAef2.DjFbmbNwxq0KYmO3KMZD3aube.Remove(i as InteractableGenerator);
					}
					else
					{
						bool flag5 = i is InteractableSentry;
						if (flag5)
						{
							D9BkkWuStZkNL0K7BICZvAef2.DATiSk3wOM4C7SziogBQ523tL.Remove(i as InteractableSentry);
						}
						else
						{
							bool flag6 = i is InteractableForage;
							if (flag6)
							{
								D9BkkWuStZkNL0K7BICZvAef2.Dqn7NcNwebcYh0Spfn4Uty5aa.Remove(i as InteractableForage);
							}
							else
							{
								bool flag7 = i is InteractableMannequin;
								if (flag7)
								{
									D9BkkWuStZkNL0K7BICZvAef2.DUXDJ2aX843Pn3R1WlPJLCbpj.Remove(i as InteractableMannequin);
								}
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x040002E7 RID: 743
	public static FieldInfo DU0PHc5KYyM0TEtt7Ga9L5Etd;

	// Token: 0x040002E8 RID: 744
	public static List<InteractableStorage> D9xFM0PH9ZgrRlbccP5Czbms9 = new List<InteractableStorage>();

	// Token: 0x040002E9 RID: 745
	public static List<InteractableBed> D313NbeEQ9vDuG3nVye7gOeMw = new List<InteractableBed>();

	// Token: 0x040002EA RID: 746
	public static List<InteractableClaim> DU6eEXO7EETspvY4UCzj8GBBG = new List<InteractableClaim>();

	// Token: 0x040002EB RID: 747
	public static List<InteractableGenerator> DjFbmbNwxq0KYmO3KMZD3aube = new List<InteractableGenerator>();

	// Token: 0x040002EC RID: 748
	public static List<InteractableSentry> DATiSk3wOM4C7SziogBQ523tL = new List<InteractableSentry>();

	// Token: 0x040002ED RID: 749
	public static List<InteractableForage> Dqn7NcNwebcYh0Spfn4Uty5aa = new List<InteractableForage>();

	// Token: 0x040002EE RID: 750
	public static List<InteractableMannequin> DUXDJ2aX843Pn3R1WlPJLCbpj = new List<InteractableMannequin>();
}
