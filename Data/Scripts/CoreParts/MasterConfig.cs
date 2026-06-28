namespace Scripts
{
    partial class Parts
    {
        // This constructor registers every WeaponCore definition contained in this mod.
        // It is the single entry point WeaponCore reads (via Slave.cs -> mod message 7771).
        //
        // We only ship a single weapon (the tractor beam), so only PartDefinitions is used.
        // The tractor beam weapon itself lives in TractorBeamWeapon.cs and its ammo
        // (Pull / Push EWAR) lives in TractorBeamAmmo.cs.
        internal Parts()
        {
            PartDefinitions(TractorBeam);
        }
    }
}
