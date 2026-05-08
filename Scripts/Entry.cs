using System.Reflection;
using Iron.Scripts;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models.CardPools;
using STS2RitsuLib;
using STS2RitsuLib.Interop;
using STS2RitsuLib.Patching.Core;

namespace Defect.Scripts;

[ModInitializer(nameof(Init))]
public class Entry
{
    // 你的modid
    public const string ModId = "Iron";
    public static readonly Logger Logger = RitsuLibFramework.CreateLogger(ModId);

    public static void Init()
    {
        var assembly = Assembly.GetExecutingAssembly();
        RitsuLibFramework.EnsureGodotScriptsRegistered(assembly, Logger);
        
        RitsuLibFramework.CreateContentPack("Iron")
            .Card<IroncladCardPool,LightningReflex>()
            .Power<LightningReflexPower>()
            .Apply();
            
        
        Logger.Info("Defect mod initialized successfully.");

    }
}