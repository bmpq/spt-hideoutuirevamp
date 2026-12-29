using EFT;

namespace tarkin.hideoutuirevamp
{
    public enum Category
    {
        Operatable,
        Passive
    }

    public static class AreaCategoryMap
    {
        public static Category GetHideoutModuleCategory(EAreaType areaType)
        {
            switch (areaType)
            {
                // -- PASSIVE
                // You only look at these to upgrade them
                case EAreaType.Vents:
                case EAreaType.Security:
                case EAreaType.Stash:
                case EAreaType.Heating:
                case EAreaType.RestSpace:
                case EAreaType.Illumination:
                case EAreaType.ChristmasIllumination:
                case EAreaType.Library:
                case EAreaType.SolarPower:

                // Physical interactions only (first person view required)
                case EAreaType.Gym:
                case EAreaType.ShootingRange:

                // Containers/Display
                case EAreaType.WeaponStand:
                case EAreaType.WeaponStandSecondary:
                case EAreaType.EquipmentPresetsStand:
                case EAreaType.PlaceOfFame:
                    return Category.Passive;

                // -- ACTIVE MANAGEMENT
                // Crafting, Fueling, Gambling
                case EAreaType.Generator:
                case EAreaType.WaterCollector:
                case EAreaType.ScavCase:
                case EAreaType.AirFilteringUnit:
                case EAreaType.BoozeGenerator:
                case EAreaType.BitcoinFarm:
                case EAreaType.EmergencyWall:
                case EAreaType.CircleOfCultists:

                // The Big Crafting Stations
                case EAreaType.WaterCloset:
                case EAreaType.MedStation:
                case EAreaType.Kitchen:
                case EAreaType.Workbench:
                case EAreaType.IntelligenceCenter:
                    return Category.Operatable;

                default:
                    return Category.Operatable;
            }
        }
    }
}
