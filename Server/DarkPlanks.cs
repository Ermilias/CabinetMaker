namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Skills;
    using Eco.Core.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Shared.SharedTypes;
    using Eco.World.Blocks;
    using Eco.World.Water;
    using Eco.Gameplay.Items.Recipes;

    /// <summary>Auto-generated class. Don't modify it! All your changes will be wiped with next update! Use Mods* partial methods instead for customization.</summary>

    /// <summary>
    /// <para>Server side recipe definition for "DarkPlanks".</para>
    /// <para>More information about RecipeFamily objects can be found at https://docs.play.eco/api/server/eco.gameplay/Eco.Gameplay.Items.RecipeFamily.html</para>
    /// </summary>
    /// <remarks>
    /// This is an auto-generated class. Don't modify it! All your changes will be wiped with next update! Use Mods* partial methods instead for customization. 
    /// If you wish to modify this class, please create a new partial class or follow the instructions in the "UserCode" folder to override the entire file.
    /// </remarks>
    [RequiresSkill(typeof(CabinetMakerSkill), 1)]
    [Ecopedia("Blocks", "Building Materials", subPageName: "DarkPlanks Item")]
    public partial class DarkPlanksRecipe : RecipeFamily
    {
        public DarkPlanksRecipe()
        {
            this.Recipes = new List<Recipe>
            {
                new Recipe(
                    "DarkPlanks",
                    Localizer.DoStr("Dark Planks"),
                    new IngredientElement[]
                    {
                        new IngredientElement(typeof(BoardItem), 8, true),
                    },
                    new CraftingElement[]
                    {
                        new CraftingElement<DarkPlanksItem>(4),
                    }
                )
            };

            this.LaborInCalories = CreateLaborInCaloriesValue(50, typeof(CabinetMakerSkill));
            this.CraftMinutes = CreateCraftTimeValue(typeof(DarkPlanksRecipe), 0.5f, typeof(CabinetMakerSkill));

            this.Initialize(Localizer.DoStr("Dark Planks"), typeof(DarkPlanksRecipe));

            CraftingComponent.AddRecipe(typeof(CarpentryTableObject), this);
        }
    }

    [Serialized]
    [Solid, Wall, Constructed, BuildRoomMaterialOption]
    [BlockTier(4)]
    [RequiresSkill(typeof(CabinetMakerSkill), 1)]
    public partial class DarkPlanksBlock :
        Block
        , IRepresentsItem
    {
        public Type RepresentedItemType { get { return typeof(DarkPlanksItem); } }
    }

    [Serialized]
    [LocDisplayName("DarkPlanks")]
    [LocDescription("Dark wooden planks for building.")]
    [MaxStackSize(20)]
    [Weight(10000)]
    [Ecopedia("Blocks", "Building Materials", createAsSubPage: true)]
    [Tag("Constructable")]
    [Tier(4)]
    public partial class DarkPlanksItem :

    BlockItem<DarkPlanksBlock>
    {
        public override LocString DisplayNamePlural { get { return Localizer.DoStr("DarkPlanks"); } }

        public override bool CanStickToWalls { get { return false; } }

        private static Type[] blockTypes = new Type[] {
             typeof(DarkPlanksStacked1Block),
             typeof(DarkPlanksStacked2Block),
             typeof(DarkPlanksStacked3Block),
             typeof(DarkPlanksStacked4Block)
         };

        public override Type[] BlockTypes { get { return blockTypes; } }
    }

    [Tag("Constructable")]
    [Tag(BlockTags.PartialStack)]
    [Serialized, Solid] public class DarkPlanksStacked1Block : PickupableBlock, IWaterLoggedBlock { }
    [Tag("Constructable")]
    [Tag(BlockTags.PartialStack)]
    [Serialized, Solid] public class DarkPlanksStacked2Block : PickupableBlock, IWaterLoggedBlock { }
    [Tag("Constructable")]
    [Tag(BlockTags.PartialStack)]
    [Serialized, Solid] public class DarkPlanksStacked3Block : PickupableBlock, IWaterLoggedBlock { }
    [Tag("Constructable")]
    [Tag(BlockTags.FullStack)]
    [Serialized, Solid, Wall] public class DarkPlanksStacked4Block : PickupableBlock, IWaterLoggedBlock { } //Only a wall if it's all 4 DarkPlanks
}
