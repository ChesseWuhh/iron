using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib;
using STS2RitsuLib.Scaffolding.Content;

namespace Iron.Scripts
{
    public class LightningReflex : ModCardTemplate
    {
        protected override IEnumerable<DynamicVar> CanonicalVars => [
            new PowerVar<LightningReflexPower>(1m),
            new DamageVar("SelfDamage", 4m, ValueProp.Unblockable | ValueProp.Unpowered)
        ];
        public LightningReflex():base(
            baseCost: 1,
            type: CardType.Power,
            rarity: CardRarity.Uncommon,
            target: TargetType.Self
        )
        {}
        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
            (await PowerCmd.Apply<LightningReflexPower>(choiceContext, base.Owner.Creature, base.DynamicVars["LightningReflexPower"].BaseValue, base.Owner.Creature, this))?.IncrementSelfDamage(base.DynamicVars["SelfDamage"].BaseValue);
        }

        protected override void OnUpgrade()
        {
            base.DynamicVars["SelfDamage"].UpgradeValueBy(-2m);
        }

        public override CardAssetProfile AssetProfile => new(
            PortraitPath: $"res://Iron/images/cards/lightning_reflex.png"
        );
    }
}