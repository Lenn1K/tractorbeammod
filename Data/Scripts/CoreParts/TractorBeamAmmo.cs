using static Scripts.Structure.WeaponDefinition;
using static Scripts.Structure.WeaponDefinition.AmmoDef;
using static Scripts.Structure.WeaponDefinition.AmmoDef.EwarDef;
using static Scripts.Structure.WeaponDefinition.AmmoDef.EwarDef.EwarMode;
using static Scripts.Structure.WeaponDefinition.AmmoDef.EwarDef.EwarType;
using static Scripts.Structure.WeaponDefinition.AmmoDef.EwarDef.PushPullDef.Force;
using static Scripts.Structure.WeaponDefinition.AmmoDef.GraphicDef;
using static Scripts.Structure.WeaponDefinition.AmmoDef.GraphicDef.LineDef;
using static Scripts.Structure.WeaponDefinition.AmmoDef.TrajectoryDef.GuidanceType;

namespace Scripts
{
    partial class Parts
    {
        // ============================================================================
        //  Tractor Beam ammo types (referenced from TractorBeamWeapon.cs -> Ammos[]).
        //  Both are energy-only continuous BEAMS that apply a physics EWAR effect to
        //  whatever grid they hit:
        //      TractorPull -> pulls the target toward the turret muzzle.
        //      TractorPush -> pushes the target away from the turret (repulsor).
        //  Tune the pull/push power with EwarDef.Strength below.
        // ============================================================================

        // ---- Force applied to the affected grid, in WeaponCore force units. Raise for
        //      a stronger grab, lower for a gentler one. ----
        private const float TractorStrength = 5000000f;

        private AmmoDef TractorPull => new AmmoDef
        {
            AmmoMagazine = "Energy", // Energy weapon, no physical ammo magazine needed.
            AmmoRound = "Pull",
            TerminalName = "Tractor (Pull)",
            EnergyCost = 0.4f,       // Energy per tick of firing (scaled by EWAR Strength).
            BaseDamage = 0f,         // EWAR ammo deals no direct damage.
            Mass = 0f,
            Health = 0,
            HardPointUsable = true,
            EnergyMagazineSize = 1,
            NoGridOrArmorScaling = true,

            Ewar = new EwarDef
            {
                Enable = true,
                Type = Pull,         // <-- pulls the target.
                Mode = Effect,       // Apply to the grid the beam hits (not an area field).
                Strength = TractorStrength,
                Radius = 5,          // Meters around the hit considered part of the effect.
                Duration = 2,        // Ticks per application; beam re-applies every tick.
                StackDuration = false,
                Depletable = false,
                MaxStacks = 1,
                NoHitParticle = false,
                Force = new PushPullDef
                {
                    ForceFrom = TargetCenterOfMass, // Force vector points from the target...
                    ForceTo = ProjectileOrigin,     // ...toward the turret -> target moves in.
                    Position = TargetCenterOfMass,  // Apply the force at the target's CoM.
                    DisableRelativeMass = true,     // Consistent pull regardless of target mass.
                    TractorRange = 0,
                    ShooterFeelsForce = false,      // The turret's own grid is not pushed back.
                },
            },

            Beams = new BeamDef
            {
                Enable = true,       // Continuous beam (requires RateOfFire 3600 on the weapon).
                VirtualBeams = false,
                ConvergeBeams = false,
                RotateRealBeam = false,
                OneParticle = true,
            },

            AmmoGraphics = new GraphicDef
            {
                VisualProbability = 1f,
                Lines = new LineDef
                {
                    Tracer = new TracerBaseDef
                    {
                        Enable = true,
                        Length = 1f,                 // Beams draw muzzle-to-hit automatically.
                        Width = 0.45f,
                        Color = Color(red: 0.4f, green: 1.4f, blue: 4f, alpha: 1f), // Cyan-blue.
                    },
                },
            },

            Trajectory = new TrajectoryDef
            {
                Guidance = None,
                DesiredSpeed = 9999, // Effectively instant (beam).
                MaxTrajectory = 800f, // Beam reach in meters.
                MaxLifeTime = 0,
                GravityMultiplier = 0f,
            },
        };

        private AmmoDef TractorPush => new AmmoDef
        {
            AmmoMagazine = "Energy",
            AmmoRound = "Push",
            TerminalName = "Tractor (Push)",
            EnergyCost = 0.4f,
            BaseDamage = 0f,
            Mass = 0f,
            Health = 0,
            HardPointUsable = true,
            EnergyMagazineSize = 1,
            NoGridOrArmorScaling = true,

            Ewar = new EwarDef
            {
                Enable = true,
                Type = Push,         // <-- pushes the target away.
                Mode = Effect,
                Strength = TractorStrength,
                Radius = 5,
                Duration = 2,
                StackDuration = false,
                Depletable = false,
                MaxStacks = 1,
                NoHitParticle = false,
                Force = new PushPullDef
                {
                    ForceFrom = ProjectileOrigin,   // Force vector points from the turret...
                    ForceTo = TargetCenterOfMass,   // ...toward the target -> target moves out.
                    Position = TargetCenterOfMass,
                    DisableRelativeMass = true,
                    TractorRange = 0,
                    ShooterFeelsForce = false,
                },
            },

            Beams = new BeamDef
            {
                Enable = true,
                VirtualBeams = false,
                ConvergeBeams = false,
                RotateRealBeam = false,
                OneParticle = true,
            },

            AmmoGraphics = new GraphicDef
            {
                VisualProbability = 1f,
                Lines = new LineDef
                {
                    Tracer = new TracerBaseDef
                    {
                        Enable = true,
                        Length = 1f,
                        Width = 0.45f,
                        Color = Color(red: 4f, green: 1.2f, blue: 0.3f, alpha: 1f), // Orange.
                    },
                },
            },

            Trajectory = new TrajectoryDef
            {
                Guidance = None,
                DesiredSpeed = 9999,
                MaxTrajectory = 800f,
                MaxLifeTime = 0,
                GravityMultiplier = 0f,
            },
        };
    }
}
