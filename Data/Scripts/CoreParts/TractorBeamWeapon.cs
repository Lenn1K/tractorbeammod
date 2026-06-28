using static Scripts.Structure;
using static Scripts.Structure.WeaponDefinition;
using static Scripts.Structure.WeaponDefinition.ModelAssignmentsDef;
using static Scripts.Structure.WeaponDefinition.HardPointDef;
using static Scripts.Structure.WeaponDefinition.HardPointDef.HardwareDef.HardwareType;
using static Scripts.Structure.WeaponDefinition.HardPointDef.Prediction;
using static Scripts.Structure.WeaponDefinition.TargetingDef;
using static Scripts.Structure.WeaponDefinition.TargetingDef.BlockTypes;
using static Scripts.Structure.WeaponDefinition.TargetingDef.Threat;
using static Scripts.Structure.WeaponDefinition.TargetingDef.WhitelistSystem;
using static Scripts.Structure.WeaponDefinition.TargetingDef.CommunicationDef.Comms;
using static Scripts.Structure.WeaponDefinition.TargetingDef.CommunicationDef.SecurityMode;

namespace Scripts
{
    partial class Parts
    {
        // ============================================================================
        //  Tractor Beam  -  WeaponCore (CoreSystems) turret weapon
        //  Bound to the cube block subtype "TractorBeamWC" (see CubeBlocks_TractorBeam.sbc).
        //  Re-uses the existing 3x3 turret model, which follows the vanilla Gatling turret
        //  subpart layout:
        //      subpart_GatlingTurretBase1  -> azimuth (rotates sideways)
        //      subpart_GatlingTurretBase2  -> elevation (tilts up/down)
        //      subpart_GatlingBarrel       -> holds the muzzle empty "muzzle_projectile_001"
        //  The two ammo types (TractorPull / TractorPush) are defined in TractorBeamAmmo.cs.
        // ============================================================================
        WeaponDefinition TractorBeam => new WeaponDefinition
        {
            Assignments = new ModelAssignmentsDef
            {
                MountPoints = new[]
                {
                    new MountPointDef
                    {
                        SubtypeId = "TractorBeamWC", // Cube block SubtypeId this weapon attaches to.
                        SpinPartId = "None",         // No spinning barrel on a tractor beam.
                        MuzzlePartId = "GatlingBarrel",     // Subpart that contains the muzzle empty.
                        AzimuthPartId = "GatlingTurretBase1",   // Sideways-rotating subpart.
                        ElevationPartId = "GatlingTurretBase2", // Up/down-tilting subpart.
                        DurabilityMod = 0.25f,
                        IconName = "TractorBeamWC.dds",
                    },
                },
                Muzzles = new[]
                {
                    "muzzle_projectile_001", // Beam origin empty inside the GatlingBarrel subpart.
                },
                Ejector = "",
                Scope = "muzzle_projectile_001", // Line-of-sight checks run from the beam origin.
            },
            Targeting = new TargetingDef
            {
                Threats = new[]
                {
                    Grids, // Tractor beams act on grids.
                },
                ProjectileTagsList = new[]
                {
                    "wc:dumb", // Placeholder; required to compile even though we do not target projectiles.
                },
                ProjectileTagsMeaning = BlacklistOr,
                SubSystems = new[]
                {
                    Any, // We just want the closest point on the target grid.
                },
                ClosestFirst = true,
                IgnoreDumbProjectiles = true,
                LockedSmartOnly = false,
                MinimumDiameter = 0,
                MaximumDiameter = 0,
                MaxTargetDistance = 0, // 0 = use ammo trajectory (800m, see TractorBeamAmmo.cs).
                MinTargetDistance = 0,
                TopTargets = 0,
                TopBlocks = 0,
                AllowSwitchTargetPriority = true,
                Communications = new CommunicationDef
                {
                    Mode = NoComms,
                    Security = Private,
                },
            },
            HardPoint = new HardPointDef
            {
                PartName = "Tractor Beam",
                DeviateShotAngle = 0f,        // Perfectly straight beam.
                AimingTolerance = 2f,
                AimLeadingPrediction = Off,   // Tractor beam grabs the target directly, no lead.
                DelayCeaseFire = 0,
                Ui = new UiDef
                {
                    RateOfFire = false,
                    ToggleGuidance = false,
                    EnableOverload = false,
                    DisableStatus = false,
                },
                Ai = new AiDef
                {
                    TrackTargets = true,
                    TurretAttached = true,
                    TurretController = true,
                    PrimaryTracking = true,
                    LockOnFocus = false,
                    SuppressFire = false,
                    OverrideLeads = false,
                    TargetGridCenter = false,
                },
                HardWare = new HardwareDef
                {
                    RotateRate = 0.02f,  // Radians per tick (~115 deg/s) - smooth, deliberate aim.
                    ElevateRate = 0.02f,
                    MinAzimuth = -180,
                    MaxAzimuth = 180,
                    MinElevation = -5,
                    MaxElevation = 90,
                    HomeAzimuth = 0,
                    HomeElevation = 0,
                    InventorySize = 0f,  // Energy weapon - no physical magazines.
                    IdlePower = 1f,      // MW drawn while powered on.
                },
                Loading = new LoadingDef
                {
                    RateOfFire = 3600,   // Beam weapons must fire every tick.
                    BarrelsPerShot = 1,
                    TrajectilesPerBarrel = 1,
                    ReloadTime = 1,
                    MagsToLoad = 1,
                    HeatPerShot = 0,     // Tractor beam generates no heat...
                    MaxHeat = 1000,      // ...so this is never reached (kept >0 to avoid a 0/0 heat calc).
                    ShotsInBurst = 0,
                },
                Audio = new HardPointAudioDef
                {
                    PreFiringSound = "",
                    FiringSound = "",   // Optional: point at a looping beam sound subtype if desired.
                    FiringSoundPerShot = false,
                    ReloadSound = "",
                    NoAmmoSound = "",
                    HardPointRotationSound = "",
                    BarrelRotationSound = "",
                    FireSoundEndDelay = 0,
                },
            },
            Ammos = new[]
            {
                TractorPull, // Default selected ammo - pulls the target toward the turret.
                TractorPush, // Cycle in the terminal to push the target away (repulsor).
            },
        };
    }
}
