namespace Eco.Mods.TechTree
{
    using System;
    using System.Collections.Generic;
    using Eco.Core.Items;
    using Eco.Gameplay.Components;
    using Eco.Gameplay.DynamicValues;
    using Eco.Gameplay.Items;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Shared.Localization;
    using Eco.Shared.Serialization;
    using Eco.Gameplay.Items.Recipes;

    /// <summary>Auto-generated class. Don't modify it! All your changes will be wiped with next update! Use Mods* partial methods instead for customization.</summary>
    [Serialized]
    [LocDisplayName("Cabinet Maker")]
    [LocDescription("Specialist in fine woodwork, veneer, and decorative furniture. Levels up by crafting related recipes.")]
    [Ecopedia("Professions", "Carpenter", createAsSubPage: true)]
    [RequiresSkill(typeof(CarpenterSkill), 0), Tag("Carpenter Specialty"), Tier(3)]
    [Tag("Specialty")]
    [Tag("Teachable")]
    public partial class CabinetMakerSkill : Skill
    {

        public override void OnLevelUp(User user)
        {
            user.Skillset.AddExperience(typeof(SelfImprovementSkill), 20, Localizer.DoStr("for leveling up another specialization."));
        }


        public static MultiplicativeStrategy MultiplicativeStrategy =
            new MultiplicativeStrategy(new float[] {
                1,
                1 - 0.2f,
                1 - 0.25f,
                1 - 0.3f,
                1 - 0.35f,
                1 - 0.4f,
                1 - 0.45f,
                1 - 0.5f,
            });
        public override MultiplicativeStrategy MultiStrategy => MultiplicativeStrategy;

        public static AdditiveStrategy AdditiveStrategy =
            new AdditiveStrategy(new float[] {
                0,
                0.5f,
                0.55f,
                0.6f,
                0.65f,
                0.7f,
                0.75f,
                0.8f,
            });
        public override AdditiveStrategy AddStrategy => AdditiveStrategy;
        public override int MaxLevel { get { return 7; } }
        public override int Tier { get { return 4; } }
    }

    [Serialized]
    [Weight(1000)]
    [LocDisplayName("Cabinet Maker Skill Book")]
    [Ecopedia("Items", "Skill Books", createAsSubPage: true)]
    public partial class CabinetMakerSkillBook : SkillBook<CabinetMakerSkill, CabinetMakerSkillScroll> { }

    [Serialized]
    [Weight(100)]
    [LocDisplayName("CabinetMaker Skill Scroll")]
    public partial class CabinetMakerSkillScroll : SkillScroll<CabinetMakerSkill, CabinetMakerSkillBook> { }


    [RequiresSkill(typeof(CarpentrySkill), 1)]
    [Ecopedia("Professions", "Carpenter", subPageName: "CabinetMaker Skill Book Item")]
    public partial class CabinetMakerSkillBookRecipe : RecipeFamily
    {
        public CabinetMakerSkillBookRecipe()
        {
            var recipe = new Recipe();
            recipe.Init(
                name: "CabinetMaker",  //noloc
                displayName: Localizer.DoStr("CabinetMaker Skill Book"),

                ingredients: new List<IngredientElement>
                {
                    new IngredientElement(typeof(DendrologyResearchPaperAdvancedItem), 20, typeof(CarpentrySkill)),
                    new IngredientElement(typeof(DendrologyResearchPaperModernItem), 10, typeof(CarpentrySkill)),
                    new IngredientElement(typeof(GeologyResearchPaperModernItem), 10, typeof(CookingSkill)),
                    new IngredientElement("Basic Research", 30, typeof(CarpentrySkill)), //noloc
                    new IngredientElement("Advanced Research", 10, typeof(CarpentrySkill)), //noloc
                    new IngredientElement("Modern Research", 10, typeof(CookingSkill)), //noloc
                },

                // Define our recipe output items.
                // For every output item there needs to be one CraftingElement entry with the type of the final item and the amount
                // to create.
                items: new List<CraftingElement>
                {
                    new CraftingElement<CabinetMakerSkillBook>()
                });
            this.Recipes = new List<Recipe> { recipe };

            // Defines the amount of labor required and the required skill to add labor
            this.LaborInCalories = CreateLaborInCaloriesValue(6000, typeof(CarpentrySkill));

            // Defines our crafting time for the recipe
            this.CraftMinutes = CreateCraftTimeValue(beneficiary: typeof(CabinetMakerSkillBookRecipe), start: 30, skillType: typeof(CarpentrySkill));

            // Perform pre/post initialization for user mods and initialize our recipe instance with the display name "CabinetMaker Skill Book"
            this.ModsPreInitialize();
            this.Initialize(displayText: Localizer.DoStr("CabinetMaker Skill Book"), recipeType: typeof(CabinetMakerSkillBookRecipe));
            this.ModsPostInitialize();

            // Register our RecipeFamily instance with the crafting system so it can be crafted.
            CraftingComponent.AddRecipe(tableType: typeof(ResearchTableObject), recipeFamily: this);
        }

        /// <summary>Hook for mods to customize RecipeFamily before initialization. You can change recipes, xp, labor, time here.</summary>
        partial void ModsPreInitialize();

        /// <summary>Hook for mods to customize RecipeFamily after initialization, but before registration. You can change skill requirements here.</summary>
        partial void ModsPostInitialize();
    }
}
