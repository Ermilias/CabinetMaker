namespace Eco.Mods.TechTree
{
    using System;
    using Eco.Gameplay.Blocks;
    using Eco.Gameplay.Items;
    using Eco.Shared.Serialization;
    using Eco.World.Water;
    using Eco.World.Blocks;
    using Tag = Eco.Core.Items.TagAttribute;
    using Eco.World.Color;

    [Serialized]
    [Wall, Constructed, Solid, BuildRoomMaterialOption]
    [BlockTier(4)]
    [IsForm(typeof(CubeFormType), typeof(DarkPlanksItem))]
    [Tag("Constructable")]
    public partial class DarkPlanksCube :
        Block, IRepresentsItem, IColoredBlock
    {
        public Type RepresentedItemType { get { return typeof(DarkPlanksItem); } }
    }


    /* [Serialized]
     [Wall, Constructed, Solid, BuildRoomMaterialOption]
     [BlockTier(4)]
     [IsForm(typeof(FlatRoofFormType), typeof(DarkPlanksItem))]
     [Tag("Constructable")]
     public partial class DarkPlanksFlatRoofBlock :
         Block, IRepresentsItem, IWaterLoggedBlock, IColoredBlock
     {
         public Type RepresentedItemType { get { return typeof(DarkPlanksItem); } }
     }

     [Serialized]
     [Wall, Constructed, Solid, BuildRoomMaterialOption]
     [BlockTier(4)]
     [IsForm(typeof(WindowFormType), typeof(DarkPlanksItem))]
     [Tag("Constructable")]
     public partial class DarkPlanksWindowBlock :
         Block, IRepresentsItem, IWaterLoggedBlock, IColoredBlock
     {
         public Type RepresentedItemType { get { return typeof(DarkPlanksItem); } }
     }
 */

    // SLOPE
    [Serialized]
    [Tag("Constructable")]
    [Wall, Constructed, Solid, BuildRoomMaterialOption]
    [BlockTier(4)]
    [IsForm(typeof(BasicSlopeSideFormType), typeof(DarkPlanksItem))]
    [RotatedVariants(typeof(DarkPlanksSlope), typeof(DarkPlanksSlope90),
            typeof(DarkPlanksSlope180), typeof(DarkPlanksSlope270))]
    public partial class DarkPlanksSlope : Block { }
    [Serialized]
    [Tag("Constructable")]
    [Wall, Constructed, Solid, BuildRoomMaterialOption]
    [BlockTier(4)]
    public partial class DarkPlanksSlope90 : Block { }
    [Serialized]
    [Tag("Constructable")]
    [Wall, Constructed, Solid, BuildRoomMaterialOption]
    [BlockTier(4)]
    public partial class DarkPlanksSlope180 : Block { }
    [Serialized]
    [Tag("Constructable")]
    [Wall, Constructed, Solid, BuildRoomMaterialOption]
    [BlockTier(4)]
    public partial class DarkPlanksSlope270 : Block { }

    // WALL 
    [Serialized]
    [Tag("Constructable")]
    [Wall, Constructed, Solid, BuildRoomMaterialOption]
    [BlockTier(4)]
    [IsForm(typeof(WallFormType), typeof(DarkPlanksItem))]
    public partial class DarkPlanksWall : Block { }

    // STAIRS 
    [Serialized]
    [Tag("Constructable")]
    [Wall, Constructed, Solid, BuildRoomMaterialOption]
    [BlockTier(4)]
    [IsForm(typeof(StairsFormType), typeof(DarkPlanksItem))]
    [RotatedVariants(typeof(DarkPlanksStairs), typeof(DarkPlanksStairs90),
            typeof(DarkPlanksStairs180), typeof(DarkPlanksStairs270))]
    public partial class DarkPlanksStairs : Block { }

    [Serialized]
    [Tag("Constructable")]
    [Wall, Constructed, Solid, BuildRoomMaterialOption]
    [BlockTier(4)]
    public partial class DarkPlanksStairs90 : Block { }

    [Serialized]
    [Tag("Constructable")]
    [Wall, Constructed, Solid, BuildRoomMaterialOption]
    [BlockTier(4)]
    public partial class DarkPlanksStairs180 : Block { }

    [Serialized]
    [Tag("Constructable")]
    [Wall, Constructed, Solid, BuildRoomMaterialOption]
    [BlockTier(4)]
    public partial class DarkPlanksStairs270 : Block { }


    // LADDER 
    [Serialized]
    [Tag("Constructable")]
    [Wall, Constructed, Solid, BuildRoomMaterialOption]
    [BlockTier(4)]
    [IsForm(typeof(LadderFormType), typeof(DarkPlanksItem))]
    [RotatedVariants(typeof(DarkPlanksLadder), typeof(DarkPlanksLadder90),
            typeof(DarkPlanksLadder180), typeof(DarkPlanksLadder270))]
    public partial class DarkPlanksLadder : Block { }

    [Serialized]
    [Tag("Constructable")]
    [Wall, Constructed, Solid, BuildRoomMaterialOption]
    [BlockTier(4)]
    public partial class DarkPlanksLadder90 : Block { }

    [Serialized]
    [Tag("Constructable")]
    [Wall, Constructed, Solid, BuildRoomMaterialOption]
    [BlockTier(4)]
    public partial class DarkPlanksLadder180 : Block { }

    [Serialized]
    [Tag("Constructable")]
    [Wall, Constructed, Solid, BuildRoomMaterialOption]
    [BlockTier(4)]
    public partial class DarkPlanksLadder270 : Block { }



}