# tractorbeammod
Tractor Beam mod for Space Engineers

Currently this mod adds functionality for pulling and pushing objects to a certain minimum and maximum distance with a settable amount of newton force.

Planned changes are to make the pull and push force be constant speed intead of force applied, retain min and max sliders and replace newtons of force slider (pull/push force) with a speed of attraction/repulsion (meters per second) slider.

If possible even 'grab' targeted objects so you can drag them around while controlling the tractor beam turrets.

## WeaponCore Tractor Beam (3x3 large grid)

A second, self-contained implementation of the tractor beam built on the
**WeaponCore / CoreSystems** framework now lives alongside the original vanilla
scripts. It does not replace the existing blocks — it adds a new one.

**Block:** `Tractor Beam (WeaponCore)` — a 3x3x3 **large grid** turret
(`ConveyorSorter/TractorBeamWC`). It appears in the *Ntech Mods* and
*Large Blocks* G-menu categories.

**What it does:** aim the turret at a grid and it fires a continuous energy beam
that applies a physics force to the target:

* **Pull** (default) — drags the target toward the turret.
* **Push** — cycle the ammo in the block's terminal to shove the target away
  (a repulsor).

### Requirements

This block **requires the WeaponCore (CoreSystems) framework mod** to be present
in the world (add it as a required item in the Steam Workshop, or place it above
this mod in the local mod list). Without WeaponCore the block will load as an
inert conveyor sorter.

### Where the code lives

```
Data/Scripts/CoreParts/
  script/Structure.cs     WeaponCore definition data contract (boilerplate, do not edit)
  script/PartCompile.cs   WeaponCore registration helpers (boilerplate, do not edit)
  script/Slave.cs         Hands the definitions to WeaponCore on load (boilerplate)
  MasterConfig.cs         Registers the tractor beam weapon
  TractorBeamWeapon.cs    Turret hardpoint: targeting, aim rates, subpart binding
  TractorBeamAmmo.cs      The Pull / Push EWAR beams (the actual tractor effect)
```

The `script/` files are the unmodified WeaponCore modder template
(github.com/Ash-LikeSnow/CoreParts) and are what let the game compile the
definitions; only the four top-level files describe this specific weapon.

### Tuning

* Pull/push force: `TractorStrength` in `TractorBeamAmmo.cs`.
* Range: `MaxTrajectory` (ammo, the beam reach) and `MaxTargetDistance` (weapon, auto-target range; 0 = use the ammo's reach).
* Aim speed and az/el limits: `HardWare` in `TractorBeamWeapon.cs`.

### Model note

The block re-uses the existing 3x3 turret mesh (`TractorBeamTurretSB.mwm`), which
follows the vanilla Gatling-turret subpart layout
(`GatlingTurretBase1` = azimuth, `GatlingTurretBase2` = elevation,
`GatlingBarrel` holds the `muzzle_projectile_001` empty). That mesh was authored
at small-grid scale, so on a large grid it sits inside a larger bounding box —
swap in or rescale a large-grid mesh for finished art. The subpart/muzzle names
above are what `TractorBeamWeapon.cs` binds to, so keep them if you re-export.
