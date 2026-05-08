using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib;
using STS2RitsuLib.Scaffolding.Content;
using System.Reflection;
using System.Threading.Tasks;

namespace Iron.Scripts
{
    public class LightningReflexPower : ModPowerTemplate
    {
        public override PowerType Type => PowerType.Buff;
        public override PowerStackType StackType => PowerStackType.Single;

        private bool hasTriggeredThisTurn = false;

        // 反射缓存
        private static MethodInfo? _endEnemyTurnMethod;
        private static FieldInfo? _stateField;
        private static PropertyInfo? _currentSideProperty;
        private static bool _reflectionInitialized = false;

        protected override IEnumerable<DynamicVar> CanonicalVars => [
            new DamageVar("SelfDamage", 0m, ValueProp.Unblockable | ValueProp.Unpowered)
        ];

        static LightningReflexPower()
        {
            try
            {
                var combatManagerType = typeof(CombatManager);
                _endEnemyTurnMethod = combatManagerType.GetMethod("EndEnemyTurn",
                    BindingFlags.NonPublic | BindingFlags.Instance);
                _stateField = combatManagerType.GetField("_state",
                    BindingFlags.NonPublic | BindingFlags.Instance);
                _reflectionInitialized = true;
            }
            catch
            {
                // 静默失败，反射会在运行时检查
            }
        }

        private static bool IsEnemyTurn()
        {
            if (!_reflectionInitialized) return false;
            
            var manager = CombatManager.Instance;
            if (manager == null || _stateField == null) return false;
            
            var state = _stateField.GetValue(manager);
            if (state == null) return false;
            
            if (_currentSideProperty == null)
            {
                _currentSideProperty = state.GetType().GetProperty("CurrentSide");
            }
            
            if (_currentSideProperty != null)
            {
                var currentSide = _currentSideProperty.GetValue(state);
                return currentSide?.ToString() == "Enemy";
            }
            
            return false;
        }

        private static async Task<bool> ForceEndEnemyTurn()
        {
            if (!_reflectionInitialized || _endEnemyTurnMethod == null) return false;
            
            var manager = CombatManager.Instance;
            if (manager == null) return false;
            
            // 只在敌人回合时执行
            if (!IsEnemyTurn()) return false;
            
            try
            {
                var task = (Task)_endEnemyTurnMethod.Invoke(manager, null);
                await task;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
        {
            var player = base.Owner.Player;
            if (player != null && target == player.Creature && dealer != null && dealer != player.Creature && props.IsPoweredAttack())
            {
                if (!hasTriggeredThisTurn)
                {
                    hasTriggeredThisTurn = true;
                    DamageVar damageVar = (DamageVar)base.DynamicVars["SelfDamage"];        
                    await ForceEndEnemyTurn();                    
                    await CreatureCmd.Damage(choiceContext, base.Owner, damageVar.BaseValue, damageVar.Props, base.Owner, null);

                }
            }
        }

        public override async Task BeforeDamageReceived(PlayerChoiceContext choiceContext, Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
        {
            if(hasTriggeredThisTurn && target == base.Owner.Player?.Creature && props.IsPoweredAttack())
            {
                await CreatureCmd.GainBlock(base.Owner, new BlockVar(amount, ValueProp.Move), null);
                await ForceEndEnemyTurn();
            }
            
        }
        

        public override Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
        {
            if (side == base.Owner.Side)
            {
                hasTriggeredThisTurn = false;
            }
            return Task.CompletedTask;
        }
        
            public override PowerAssetProfile AssetProfile => new(
            IconPath: "res://Iron/images/powers/lightning_reflex_power.png",
            BigIconPath: "res://Iron/images/powers/lightning_reflex_power.png"
        );

        public void IncrementSelfDamage(decimal amount = 1)
        {
            AssertMutable();
            base.DynamicVars["SelfDamage"].BaseValue += amount;
        }
    }
}