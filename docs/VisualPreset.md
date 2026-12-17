# Graphics

Select Graphics in Mga setting +. Orihinal is the default. Mababa unregisters both camera callbacks and releases the optional texture. The same gameplay vignette draw is reused. No extra pass, shader or binary. The original title texture stays in use.

| Value | Orihinal | Pinahusay |
|---|---|---|
| Dusk fog density | lerp(.008,.0052,daylight) + .013 × rain | multiply by 1.04 at 18:00 |
| Dusk fog RGB | clock interpolation, night to daylight with dusk tint (.72,.57,.41) | 18% toward (.79,.51,.33) at 18:00 |
| Night density and RGB | .008 and (.13,.19,.23) at full night before rain | current density × .94 and RGB 18% toward (.08,.15,.21) |
| Chapter II false dawn | inherited fog at hour 6 | current density × 1.06 and RGB 18% toward (.51,.49,.52) |
| Night ambient | (.16,.24,.29) at full night | current × .95 |
| Gameplay vignette | 64², RGB (0,.012,.015), alpha .71 × falloff | 768², (.006,.014,.024), alpha .74 × falloff plus static grain [0,.018), seed 331 |

Dusk strength ramps from zero at 17 to full at 18 and back to zero at 19. The game's night flag takes precedence. Fog and ambient changes are scoped to the game camera render and exclude the nightmare. Grain is baked into the optional runtime vignette. No new animated noise.
