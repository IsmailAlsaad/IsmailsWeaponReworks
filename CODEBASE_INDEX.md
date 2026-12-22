# CODEBASE INDEX - IsmailsWeaponReworks
generated 2026-12-22 | 599 .cs files | regenerate: `python index_codebase.py` (project root)

Legend: `+` public `#` protected `~` internal | s=static ab=abstract v=virtual ov=override c=const | `Name(Types)` method, `Name:Type` field/prop | `uses:` other project types used in file | `ns!=X` namespace differs from folder path (matters for `using`) | no line numbers: grep the name | private members and SetDefaults/SetStaticDefaults omitted

## Most-referenced types (files referencing them)
ReworkToggle(84) CameraShake(55) DetachedTrails(51) RemoteHitTracker(40) HeldSwordPose(40) YoyoTuning(39) HeldAim(33) ThrustPalette(30) IChargedBladeTuning(24) ChargedBladeTrailStyle(24) YoyoProjectile(23) AfterimageTrail(23) PixelTrail(21) Contact(21) SweepTrail(20) PixelTrailStyle(20) SweepFade(19) YoyoFx(18) SweepTrailStyle(17) SegmentHit(17)

## Inheritance
Project bases -> derived:
- AroundTheWorldTrick: HiveFiveTrick, ValorAroundTheWorldTrick
- BatBatCloudGore: BatBatCloudGore1, BatBatCloudGore2, BatBatCloudGore3
- BeeKeeperBeeProjectile: BeeKeeperBigBeeProjectile, BeeKeeperSmallBeeProjectile
- BurstRingStyle: DefaultBurstRingStyle, MandibleSnapRingStyle
- ChargedBladeProjectile: BeeKeeperBladeProjectile, BladeOfGrassBladeProjectile, BoneSwordBladeProjectile, CandyCaneSwordBladeProjectile, FalconBladeSwingProjectile, FlymealBladeProjectile, LightsBaneBladeProjectile, NightsEdgeBladeProjectile, OreSwordBladeProjectile, StarfuryBladeProjectile, WoodenSwordBladeProjectile, ZombieArmBladeProjectile
- ChargedBladeTrailStyle: BeeKeeperSweepTrailStyle, BladeOfGrassSweepTrailStyle, BoneSwordSweepTrailStyle, CandyCaneSwordSweepTrailStyle, FlymealSweepTrailStyle, LightsBaneSweepTrailStyle, NightsEdgeSweepTrailStyle, OreSwordSweepTrailStyle, StarfurySweepTrailStyle, WoodenSwordSweepTrailStyle, ZombieArmSweepTrailStyle
- CloudGore: BatBatCloudGore, FlymealCloudGore, PurpleClubberfishCloudGore
- DarkLanceOrbTrailStyle: DarkLanceEmberTrailStyle
- EnchantedBoomerangBase: EnchantedBoomerangProjectile, EtherealBoomerangProjectile
- FlailFx: BallOHurtFx, BlueMoonFx, FlamingMaceFx, MaceFx, MeatballFx, SunfuryFlailFx
- FlailGlobalItem: BallOHurtGlobalItem, BlueMoonGlobalItem, FlamingMaceGlobalItem, MaceGlobalItem, MeatballGlobalItem, SunfuryGlobalItem
- FlailProjectile: BallOHurtFlailProjectile, BlueMoonFlailProjectile, FlamingMaceFlailProjectile, MaceFlailProjectile, MeatballFlailProjectile, SunfuryFlailProjectile
- FlailTuning: BallOHurtTuning, BlueMoonTuning, FlamingMaceTuning, MaceTuning, MeatballTuning, SunfuryFlailTuning
- FlareParticleStyle: GladiusFlareStyle, OreSwordFlareStyle
- FlymealCloudGore: FlymealCloudGore1, FlymealCloudGore2, FlymealCloudGore3
- ForwardPassTrick: AmazonTrick, Code1Trick, ManOnTrapezeTrick, PopTheClutchTrick, RallyTrick
- GladiusFlareStyle: GladiusTipFlareStyle
- HeldIdleSwordProjectile: ExoticScimitarIdleProjectile, IceBladeIdleProjectile, PhasebladeIdleProjectile
- HeldSpearProjectile: GladiusThrustProjectile, OreShortswordThrustProjectile, RulerThrustProjectile, SpearThrustProjectile, StormSpearThrustProjectile, SwordfishThrustProjectile, TridentThrustProjectile
- IAroundTheWorldTuning: AroundTheWorldDefaults, HiveFiveTuning, ValorTuning
- IBehindBodyDrawer: ChainKnifeProjectile
- IBehindHandDrawer: BreathingReedProjectile, ChainKnifeProjectile, ChargedBladeProjectile, CombatWrenchProjectile, CombatWrenchSwingProjectile, MandibleBladeProjectile, RottedForkSpinProjectile, TridentThrustProjectile, UmbrellaProjectile
- IChakramTuning: FruitcakeChakramTune, ThornChakramTune
- IChargeOutlineTuning: CascadeTuning, HiveFiveTuning
- IChargedBladeTuning: BladeOfGrassBladeTune, BoneSwordBladeTune, CandyCaneSwordBladeTune, FalconBladeTune, FlymealBladeTune, LightsBaneBladeTune, NightsEdgeBladeTune, OreLikeBladeTune, OreSwordBladeTune, WoodenSwordBladeTune
- IDrawnBehindCarried: ChargedBladeProjectile
- IForwardPassTuning: AmazonTuning, ArteryTuning, CascadeTuning, Code1Tuning, ForwardPassDefaults, MalaiseTuning, RallyTuning, ValorTuning
- IImpaleTuning: NightsEdgeImpaleTune
- ILagSpineSource: BatBatSwingProjectile, PurpleClubberfishSwingProjectile, TentacleSpikeSwingProjectile
- ILoopTuning: ArteryTuning, MalaiseTuning
- IPopTheClutchTuning: CascadeTuning, PopTheClutchDefaults, ValorTuning
- IRopeLook: CombatWrenchRopeLook, YoyoTuning
- ISleeperTuning: CascadeTuning, HiveFiveTuning, SleeperDefaults
- IThrownNpcTuning: BatBatGustPushTune, MandibleBladeThrowTune, MandibleRingPushTune, ZombieArmThrowTune
- IWalkTheDogTuning: AmazonTuning, WalkTheDogDefaults, WoodenYoyoTuning
- LatchingChakramProjectile: FruitcakeChakramProjectile, ThornChakramProjectile
- LoopYoyoFx: ArteryFx, MalaiseFx
- LoopYoyoProjectile: ArteryProjectile, MalaiseProjectile
- MalaiseRockTrick: MalaiseTrick
- ManOnTrapezeTrick: ArteryTrick, MalaiseRockTrick
- MetaballStyle: DarkLanceBlobStyle, MeatballBloodStyle, NightsEdgeBlobStyle, SunfuryBurstStyle, VolcanoBlobStyle, VolcanoDripStyle
- MetalSparkStyle: BloodyMacheteSparkStyle, ChainKnifeScrapeSparkStyle
- NightsEdgeBlobStyle: NightsEdgeBurstStyle, NightsEdgeEdgeStyle, NightsEdgeFlameStyle
- OreLikeBladeTune: BeeKeeperBladeTune, StarfuryBladeTune
- PixelTrailStyle: ArcBoltStyle, BloodButchererJawTrailStyle, BloodyMacheteTrailStyle, CombatWrenchTrailStyle, DarkLanceOrbTrailStyle, DarkLanceStrikeTrailStyle, EtherealBeamTrailStyle, FlailTrailStyle, FlamingMaceTrailStyle, HiveFiveTrailStyle, MaceShardTrailStyle, MoltenTrailStyle, NightsEdgeWaveTipTrailStyle, StylishScissorsRecallTrailStyle, StylishScissorsTrailStyle, SunfuryTrailStyle, UmbrellaTrailStyle
- PopTheClutchTrick: CascadeTrick, ValorTrick
- PurpleClubberfishCloudGore: PurpleClubberfishCloudGore1, PurpleClubberfishCloudGore2, PurpleClubberfishCloudGore3
- SparkStyle: BatBatGustStreakStyle, MetalSparkStyle
- SweepTrailStyle: BatBatSpineTrailStyle, BatBatSwingTrailStyle, BloodButchererSpinTrailStyle, ChargedBladeTrailStyle, CombatWrenchSweepTrailStyle, EnchantedSwordSweepTrailStyle, ExoticScimitarTrailStyle, FalconBladeThrownTrailStyle, IceBladeTrailStyle, KatanaSweepTrailStyle, MuramasaSweepTrailStyle, PhasebladeSweepTrailStyle, PurpleClubberfishTrailStyle, RottedForkJavelinTrailStyle, TentacleSpikeTrailStyle, ThrustTrailStyle, VolcanoSweepTrailStyle
- UmbrellaProjectile: TragicUmbrellaHeldProjectile, UmbrellaHeldProjectile
- UmbrellaTuning: TragicUmbrellaTuning
- VolcanoDripStyle: VolcanoBurstStyle
- WalkTheDogTrick: AmazonWalkTheDogTrick, WoodenYoyoTrick
- YoyoFx: AmazonFx, CascadeFx, Code1Fx, HiveFiveFx, LoopYoyoFx, RallyFx, ValorFx, WoodenYoyoFx
- YoyoGlobalItem: AmazonGlobalItem, ArteryGlobalItem, CascadeGlobalItem, Code1GlobalItem, HiveFiveGlobalItem, MalaiseGlobalItem, RallyGlobalItem, ValorGlobalItem, WoodenYoyoGlobalItem
- YoyoProjectile: AmazonProjectile, CascadeProjectile, Code1Projectile, HiveFiveProjectile, LoopYoyoProjectile, RallyProjectile, ValorProjectile, WoodenYoyoProjectile
- YoyoTrick: AroundTheWorldTrick, ForwardPassTrick, SleeperHoldTrick, WalkTheDogTrick
- YoyoTuning: AmazonTuning, ArteryTuning, CascadeTuning, Code1Tuning, HiveFiveTuning, MalaiseTuning, RallyTuning, ValorTuning, WoodenYoyoTuning
tModLoader/other bases -> project types:
- ModProjectile (102): AmazonBarbedCoilProjectile, AmazonBarbedVineProjectile, BallOHurtBallProjectile, BatBatGustProjectile, BatBatSwingProjectile, BeeKeeperBeeProjectile, BladeOfGrassPlantSwingProjectile, BladeOfGrassPlantedVinesProjectile, BladeOfGrassSpineProjectile, BloodButchererSwingProjectile, BloodyMacheteProjectile, BloodyMacheteThrowProjectile, BlueMoonBlastProjectile, BoneProjectile, BoneSwordEdgeProjectile, BreathingReedBubbleProjectile, BreathingReedProjectile, CandyBlastProjectile, CandyProjectile, CascadeBlastProjectile, ChainKnifeProjectile, ChargedBladeProjectile, CombatWrenchProjectile, CombatWrenchSwingProjectile, DarkLanceBlastProjectile, DarkLanceChargeProjectile, DarkLanceFlameEmberProjectile, DarkLanceOrbProjectile, DarkLanceStrikeProjectile, EnchantedBoomerangBase, EnchantedSwordBladeProjectile, EtherealBeamProjectile, EtherealSwordProjectile, ExoticScimitarSwingProjectile, FalconBladeThrownProjectile, FlailProjectile, FlamerangBlastProjectile, FlamerangProjectile, FlamingMaceBlastProjectile, FlymealCloudProjectile, FlymealStinkbugProjectile, GladiusJavelinProjectile, HeldIdleSwordProjectile, HeldSpearProjectile, IceBladeSwingProjectile, IceBladeWaveProjectile, IceBoomerangProjectile, IceCrystalBlastProjectile, IceCrystalProjectile, KatanaBladeProjectile, KatanaSlashProjectile, KatanaStanceProjectile, KatanaSwingProjectile, LatchingChakramProjectile, LightsBaneImbueProjectile, MaceShrapnelProjectile, MandibleBladeProjectile, MeatballHeadProjectile, MoltenBoomerangProjectile, MuramasaIaidoProjectile, MuramasaSlashProjectile, MuramasaStanceProjectile, MuramasaSwingProjectile, NightsEdgeBlastProjectile, NightsEdgeDropProjectile, NightsEdgeWaveProjectile, ObsidianShardProjectile, PhasebladePlantedProjectile, PhasebladeSwingProjectile, PurpleClubberfishBlastProjectile, PurpleClubberfishBubbleProjectile, PurpleClubberfishSwingProjectile, RallyShellShardProjectile, RottedForkJavelinProjectile, RottedForkSpinProjectile, RulerFragmentProjectile, ShroomerangBurstProjectile, ShroomerangMushroomProjectile, ShroomerangProjectile, SplinterProjectile, StardustBurstProjectile, StarfuryBlastProjectile, StarfuryStarProjectile, StylishScissorsSnipProjectile, StylishScissorsThrowProjectile, StylishScissorsThrownProjectile, SunfuryBlastProjectile, TentacleSpikeProjectile, TentacleSpikeSwingProjectile, ThornChakramStingerProjectile, TragicUmbrellaTombProjectile, TrimarangEtherealProjectile, TrimarangProjectile, UmbrellaProjectile, VolcanoBladeProjectile, VolcanoBlastProjectile, VolcanoLavaDropProjectile, VolcanoThrownProjectile, WoodenBoomerangProjectile, WoodenBoomerangShardProjectile, YoyoProjectile, ZombieArmGrabProjectile
- GlobalItem (50): BatBatGlobalItem, BeeKeeperGlobalItem, BladeOfGrassGlobalItem, BloodButchererGlobalItem, BloodyMacheteGlobalItem, BoneSwordGlobalItem, BreathingReedGlobalItem, CandyCaneSwordGlobalItem, ChainKnifeGlobalItem, CombatWrenchGlobalItem, DarkLanceGlobalItem, EnchantedBoomerangGlobalItem, EnchantedSwordGlobalItem, ExoticScimitarGlobalItem, FalconBladeGlobalItem, FlailGlobalItem, FlamerangGlobalItem, FlymealGlobalItem, FruitcakeChakramGlobalItem, GladiusGlobalItem, IceBladeGlobalItem, IceBoomerangGlobalItem, KatanaGlobalItem, LightsBaneGlobalItem, MandibleBladeGlobalItem, MuramasaGlobalItem, NightsEdgeGlobalItem, OreShortswordGlobalItem, OreSwordGlobalItem, PhasebladeGlobalItem, PurpleClubberfishGlobalItem, RottedForkGlobalItem, RulerGlobalItem, ShroomerangGlobalItem, SpearGlobalItem, StarfuryGlobalItem, StormSpearGlobalItem, StylishScissorsGlobalItem, SwordfishGlobalItem, TentacleSpikeGlobalItem, ThornChakramGlobalItem, TragicUmbrellaGlobalItem, TridentGlobalItem, TrimarangGlobalItem, UmbrellaGlobalItem, VolcanoGlobalItem, WoodenBoomerangGlobalItem, WoodenSwordGlobalItem, YoyoGlobalItem, ZombieArmGlobalItem
- ModPlayer (38): BeeKeeperBladePlayer, BeeKeeperPlayer, BladeOfGrassPlayer, BoneSwordPlayer, BreathingReedPlayer, CandyCaneSwordPlayer, ChainKnifePlayer, CombatWrenchDrawPlayer, DarkLancePlayer, DashPlayer, EnchantedSwordPlayer, FalconBladePlayer, FallBrakePlayer, FlymealPlayer, GladiusPlayer, HeldIdleSwordPlayer, ImmunityPlayer, KatanaPlayer, LightsBanePlayer, MandibleBladePlayer, MeatballPlayer, MuramasaPlayer, NightsEdgePlayer, OreSwordPlayer, PhasebladePlayer, PlayerPullPlayer, RottedForkPlayer, RulerPlayer, StarfuryBladePlayer, StarfuryPlayer, StylishScissorsPlayer, ThrustPlayer, TridentPlayer, UmbrellaPlayer, VolcanoPlayer, WoodenSwordPlayer, YoyoPlayer, ZombieArmPlayer
- ModSystem (18): BatBatMesh, BurstRings, DetachedFlares, DetachedTrails, GladiusArt, HeldIdleSwordSystem, MandibleBladeItemTexture, MetaballLayers, OreShortswordHighlightArt, PurpleClubberfishMesh, ReworkRegistry, RulerArt, Sparks, SpriteSilhouette, StylishScissorsArt, TentacleSpikeMesh, TentacleSpikeTally, YoyoRegistry
- GlobalNPC (8): AmazonSnareNPC, BleedNPC, BloodButchererGripNPC, CarriedNPC, KatanaHitStopNPC, NpcHold, TentacleSpikeNPC, ThrownNPC
- ModBuff (4): GrapeBuff, LightsBaneImbueBuff, NightsEdgeShadowArmorBuff, SugarRushBuff
- PlayerDrawLayer (3): BehindBodyLayer, BehindHandLayer, BladeOfGrassVineLayer
- ConfigElement (1): ReworkGridElement
- EntitySource_ItemUse (1): UmbrellaDeflectSource
- GlobalProjectile (1): UmbrellaDeflectedGlobalProjectile
- Mod (1): IsmailsWeaponReworks
- ModCommand (1): GiveWeaponsCommand
- ModConfig (1): ReworksToggleConfig
- ModDust (1): BreathingReedAirDust
- ModGore (1): CloudGore
- byte (1): IwrPacket

## Files

### (root)/
**IsmailsWeaponReworks.cs** uses: IwrNet
  class IsmailsWeaponReworks : Mod
    +HandlePacket(BinaryReader,int)[ov]

### Common/
**AfterimageTrail.cs**
  struct Afterimage
    +Position:Vector2 +Rotation:float +Scale:float +Width:float +Color:Color +Birth:int
  class AfterimageTrail
    +Sprite(Texture2D,int,float)[s] +IsEmpty:bool +Add(Vector2,float,float,Color,float) +Tick() +Draw()
**AimSpread.cs**
  static class AimSpread
    +Offset(int,int,float)[s]
**ArcBolt.cs** uses: DetachedTrails, PixelTrail, PixelTrailStyle
  class ArcBoltStyle : PixelTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Layers:int[ov] +Smoothing:bool[ov] +GetWidth(int,float)[ov] +GetColor(int,float)[ov]
  static class ArcBolt
    +Spawn(Vector2,Vector2,ArcBoltStyle,float,int)[s]
**AreaEffect.cs**
  static class AreaEffect
    +ForEachNpc(Vector2,float,Action<NPC>)[s] +ApplyBuff(Vector2,float,int,int)[s]
**BehindBodyLayer.cs**
  interface IBehindBodyDrawer
    +AddBehindBodyDrawData(ref PlayerDrawSet)
  class BehindBodyLayer : PlayerDrawLayer
    +GetDefaultPosition()[ov] +GetDefaultVisibility(PlayerDrawSet)[ov] #Draw(ref PlayerDrawSet)[ov]
**BehindHandLayer.cs**
  interface IBehindHandDrawer
    +AddBehindHandDrawData(ref PlayerDrawSet)
  class BehindHandLayer : PlayerDrawLayer
    +GetDefaultPosition()[ov] +GetDefaultVisibility(PlayerDrawSet)[ov] #Draw(ref PlayerDrawSet)[ov]
**BentSpriteMesh.cs** uses: PremultipliedTexture, VineDraw
  class BentSpriteMesh
    +SpineLength:float +Draw(Vector2,int,float,float) +Dispose()
**BleedNPC.cs**
  class BleedNPC : GlobalNPC
    +DamagePerSecond:float +UpdateLifeRegen(NPC,ref int)[ov] +DrawEffects(NPC,ref Color)[ov]
**BoomerangFlight.cs**
  static class BoomerangFlight
    +StepReturn(Projectile,Player,float,float,float,float)[s] +StepForceReturn(Projectile,Player,float,float,float,float)[s] +StepOutbound(Projectile,float,float,float,float)[s]
**BounceMath.cs**
  static class BounceMath
    +Reflect(Vector2,Vector2)[s] +PushAway(Vector2,Vector2,float)[s] +Slide(Vector2,Vector2)[s] +NpcNormal(Vector2,NPC,Vector2)[s] +TileNormal(Player,Vector2,out Vector2)[s] +TileAt(Player,Vector2,out Point)[s]
**BurstRings.cs** uses: PremultipliedTexture
  class BurstRing
    +Style:BurstRingStyle +Position:Vector2 +Velocity:Vector2 +Rotation:float +SizeScale:float +Size:float +Age:int +Life:int +Color:Color +TexturePath:string +Progress:float +CurrentSize:float
  abstract class BurstRingStyle
    +TexturePath:string[v] +StartSize:float[v] +EndSize:float[v] +ExpandPower:float[v] +Stretch:Vector2[v] +SizeVariation:float[v] +Anchor:Vector2[v] +RotationOffset:float[v] +LifeTicks:int[v] +LifeVariation:float[v] +Speed:float[v] +SpeedVariation:float[v] +Drag:float[v] +Opacity:float[v] +FadeInFraction:float[v] +FadePower:float[v] +Additive:bool[v] +PointSampling:bool[v] +DrawInFront:bool[v] +Light:float[v] +ColorOverLife(Color,float)[v] +Update(BurstRing)[v]
  class DefaultBurstRingStyle : BurstRingStyle
  class BurstRings : ModSystem
    +Spawn<T>(Vector2,Vector2,Color,float?,string)[s] +Spawn(BurstRingStyle,Vector2,Vector2,Color,float?,string)[s] +Load()[ov] +Unload()[ov] +OnWorldUnload()[ov] +PostUpdateEverything()[ov] +PostDrawTiles()[ov]
**CameraShake.cs**
  static class CameraShake
    +Punch(Vector2,float,int,string)[s]
**CarriedNPC.cs**
  class CarriedNPC : GlobalNPC
    +InstancePerEntity:bool[ov] +HoldTick:long +DrawFirstProjectile:int +Held:bool +CanCarry(NPC,float)[s] +Hold(NPC,Vector2,Projectile)[s] +Release(NPC)[s] +ClampToOpenAir(Vector2,Vector2,NPC)[s] +PreAI(NPC)[ov] +CanHitPlayer(NPC,Player,ref int)[ov] +PreDraw(NPC,SpriteBatch,Vector2,Color)[ov]
  interface IDrawnBehindCarried
    +DrawBehindCarried(NPC)
**ClothQuad.cs** uses: VineDraw
  static class ClothQuad
    +Draw(Texture2D,Vector2,Vector2,Vector2,Vector2,Color)[s]
**CloudGore.cs**
  abstract class CloudGore : ModGore
    #Variant:int[ab] #Drag:float[ab] #Rise:float[ab] #SpinMax:float[ab] #GrowPerTick:float[ab] #FadePerTick:int[ab] #LightInfluence:float[ab] #Tint:Color[ab] +Texture:string[ov] +Update(Gore)[ov] +GetAlpha(Gore,Color)[ov]
**Contact.cs**
  static class Contact
    +EntryPoint(Vector2,Vector2,Rectangle)[s]
**CrescentPainter.cs** uses: PixelLine
  static class CrescentPainter
    +Draw(Vector2,float,float,float,float,Color,float)[s]
**DashPlayer.cs** uses: BounceMath, DashSettings, Immunity, Phase, PlayerPull
  enum DashPhase
    {None, Dash, HitStop, Bounce}
  class DashPlayer : ModPlayer
    +Phase:DashPhase +Direction:Vector2 +Settings:DashSettings +Bounced:bool +Begin(Vector2,DashSettings,Action<Vector2, Vector2, bool>,Vector2?) +PreUpdateMovement()[ov] +PostUpdate()[ov] +Bounce(Vector2,bool) +Finish(bool)
**DetachedTrails.cs** uses: AfterimageTrail, PixelTrail, SweepTrail
  class DetachedTrails : ModSystem
    +Hand(PixelTrail)[s] +Hand(SweepTrail)[s] +Hand(AfterimageTrail)[s] +PostUpdateEverything()[ov] +PostDrawTiles()[ov] +OnWorldUnload()[ov] +Unload()[ov]
**EasterEgg.cs**
  static class EasterEgg
    +Zenith:bool[s] +LocalPlayerNamed(string)[s] +Load(string,ref Asset<Texture2D>,ref bool,AssetRequestMode)[s]
**EllipsePath.cs**
  class EllipsePath
    +Axis:Vector2 +Bulge:Vector2 +HalfReach:float +Prepare(Vector2,int,int) +Offset(float,float,float)
**FallBrakePlayer.cs**
  class FallBrakePlayer : ModPlayer
    +Request(float,float) +PreUpdateMovement()[ov]
**FlareParticles.cs**
  abstract class FlareParticleStyle
    +AssetPath:string[ab] +LifeTicks:int[v] +PeakScale:float[v] +GrowFraction:float[v] +SpinMin:float[v] +SpinMax:float[v] +Opacity:float[v] +Light:float[v] +MaxParticles:int[v] +FadeStart:float[v] +GrowPower:float[v]
  class FlareParticleSet
    +Style:FlareParticleStyle +IsEmpty:bool +MoveTo(Vector2) +Add(Vector2,Color) +Tick() +Draw()
    class Flare
      +Position:Vector2 +Rotation:float +Spin:float +Age:int +Life:int +Color:Color
  class DetachedFlares : ModSystem
    +Hand(FlareParticleSet)[s] +PostUpdateEverything()[ov] +PostDrawTiles()[ov] +OnWorldUnload()[ov] +Unload()[ov]
**HeldAim.cs**
  static class HeldAim
    +Capture(Player)[s] +ToWorld(Player,float)[s] +FromWorld(Player,float)[s] +ToWorldDirection(Player,float)[s] +Facing(float)[s]
**HeldIdleSwordPlayer.cs** uses: HeldIdleSwordProjectile, ReworkToggle
  class HeldIdleSwordPlayer : ModPlayer
    +PostUpdate()[ov]
**HeldIdleSwordProjectile.cs** uses: HeldSwordIdle, HeldSwordPose
  abstract class HeldIdleSwordProjectile : ModProjectile
    +Texture:string[ov] +Holds(int)[ab] #SwingType:int[ab] #ReadyArmDeg:float[ab] #ReadyTiltDeg:float[ab] #SwordScale:float[ab] #DrawBlade(Texture2D,Vector2,float,Vector2,float,SpriteEffects,Color)[ab] #IdleBobTicks:int[v] #IdleBobDeg:float[v] #IdleEase:float[v] #ReturnDelayTicks:int[v] #Hidden(Player)[v] #SwingOwnsSword(Projectile)[v] #TryGetSwingPose(Projectile,out float,out float)[v] +AI()[ov] +Tick() +PreDraw(ref Color)[ov]
**HeldIdleSwordSystem.cs** uses: HeldIdleSwordProjectile
  class HeldIdleSwordSystem : ModSystem
    +PostUpdateEverything()[ov]
**HeldSpearProjectile.cs** uses: AimSpread, DetachedTrails, HeldAim, Mode, RemoteHitTracker, SegmentHit, SpearPose, SweepTrail, ThrustChain, ThrustFx, ThrustPalette, ThrustPlayer, ThrustTimeline, ThrustTrailStyle
  abstract class HeldSpearProjectile : ModProjectile
    #ItemType:int[ab] #Chain:ThrustChain[ab] #Reach:float[ab] #Palette:ThrustPalette[ab] #SpearScale:float[v] #GripFraction:float[v] #HitWidth:float[v] #RetargetEachThrust:bool[v] #TrailLifeTicks:int[v] #TrailRails:int[v] #TrailOpacity:float[v] #PixelSize:float[v] #TrailTaper:float[v] #TrailSideWidth:float[v] #OnThrustStart(int)[v] #OnStrikeStart(int)[v] #OnTipStep(Vector2,Vector2,float)[v] #OnTipHit(NPC,HitInfo,int)[v] #ShouldContinue(int)[v] #ThrustPitch(int)[v] #SpriteRotation:float[v] #HitStartFraction:float[v] #HitLengthFraction:float[v] #DebugHitbox:bool[v] #TipLight:float[v] #SpriteAsset:Asset<Texture2D>[v] #FxHit(Vector2,NPC)[v] #DrawOverSprite(Color)[v] #SpritePivot:Vector2[v] #DrawSpearSprite(Color,float)[v] #ShaftLength()[v] +Texture:string[ov] #Owner:Player #IsOwner:bool #BaseAim:float #Seed:int #Mode:int #EndAge:int #Age:int #ThrustIndex:int #Extension:float #Striking:bool #StrikeTick:int #Butt:Vector2 #Tip:Vector2 #Direction:Vector2 +AI()[ov] +Colliding(Rectangle,Rectangle)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**HeldSwordIdle.cs**
  static class HeldSwordIdle
    +WalkBobPixels:float[s] +WalkBobScale:float[s] +WalkBobEase:float[s] +IsRaisedFrame(int)[s] +WalkShift(Player,ref float)[s] +MovingSpeed:float[s] +SwayEase:float[s] +Step(Player,int,float,float,int,float,float,ref float,ref float,ref float)[s]
**HeldSwordPose.cs**
  static class HeldSwordPose
    +ToWorld(int,float)[s] +Hand(Player,int,float)[s] +BladeDirection(Player,int,float,float)[s] +HandWorld(Player,float)[s] +BladeDirectionWorld(Player,float)[s] +GripShift(float,float,float)[s] +Sprite(Texture2D,int,out Vector2,out float,out SpriteEffects)[s]
**HitMarks.cs** uses: PixelLine
  struct HitMarkStyle
    +Ticks:int +Count:int +MaxMarks:int +Length:float +Width:float +AngleDeg:float +Coverage:float +WidthGrow:float +MaxScale:float +Grid:float +Edge:Color +Glow:Color +Core:Color
  class HitMarkSet
    +Add(HitMarkStyle,Vector2,Vector2,Rectangle) +Tick(HitMarkStyle) +Draw(HitMarkStyle)
    struct Mark
      +Center:Vector2 +Angle:float +Length:float +Width:float +Age:int
**IceFx.cs**
  static class IceFx
    +Burst(Vector2,int,float,float)[s] +Ring(Vector2,int,float,float)[s] +Gather(Vector2,float)[s] +DrawPixel(Vector2,float,Color,float)[s]
**Immunity.cs**
  static class Immunity
    +Grant(Player,int)[s] +Active(Player)[s] +Clear(Player)[s]
  class ImmunityPlayer : ModPlayer
    +TicksLeft:int +ImmuneTo(PlayerDeathReason,int,bool)[ov] +PostUpdate()[ov]
**LagSpine.cs**
  interface ILagSpineSource
    +LagTicks:float +LagPower:float +MaxBendDeg:float +CurlDeg:float +DraggedAngle(float,float) +DirectionOf(float,float)
  static class LagSpine
    +AngleAt(ILagSpineSource,float,float,float,float)[s] +Build(ILagSpineSource,float,Vector2,float,float,float,ref Vector2,int)[s] +PointOn(Vector2,float)[s]
**LatchingChakramProjectile.cs** uses: AfterimageTrail, BoomerangFlight, Contact, DetachedTrails, RemoteHitTracker
  interface IChakramTuning
    +HitCooldownTicks:int +ThrowSpeed:float +BrakeDistance:float +BrakeMinSpeed:float +ReturnAcceleration:float +ReturnDrag:float +ReturnMaxSpeed:float +CatchDistance:float +FlightMaxTicks:int +SpinSpeed:float +BurstFirstDelayTicks:int +BurstIntervalTicks:int +LatchTicks:int +ShredIntervalTicks:int +ShredDamageMultiplier:float +LatchSpinMaxMultiplier:float +ExplosionCount:int +ExplosionSecondDelayTicks:int +AfterimageTicks:int +GlowColor:Color
  abstract class LatchingChakramProjectile : ModProjectile
    #Tune:IChakramTuning[ab] #Art:Asset<Texture2D>[ab] #SpawnRing(bool,float,int)[ab] #LightColor(bool,float)[ab] #FxTrail(Vector2,Vector2,float)[ab] #FxCatch(Vector2)[ab] #FxLatch(Vector2)[ab] #FxShred(Vector2,int)[ab] #FxShredSound(Vector2,float)[ab] #FxExplosion(Vector2)[ab] #FxBlockHit(Vector2)[ab] #FxHit(Vector2)[ab] #FxBurstTick(Vector2)[v] #RingDirection(int,int,float) +CanDamage()[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +Colliding(Rectangle,Rectangle)[ov] +AI()[ov] +OnTileCollide(Vector2)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PostAI()[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
    enum Phase
      {Outbound, Returning, Latched, Spent}
**LiquidState.cs**
  enum LiquidKind
    {None, Water, Lava, Honey, Shimmer}
  static class LiquidState
    +Touching(Player)[s] +HeadUnder(Player)[s] +Kind(Player)[s]
**MetaballLayer.cs** uses: MetaballParticle, MetaballStyle
  class MetaballLayer
    +Style:MetaballStyle +IsEmpty:bool +Spawn(Vector2,Vector2,int,float) +AddBlob(Vector2,float,float) +Tick(int) +Clear() +DrawnThisFrame:bool +Draw() +DrawInBatch()
    struct Blob
      +Position:Vector2 +Radius:float +Heat:float +Stamp:int
**MetaballLayers.cs** uses: MetaballLayer, MetaballStyle
  class MetaballLayers : ModSystem
    +Of<TStyle>()[s] +PostUpdateEverything()[ov] +PostDrawTiles()[ov] +OnWorldUnload()[ov] +Unload()[ov]
**MetaballStyle.cs**
  class MetaballParticle
    +Position:Vector2 +Velocity:Vector2 +Age:int +Life:int +Size:float +Wobble:float
  abstract class MetaballStyle
    +Grid:float[v] +Merge:float[v] +OutlineWidth:float[v] +Bands:int[v] +GlowStrength:float[v] +EdgeCool:float[v] +MaxParticles:int[v] +DrawInProjectile:bool[v] +Rise:float[v] +Drag:float[v] +Wobble:float[v] +SizeOverLife(float)[v] +HeatOverLife(float)[v] +GetFill(float)[ab] +GetOutline()[ab] +GetGlow()[v] +Step(MetaballParticle)[v]
**MetalSparks.cs** uses: SparkStyle, SparkTileMode, Sparks
  static class MetalSparkTuning
    +SparkCount:int[s] +SparkMinSpeed:float[s] +SparkMaxSpeed:float[s] +SparkSpreadDegrees:float[s] +SparkUpBias:float[s] +SparkLength:float[s] +SparkThickness:float[s] +SparkLifeTicks:int[s] +SparkGravity:float[s] +SparkDrag:float[s] +SparkStretchPerSpeed:float[s] +SparkBounciness:float[s] +SparkLight:float[s] +SparkStartWhite:float[s] +SparkEndShade:float[s]
  class MetalSparkStyle : SparkStyle
    +Length:float[ov] +Thickness:float[ov] +LifeTicks:int[ov] +Gravity:float[ov] +Drag:float[ov] +Stretch:bool[ov] +StretchPerSpeed:float[ov] +TileMode:SparkTileMode[ov] +Bounciness:float[ov] +Light:float[ov] +ColorOverLife(Color,float)[ov]
  static class MetalSparks
    +Burst(Vector2,Vector2,Color,int)[s]
**NpcHold.cs**
  class NpcHold : GlobalNPC
    +InstancePerEntity:bool[ov] +HoldTick:long +Held:bool +Hold(NPC)[s] +PreAI(NPC)[ov] +PostAI(NPC)[ov]
**OrbitRing.cs**
  static class OrbitRing
    +Angle(float,int,int,float)[s] +Position(Vector2,float,float)[s] +Rank(Projectile,out int,Func<Projectile, bool>)[s]
**PixelFan.cs** uses: PixelLine
  enum FanLook
    {Soft, Ribbon, Filled, Rails}
  static class PixelFan
    +Expand(float,float,float,float)[s] +Draw(Vector2,Vector2,float,float,int,float,int,Func<float, float, Color>,bool,FanLook,int,float,float,float,float)[s]
**PixelLine.cs**
  static class PixelLine
    +Draw(Vector2,float,int,float,Func<float, float>,Func<float, Color>,bool)[s]
    struct Span
      +Y:int +X0:int +X1:int +Order:int +Color:Color
**PixelOutline.cs**
  static class PixelOutline
    +Pulse(int,int,float,float)[s] +DrawGlow(Texture2D,Vector2,float,float,SpriteEffects,int,Color,float)[s] +Draw(Texture2D,Vector2,float,Vector2,float,SpriteEffects,int,float,float,float,Color,Color)[s]
**PixelShaderFx.cs**
  class PixelShaderParams
    +Grid:float +Time:float +Seed:float +Progress:float +Intensity:float +Bands:float +Ellipse:bool +ColorA:Color +ColorB:Color +ColorC:Color +Params:Vector4 +Params2:Vector4 +Ramp:Texture2D +Blend:BlendState +FallbackColor:Color +Configure:Action<Effect>
  static class PixelShaderFx
    +Draw(string,Vector2,int,int,PixelShaderParams)[s] +Draw(string,Vector2,int,PixelShaderParams)[s] +Set(Effect,string,float)[s] +Set(Effect,string,Vector2)[s] +Set(Effect,string,Vector3)[s] +Set(Effect,string,Vector4)[s]
**PixelTrail.cs** uses: PixelLine
  abstract class PixelTrailStyle
    +Grid:float[v] +LifeTicks:int[v] +Layers:int[v] +Jitter:float[v] +Smoothing:bool[v] +GetWidth(int,float)[ab] +GetColor(int,float)[ab] +Update(PixelTrail)[v]
  class PixelTrail
    +Style:PixelTrailStyle +IsOwner:bool +Anchor:Func<Vector2> +Count:int +IsEmpty:bool +Clock:int +PointAt(int) +AgeAt(int) +Add(Vector2) +FadeWithin(int) +Tick() +Draw()
**PlayerDash.cs** uses: Afterimage, DashPhase, DashPlayer, Phase
  struct DashSettings
    +Speed:float +Ticks:int +BounceOnTile:bool +BounceSpeed:float +HitStopTicks:int +BounceTicks:int +ImmuneTicks:int +GrazeCos:float +BounceDrag:float +ImmuneTailTicks:int +ArriveDistance:float +StuckTicks:int +PassPlatforms:bool +ImpulseKeep:float
  static class PlayerDash
    +Begin(Player,Vector2,DashSettings,Action<Vector2, Vector2, bool>,Vector2?)[s] +Bounce(Player,Vector2)[s] +End(Player)[s] +IsDashing(Player)[s] +Afterimage(Player)[s]
**PlayerPull.cs** uses: Immunity
  static class PlayerPull
    +Protect(Player,int)[s] +DragPlayer(Player,Vector2,int,bool)[s] +HoldFall(Player)[s] +SetTarget(Player,Vector2,float,bool)[s] +ClearTarget(Player)[s] +StepThroughPlatforms(Player)[s] +TargetActive(Player)[s]
  class PlayerPullPlayer : ModPlayer
    +ProtectTicks:int +TargetPoint:Vector2 +TargetMaxStep:float +TargetThroughPlatforms:bool +TargetStamp:long +DragVelocity:Vector2 +DragStamp:long +TargetFresh:bool +DragFresh:bool +PreUpdateMovement()[ov] +PostUpdate()[ov]
**PopPhysics.cs**
  struct PopTune
    +Gravity:float +MaxFallSpeed:float +AirDrag:float +GroundFriction:float +GroundSpinKeep:float +BounceKeep:float +SettleSpeed:float +MagnetAccel:float +MagnetDamp:float +MagnetMaxSpeed:float
  static class PopPhysics
    +Seed(Projectile)[s] +PopVelocity(float,float,float)[s] +Start(Projectile,float,float)[s] +PopInScale(int,int)[s] +Magnet(Projectile,Vector2,PopTune)[s] +Step(Projectile,ref float,bool,PopTune)[s] +Bounce(Projectile,Vector2,PopTune)[s]
**PremultipliedTexture.cs**
  class PremultipliedTexture
    +Texture() +Dispose()
**RemoteHitTracker.cs**
  class RemoteHitTracker
    +Update(Projectile,int,Action<NPC>) +TouchOnce(Projectile,Action<NPC>)[s]
**SegmentHit.cs**
  static class SegmentHit
    +Overlaps(Rectangle,Vector2,Vector2,float)[s] +Sweep(Rectangle,Vector2,Vector2,Vector2,Vector2,float,int)[s] +ClosestPoint(Vector2,Vector2,Vector2)[s] +ClearLocalImmunity(Projectile)[s]
**Snarable.cs**
  static class Snarable
    +CanBite(NPC)[s] +CanGrip(NPC,float)[s]
**Sparks.cs** uses: PixelLine, PremultipliedTexture
  enum SparkTileMode
    {Pass, Die, Bounce, Stick}
  class Spark
    +Style:SparkStyle +Position:Vector2 +Velocity:Vector2 +Rotation:float +Spin:float +Size:float +Age:int +Life:int +Color:Color +TexturePath:string +Stuck:bool +Dead:bool +History:List<Vector2> +Progress:float
  abstract class SparkStyle
    +TexturePath:string[v] +Length:float[v] +Thickness:float[v] +SizeVariation:float[v] +Anchor:float[v] +Opacity:float[v] +Additive:bool[v] +CoreScale:float[v] +CoreColor:Color[v] +Light:float[v] +DrawInFront:bool[v] +FaceVelocity:bool[v] +SpinMax:float[v] +Stretch:bool[v] +StretchPerSpeed:float[v] +MinStretch:float[v] +MaxStretch:float[v] +LifeTicks:int[v] +LifeVariation:float[v] +Gravity:float[v] +Drag:float[v] +MaxFallSpeed:float[v] +TileMode:SparkTileMode[v] +Bounciness:float[v] +TrailTicks:int[v] +TrailGrid:float[v] +TrailWidth(float)[v] +TrailColor(Color,float)[v] +ScaleOverLife(float)[v] +ColorOverLife(Color,float)[v] +Update(Spark)[v] +OnDeath(Spark)[v]
  class Sparks : ModSystem
    +Spawn<T>(Vector2,Vector2,Color,string)[s] +Burst<T>(Vector2,Vector2,float,int,float,float,Color,string)[s] +Spawn(SparkStyle,Vector2,Vector2,Color,string)[s] +Load()[ov] +Unload()[ov] +OnWorldUnload()[ov] +PostUpdateEverything()[ov] +PostDrawTiles()[ov]
**SpearPose.cs** uses: HeldSwordPose
  static class SpearPose
    +Arm(Player,float)[s] +Hand(Player,float)[s] +DrawSprite(Texture2D,Vector2,float,int,float,Color,float,Vector2,float)[s] +SpriteData(Texture2D,Vector2,float,int,float,Color,float)[s]
**SpriteSilhouette.cs**
  class SpriteSilhouette : ModSystem
    +Of(Texture2D)[s] +Unload()[ov] +OnWorldUnload()[ov]
**SweepTrail.cs** uses: FanLook, PixelFan, SweepTrailDefaults
  abstract class SweepTrailStyle
    +Grid:float[v] +LifeTicks:int[v] +WidthRampTicks:int[v] +Rails:int[v] +TaperFraction:float[v] +Smoothing:bool[v] +Look:FanLook[v] +SoftFeatherPx:float[v] +RibbonLayers:int[v] +RibbonShrink:float[v] +RibbonWidthScale:float[v] +RibbonGain:float[v] +Fade:SweepFade[v] +TailLifeScale:float[v] +GetColor(float,float)[ab] #Falloff(float)[s] #ThreeStop(float,Color,Color,Color)[s]
  enum SweepFade
    {Uniform, TailFirst}
  class SweepTrail
    +Style:SweepTrailStyle +IsOwner:bool +Count:int +IsEmpty:bool +Add(Vector2,Vector2,float,float) +AddBlade(Vector2,Vector2,float,float,float,float,float) +AddSegment(Vector2,Vector2,float,float,float,float) +Tick() +Draw()
**SweepTrailDefaults.cs**
  static class SweepTrailDefaults
    +RampTicks:int[s]
**SwingMath.cs**
  static class SwingMath
    +Part(float,float,int)[s] +Smooth(float)[s] +Swing(float,float)[s] +PitchOf(float,float)[s]
**ThrowArc.cs** uses: HeldSwordPose
  static class ThrowArc
    +AimArm(int,float)[s] +Arm(float,float,float,float,float,int,int,int)[s] +Blade(float,float,int,int)[s] +Velocity(Vector2,Vector2,float,float,int,float)[s]
**ThrownNPC.cs** uses: CameraShake, CarriedNPC, Snarable
  interface IThrownNpcTuning
    +AiOffTicks:int +Gravity:float +MaxFall:float +ImpactReferenceSpeed:float +ImpactMinSpeed:float +ImpactCooldownTicks:int +ImpactDamageMultiplier:float +ImpactMaxMultiplier:float +ImpactShake:float +CollisionMinSpeed:float +CollisionPadding:float +CollisionVictimDamageMultiplier:float +CollisionThrownDamageMultiplier:float +CollisionKnockback:float +ImpactFx(Vector2,Vector2,float)
  class ThrownNPC : GlobalNPC
    +InstancePerEntity:bool[ov] +LaunchTick:long +ImpactOwner:int +ImpactBaseDamage:int +Launched:bool +Launch(NPC,Vector2,int,int,IThrownNpcTuning)[s] +PreAI(NPC)[ov] +CanHitPlayer(NPC,Player,ref int)[ov]
**ThrustChain.cs** uses: ThrustTimeline
  struct ThrustChain
    +Timeline:ThrustTimeline +Count:int +GapTicks:int +SpreadDeg:float +CooldownTicks:int +Endless:bool +PeriodTicks:int +FiniteTotalTicks:int +IsFinished(int) +Locate(int,out int,out int) +EndOfThrust(int)
**ThrustFx.cs**
  struct ThrustPalette
    +Core:Color +Mid:Color +Halo:Color +DustA:int +DustB:int
  static class ThrustFx
    +PlayThrust(Vector2,float)[s] +TipStreak(Vector2,Vector2,ThrustPalette)[s] +HitSpark(Vector2,ThrustPalette)[s]
**ThrustPlayer.cs**
  class ThrustPlayer : ModPlayer
    +CooldownUntil:uint +CooldownItem:int +StartCooldown(int,int) +OnCooldown(int) +CanUse(Player,int,int)[s]
**ThrustTimeline.cs**
  struct ThrustTimeline
    +WindupTicks:int +ThrustTicks:int +HoldTicks:int +RecoverTicks:int +PullBack:float +EasePower:float +TotalTicks:int +StrikeStart:int +StrikeEnd:int +IsStriking(int) +Extension(int)
**ThrustTrailStyle.cs** uses: SweepTrailStyle, ThrustPalette
  class ThrustTrailStyle : SweepTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +TaperFraction:float[ov] +RibbonShrink:float[ov] +GetColor(float,float)[ov]
**TileDust.cs**
  static class TileDust
    +IsSolid(int,int)[s] +TypeOf(int,int,out int)[s]
**TileProbe.cs**
  static class TileProbe
    +FindTileBelow(float,float,float,out Vector2)[s] +FindTileBelow(float,float,float,float,out Vector2)[s] +FindWall(Vector2,float,out Vector2)[s]
**TileSound.cs**
  static class TileSound
    +PlayHit(int,int)[s]
**VineCoil.cs** uses: VineDraw
  struct VineCoilStyle
    +SmoothChain:Texture2D +SpinyChain:Texture2D +SmoothHead:Texture2D +SpinyHead:Texture2D +SmoothScale:float +SpinyScale:float +HeadScale:float +HeadForwardPx:float +ChainEndTrimPx:float +RadiusScale:float +RadiusPad:float +MaxLoops:float +Drift:float +Samples:int
  static class VineCoil
    +Draw(NPC,VineCoilStyle,ref Vector2,float,float,int,float,float)[s]
**VineDraw.cs**
  static class VineDraw
    +BeginMesh()[s] +EndMesh()[s] +DrawStrip(Texture2D,Vector2,int,float,float,float,float,float)[s] +DrawHead(Texture2D,Vector2,float,float,Color,float)[s]
**WedgeHit.cs**
  static class WedgeHit
    +BodyTouches(Rectangle,Vector2,Vector2,float)[s] +Touches(Rectangle,Vector2,Vector2,float,Vector2,Vector2,float,float)[s] +InTriangle(Vector2,Vector2,Vector2,Vector2)[s]

### Common/Chain/
**VerletChain.cs** uses: Span
  struct VerletChainSettings
    +Gravity:float +Damping:float +HeadMass:float +Iterations:int +GravDir:float +HeadBoxPx:int +Friction:float
  class VerletChain
    +Count:int +this:Vector2 +Head:Vector2 +Ready:bool +HeadTouching:bool +TouchNormal:Vector2 +Move(Vector2,Vector2,int,out bool,out bool)[s] +SetHeadVelocity(Vector2) +Step(Vector2,float,float,VerletChainSettings,Vector2?)

### Common/ChargedBlade/
**ChargedBladeImpale.cs** uses: CameraShake, CarriedNPC, HeldAim, HeldSwordPose, IImpaleTuning, Snarable
  abstract partial class ChargedBladeProjectile
    #ImpaleTune:IImpaleTuning[v] #ImpaleAvailable(Player)[v] #ChargeSpeedScale(Player,float)[v] #FxImpaleWindup(Vector2)[v] #FxImpalePierce(Vector2,Vector2,bool)[v] #FxImpaleBeat(Vector2,int)[v] #FxImpaleFinish(Vector2)[v] #FxImpaleHold(Vector2,Vector2,Vector2,float,int)[v] #OnImpaleFinish(Player,Vector2)[v]
**ChargedBladePose.cs**
  struct ChargedBladePose
    +SpritePosition:Vector2 +SpriteRotation:float +SpriteOrigin:Vector2 +SpriteSize:Vector2 +Scale:float +Effects:SpriteEffects +Hand:Vector2 +Tip:Vector2 +TipMotion:Vector2 +Direction:Vector2 +Charge:float +Outline:float +Striking:bool +Ticks:int +ToWorld(Vector2)
**ChargedBladeProjectile.cs** uses: CameraShake, ChargedBladePose, ChargedBladeTrailStyle, DetachedTrails, HeldAim, HeldSwordIdle, HeldSwordPose, IBehindHandDrawer, IChargedBladeTuning, IDrawnBehindCarried, PixelFan, PixelOutline, RemoteHitTracker, SweepTrail
  abstract partial class ChargedBladeProjectile : ModProjectile, IDrawnBehindCarried, IBehindHandDrawer
    #Tune:IChargedBladeTuning[ab] #ItemType:int[ab] #OwnerCharge(Player)[ab] #AddOwnerCharge(Player,float)[ab] #CreateTrailStyle()[ab] #DrawsTrail:bool[v] #StabAvailable(Player)[v] #OnStabImpacted(Player)[ab] #FxPlaySwing(Vector2,float)[ab] #FxSwingDust(Vector2,Vector2,float)[ab] #FxHitSpark(Vector2,float)[ab] #FxChargeHit(Vector2)[ab] #FxCharged(Vector2,Vector2)[ab] #FxPlayStabWindup(Vector2)[ab] #FxStabImpact(Vector2)[ab] #FxSparkle(Vector2,Vector2)[ab] #TickVisuals(ChargedBladePose)[v] #DrawAfterBlade(ChargedBladePose)[v] #OnOwnerHit(NPC,HitInfo,bool)[v] #OnOwnerSwingBegan()[v] #OnOwnerDamagingTick()[v] #BladeTouchesBox(Rectangle,float) #GripSideOffset:float[v] #OnOwnerStrikeStart(Vector2,Vector2)[v] #BladeHidden:bool[v] #BladeGrow:float[v] #SwingTimeScale:float #OnSwingBegan()[v] #FirstSwingDown:bool[v] #SpriteAsset:Asset<Texture2D>[v] #SpriteOverride:Texture2D[v] #SpriteBehindHand:bool[v] #QueueBehindHandGlow(ref PlayerDrawSet,Texture2D,ChargedBladePose)[v] #CustomPoseActive:bool[v] #CustomPose(Player,int,float,float,out float,out float)[v] #TintSword(Color)[v] #OutlineLight(float)[v] #SwingLight(float)[v] #TrailLag(bool)[v] #StrikeProgress:float #InStrikePhase:bool +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +AI()[ov] +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +DrawBehindCarried(NPC) +PreDraw(ref Color)[ov] +AddBehindHandDrawData(ref PlayerDrawSet)
**ChargedBladeTrailStyle.cs** uses: SweepTrailStyle
  abstract class ChargedBladeTrailStyle : SweepTrailStyle
    +Charge:float
**IChargedBladeTuning.cs**
  interface IChargedBladeTuning
    +ReadyArmDeg:float +ReadyTiltDeg:float +BladeLength:float +SwingLowDeg:float +SwingHighDeg:float +TiltLowDeg:float +TiltHighDeg:float +ChainAnticipateTicks:int +AnticipateTicks:int +ChainAnticipateDeg:float +AnticipateDeg:float +SwingTicks:int +RecoverTicks:int +SwingEasePower:float +OvershootDeg:float +AnticipateTiltDeg:float +SwordScale:float +ChargedAt:float +ChargeSyncStep:float +ChargeShowEase:float +OutlineFade:float +IdleBobTicks:int +IdleBobDeg:float +IdleEase:float +StabBlendOut:float +SparkleChance:float +FlashTicks:int +StabBufferTicks:int +StabTurnTicks:int +StabAimTicks:int +StabPlungeTicks:int +StabArmDeg:float +StabChestOffsetY:float +StabAimDistance:float +StabDepth:float +StabShake:float +StabHoldTicks:int +StabHitShake:float +MaxSpeedScale:float +SpeedCurvePower:float +AttackSpeedInfluence:float +MinSpeed:float +MaxSpeed:float +TrailSamplesPerTick:int +TrailLagTicks:float +TrailOuter:float +TrailInnerLow:float +TrailInnerHigh:float +TrailExpandBy:float +SweepHitSteps:int +HitLengthScale:float +HitWidth:float +DamageMultiplier:float +KnockbackMultiplier:float +HitShake:float +ChargePerHit:float +GripOffset:float +GlowMaxAlpha:float +OutlineColor:Color +GlowScale:float +OutlinePulseTicks:int +OutlineMin:float +OutlineMax:float +OutlineWidth:float +OutlineCoreColor:Color +CoreColor:Color +ShowBladeDebug:bool
**IImpaleTuning.cs**
  interface IImpaleTuning
    +ImpaleBufferTicks:int +ImpaleWindupTicks:int +ImpaleWindupArmDeg:float +ImpaleSwingEndDeg:float +ImpaleBladeAngleDeg:float +ImpaleWindupPull:float +ImpaleSwingTicks:int +ImpaleSwingLerp:float +ImpaleReach:float +ImpaleMaxSize:float +ImpaleWaitTicks:int +ImpaleMissTicks:int +ImpaleSeatTicks:int +ImpaleAnchorFraction:float +ImpaleBeats:int +ImpaleBeatTicks:int +ImpaleRisePortion:float +ImpaleHeldAngleDeg:float +ImpaleShake:float +ImpaleShakeGrowth:float +ImpaleFinishTicks:int +ImpaleHitShake:float +ImpaleBeatShake:float +ImpaleStabDamageMultiplier:float +ImpaleBeatDamageMultiplier:float

### Common/Flail/
**FlailFx.cs**
  abstract class FlailFx
    +ChargeGather(Vector2,int,float)[ab] +SpinEmbers(Vector2,Vector2,int,float)[ab] +TierComplete(Vector2,int)[ab] +ThrowWhoosh(Vector2,int)[ab] +ApexJingle(Vector2,int)[ab] +Caught(Vector2,int)[ab] +Fizzle(Vector2)[ab] +LockedChain(Vector2)[ab] +Mistimed(Vector2)[ab] +CatchHead(Vector2)[ab] +FlightDust(Vector2,Vector2,int)[ab] +SpecialLaunch(Vector2)[ab] +HitSparks(Vector2,int)[ab] +DrawLayers()[ab] +SpinWhoosh(Vector2,int,float)[v]
**FlailGlobalItem.cs** uses: FlailProjectile, Phase, ReworkToggle
  abstract class FlailGlobalItem : GlobalItem
    #ItemType:int[ab] #ProjectileType:int[ab] +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**FlailProjectile.cs** uses: AfterimageTrail, DetachedTrails, FlailFx, FlailTrailStyle, FlailTuning, PixelTrail, PixelTrailStyle, RemoteHitTracker
  abstract class FlailProjectile : ModProjectile
    #ItemType:int[ab] #Tuning:FlailTuning[ab] #Fx:FlailFx[ab] #BeginSpecial(Player)[ab] #UpdateSpecial(Player)[ab] #OnFlailHit(NPC,HitInfo,int)[v] #CreateTrailStyle(int)[v] #SweepsPath:bool[v] #RestartsOnHold:bool[v] #HeadTextureOverride()[v] #ChainTextureOverride()[v] +Encode(Phase,int)[s] #CurrentPhase:Phase #Sub:int #AimAngle:float #AimReach:float #Owner:Player #IsOwner:bool #phaseTimer:int #headRotation:float #flash:float #trail:PixelTrail #lockedDamage:int #EllipsePoint(float,Vector2,float) +AI()[ov] #NewTrail(int) #EndSpecial() +PostAI()[ov] #HeadHidden:bool[v] #ChainHidden:bool[v] +Colliding(Rectangle,Rectangle)[ov] +CanDamage()[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
    enum Phase
      {Charge, Throw, Caught, Special, Retract, Fail}
    enum FailReason
      {Undercharged, LockedChain, Mistimed}
**FlailTrailStyle.cs** uses: FlailTuning, PixelTrailStyle
  class FlailTrailStyle : PixelTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Layers:int[ov] +Jitter:float[ov] +GetWidth(int,float)[ov] +GetColor(int,float)[ov]
**FlailTuning.cs**
  abstract class FlailTuning
    +ChargeTicks(int)[v] +MinReach:float[v] +MaxReach:float[v] +EllipseWidthRatio:float[v] +ThrowSpeed(int)[v] +ReleaseBlendTicks:int[v] +MinHalfTicks:int[v] +TierDamageMultiplier(int)[v] +HitCooldownTicks:int[v] +SpinWhooshAngle:float[v] +SpinHitPeriodFraction:float[v] +SpinDamageMultiplier(int)[v] +HeadSize:float[v] +SpinRadiusMin:float[v] +SpinRadiusMax:float[v] +SpinRadiusSmoothing:float[v] +SpinOmegaStart(int)[v] +SpinOmegaEnd(int)[v] +SpecialMinReach:float[v] +SpecialMaxReach:float[v] +SpecialPathDamageMultiplier:float[v] +SpecialHangTicks:int[v] +RetractSpeed:float[v] +CatchDistance:float[v] +FailRetractSpeed:float[v] +PixelSize:float[v] +TrailLifeTicks:int[v] +TrailWidth(int)[v] +TrailJitter:float[v] +AfterimageTicks:int[v] +FlashTicks:int[v] +GlowColor(int)[ab] +HotColor(int)[ab] +LightColor:Vector3[ab] +TintLight(Vector3)[v] +ChainName:string[ab] #Pick<T>(int,T,T,T)[s]

### Common/Net/
**IwrNet.cs** uses: BatBatGustNet, BoneSwordPlayer, CandyCaneSwordPlayer, CandyPickup, IwrPacket, MandibleBladeNet, UmbrellaPlayer
  static class IwrNet
    +Start(IwrPacket)[s] +Handle(BinaryReader,int)[s]
**IwrPacket.cs**
  enum IwrPacket : byte
    {CandyPickupRequest, CandyPickupGrant, CandyNext, UmbrellaDeflect, MandibleSnap, MandibleRingPush, BoneSwordState, BatBatGustPush}

### Common/Rework/
**GiveWeaponsCommand.cs** uses: ReworkRegistry, ReworkToggle
  class GiveWeaponsCommand : ModCommand
    +Type:CommandType[ov] +Command:string[ov] +Description:string[ov] +Action(CommandCaller,string,string)[ov]
**ReworkGridElement.cs** uses: ReworkGridTuning, ReworkRegistry
  class ReworkGridElement : ConfigElement<List<ItemDefinition>>
    +OnBind()[ov] +LeftClick(UIMouseEvent)[ov] +ScrollWheel(UIScrollWheelEvent)[ov] +Update(GameTime)[ov] #DrawSelf(SpriteBatch)[ov]
    enum FilterMode
      {All, Active, Inactive}
    class GridLine
      +Level:int +Key:string +Label:string +Collapsed:bool +Cells:List<int>
**ReworkGridTuning.cs**
  static class ReworkGridTuning
    +CellSize:int[s] +CellGap:int[s] +VisibleRows:int[s] +HeaderHeight:int[s] +EdgePadding:int[s] +ScrollbarSpace:int[s] +BottomPadding:int[s] +IconPadding:int[s] +ControlsHeight:int[s] +ButtonHeight:int[s] +ControlGap:int[s] +FilterWidth:int[s] +ToggleAllWidth:int[s] +SearchMinWidth:int[s] +SearchMaxLength:int[s] +ControlTextScale:float[s] +GridTop:int[s] +ButtonTextOffsetY:int[s] +HeaderIndent:int[s] +HeaderTextOffsetY:int[s] +HeaderScale(int)[s] +TriangleScale(int)[s] +TriangleGap:int[s] +TriangleOffsetX:int[s] +TriangleOffsetY:int[s] +HeaderLineAlpha(int)[s] +ClassOrder:string[s] +ProgressionOrder:string[s] +SubclassOrder:string[s] +SaveNoticeMilliseconds:int[s] +InactiveIconAlpha:float[s] +HoverBrighten:float[s] +ActiveCell:Color[s] +InactiveCell:Color[s] +FallbackCross:Color[s] +ControlColor:Color[s] +HeaderHoverColor:Color[s] +ActiveColor:Color[s] +InactiveColor:Color[s] +MeleeColor:Color[s] +SubHeaderTint:Color[s] +HeaderBackgroundColor:Color[s] +HeaderBackgroundAlpha:float[s] +HeaderBackgroundInset:int[s] +ClassColor(string)[s] +SubHeaderLerp(int)[s] +HeaderColor(string,int)[s] +SearchFocusedColor:Color[s]
**ReworkRegistry.cs** uses: ReworksToggleConfig
  class ReworkRegistry : ModSystem
    +ItemTypes:HashSet<int> +Folders:Dictionary<int, string> +SaveNoticeAt:long +Add(int,string) +SameTypes(List<ItemDefinition>,List<ItemDefinition>)[s] +IsDisabled(int) +PostSetupContent()[ov]
**ReworkToggle.cs** uses: ReworkRegistry
  static class ReworkToggle
    +Applies(int,bool,string,string)[s] +WeaponFolder(string)[s] +IsActive(int)[s] +Holds(Player,int)[s]
**ReworksToggleConfig.cs** uses: Mode, ReworkGridElement, ReworkRegistry
  class ReworksToggleConfig : ModConfig
    +Mode:ConfigScope[ov] +DisabledReworks:List<ItemDefinition> +Clone()[ov] +NeedsReload(ModConfig)[ov] +AcceptClientChanges(ModConfig,int,ref NetworkText)[ov] +OnChanged()[ov]

### Common/Rope/
**IRopeLook.cs**
  interface IRopeLook
    +RopePoints:int +RopeMinLength:float +RopeDamping:float +RopeIterations:int +RopeCollides:bool +RopeSubdivisions:int +RopeStripePieces:int +RopeWidth:float +RopeOutlineWidth:float +RopeColor:Color +RopeAltColor:Color +RopeOutlineColor:Color
**VerletRope.cs** uses: IRopeLook
  class VerletRope
    +MainOverride:Color? +AltOverride:Color? +OutlineOverride:Color? +Straight(Vector2,Vector2) +Update(Vector2,Vector2,float,float,float) +Tighten(Vector2,Vector2,float) +TightenAlong(Vector2,IReadOnlyList<Vector2>,Vector2,float) +Draw(Texture2D) +DrawPolyline(Texture2D,IReadOnlyList<Vector2>)

### Common/Umbrella/
**UmbrellaDeflectedGlobalProjectile.cs** uses: UmbrellaHeldProjectile, UmbrellaTuning
  class UmbrellaDeflectSource : EntitySource_ItemUse
    +Original:Projectile
  class UmbrellaDeflectedGlobalProjectile : GlobalProjectile
    +InstancePerEntity:bool[ov] +Deflected:bool +Uid:int +OnSpawn(Projectile,IEntitySource)[ov] +PreAI(Projectile)[ov] +PostAI(Projectile)[ov] +PreDraw(Projectile,ref Color)[ov] +OnKill(Projectile,int)[ov] +SendExtraAI(Projectile,BitWriter,BinaryWriter)[ov] +ReceiveExtraAI(Projectile,BitReader,BinaryReader)[ov]
**UmbrellaFx.cs** uses: CameraShake, MetalSparks, UmbrellaTuning
  static class UmbrellaFx
    +Windup(Vector2)[s] +Pop(UmbrellaTuning,Vector2,Vector2,float)[s] +Fold(UmbrellaTuning,Vector2)[s] +Glide(UmbrellaTuning,Vector2,Vector2,float)[s] +Deflect(UmbrellaTuning,Vector2,Vector2)[s] +Break(UmbrellaTuning,Vector2,Vector2,Func<Vector2>)[s] +Smoulder(UmbrellaTuning,float,Func<Vector2>)[s] +Repair(UmbrellaTuning,Vector2,Func<Vector2>)[s] +TombThud(Vector2,float)[s] +TombShatter(Vector2)[s]
**UmbrellaPlayer.cs** uses: HeldAim, IwrNet, IwrPacket, ReworkToggle, TragicUmbrellaHeldProjectile, TragicUmbrellaTombProjectile, TragicUmbrellaTuning, UmbrellaDeflectSource, UmbrellaDeflectedGlobalProjectile, UmbrellaFx, UmbrellaHeldProjectile, UmbrellaProjectile, UmbrellaTuning
  class UmbrellaPlayer : ModPlayer
    +OpenHeld:bool +Find(Player)[s] +SlowStrength(Player,UmbrellaTuning,float)[s] +PreUpdateMovement()[ov] +PostUpdate()[ov] +CanBeHitByProjectile(Projectile)[ov] +ReadDeflect(BinaryReader,int)[s] +UpdateDead()[ov] +OnEnterWorld()[ov] +HideDrawLayers(PlayerDrawSet)[ov]
    class Wear
      +Taken:int +Broken:int
**UmbrellaProjectile.cs** uses: HeldAim, HeldSwordPose, IBehindHandDrawer, PixelLine, ReworkToggle, SegmentHit, UmbrellaFx, UmbrellaPlayer, UmbrellaTuning
  abstract class UmbrellaProjectile : ModProjectile, IBehindHandDrawer
    +Closed:int[c] +Opening:int[c] +Open:int[c] +Closing:int[c] +Broken:int[c] +Tune:UmbrellaTuning[ab] +ItemType:int[ab] #ClosedHeadPath:string[ab] #OpenHeadPath:string[ab] #ClosedStickPath:string[ab] #OpenStickPath:string[ab] #BrokenHeadPath:string[ab] +Texture:string[ov] +State:int +Aim:float +OpeningTicks:int +ClosingTicks:int +Kick(float) +HitLines(Player,float,float,out Vector2,out Vector2,out Vector2,out Vector2) +Touches(Rectangle,Player,float,float) +ShouldUpdatePosition()[ov] +CanDamage()[ov] +CanCutTiles()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +AI()[ov] +PreDraw(ref Color)[ov] +AddBehindHandDrawData(ref PlayerDrawSet)
**UmbrellaTrailStyle.cs** uses: PixelTrailStyle, UmbrellaTuning
  class UmbrellaTrailStyle : PixelTrailStyle
    +LifeTicks:int[ov] +GetWidth(int,float)[ov] +GetColor(int,float)[ov]
**UmbrellaTuning.cs**
  class UmbrellaTuning
    +OpenDamageMult:float[v] +OpenKnockbackMult:float[v] +DeflectDamageMult:float[v] +DeflectMinDamageMult:float[v] +CanopyDistance:float[v] +CanopyHalfWidth:float[v] +CanopyThickness:float[v] +ShaftThickness:float[v] +HitStartGrow:float[v] +ShowHitboxDebug:bool[v] +AnticipationTicks:int[v] +ExpandTicks:int[v] +ExpandLingerTicks:int[v] +CloseFlareTicks:int[v] +CloseFoldTicks:int[v] +ReopenUseTimeMult:float[v] +DeflectDuringAnticipation:bool[v] +DeflectCapacity:int[v] +BrokenTicks:int[v] +BreakShake:float[v] +BreakDustCount:int[v] +SmokeEveryTicks:int[v] +SmokePerPuff:int[v] +SputterEveryTicks:int[v] +SputterKick:float[v] +SlowestFallSpeed:float[v] +NoSlowAngleDeg:float[v] +BrakePerTick:float[v] +DeflectMirrorBounce:bool[v] +DeflectSpeedMult:float[v] +DeflectMinSpeed:float[v] +DeflectMaxSpeed:float[v] +DeflectMaxSize:int[v] +DeflectedLifeTicks:int[v] +DeflectShake:float[v] +GripPoint:Vector2[v] +HeadPivot:Vector2[v] +DrawScale:float[v] +AnticAcross:float[v] +AnticAlong:float[v] +AnticPullPx:float[v] +PopStartAcross:float[v] +PopStartAlong:float[v] +PopOvershoot:float[v] +PopThrustPx:float[v] +FlareAcross:float[v] +FlareAlong:float[v] +FoldStartAcross:float[v] +FoldStartAlong:float[v] +SpringStiffness:float[v] +SpringDamping:float[v] +EquipKick:float[v] +ClosedKick:float[v] +OpenedKick:float[v] +DeflectKick:float[v] +JumpKick:float[v] +LandKickPerSpeed:float[v] +FlutterAmount:float[v] +FlutterRate:float[v] +AimStiffness:float[v] +AimDamping:float[v] +TearSound:SoundStyle[v] +OpenDust:int[v] +OpenDustCount:int[v] +SparkColor:Color[v] +TrailColor:Color[v] +TrailWidth:float[v] +TrailLifeTicks:int[v]

### Content/Buffs/
**GrapeBuff.cs**
  class GrapeBuff : ModBuff
    +Texture:string[ov] +Update(Player,ref int)[ov]
**LightsBaneImbueBuff.cs**
  class LightsBaneImbueBuff : ModBuff
**NightsEdgeShadowArmorBuff.cs** uses: NightsEdgeTuning
  class NightsEdgeShadowArmorBuff : ModBuff
    +Texture:string[ov] +Update(Player,ref int)[ov]
**SugarRushBuff.cs** uses: CandyCaneSwordTuning
  class SugarRushBuff : ModBuff
    +Texture:string[ov] +Update(Player,ref int)[ov]

### Content/Weapons/Melee/PreHardmode/Boomerangs/BloodyMachete/
**BloodyMacheteFx.cs** uses: BloodyMacheteSparkStyle, BloodyMacheteTuning, CameraShake, Sparks, TileSound
  static class BloodyMacheteFx
    +Throw(Vector2,Vector2)[s] +Whoosh(Vector2)[s] +Flick(Vector2,Vector2)[s] +Implant(Vector2)[s] +Bounce(Vector2,int)[s] +Rattle(Vector2,float)[s] +Sparks(Vector2,Vector2)[s] +PullOut(Vector2)[s] +Catch(Vector2)[s] +Vanish(Vector2)[s] +Latch(Vector2,Vector2)[s] +FrenzyHit(Vector2,Vector2,float)[s] +Snap(Vector2,Vector2)[s] +LatchLost(Vector2)[s] +Hit(Vector2)[s]
**BloodyMacheteGlobalItem.cs** uses: BloodyMacheteProjectile, BloodyMacheteThrowProjectile, BloodyMacheteTuning, ReworkToggle
  class BloodyMacheteGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov]
**BloodyMacheteProjectile.cs** uses: AfterimageTrail, BloodyMacheteFx, BloodyMacheteTrailStyle, BloodyMacheteTuning, Contact, DetachedTrails, PixelOutline, PixelTrail, RemoteHitTracker, TileProbe
  class BloodyMacheteProjectile : ModProjectile
    +Flying:int[c] +Implanted:int[c] +Latched:int[c] +Returning:int[c] +SnapReturn:int[c] +Texture:string[ov] +AI()[ov] +ShouldUpdatePosition()[ov] +CanDamage()[ov] +CanHitNPC(NPC)[ov] +CanHitPvp(Player)[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +DrawBehind(int,List<int>,List<int>,List<int>,List<int>,List<int>)[ov] +DrawBlade(Vector2,float,int,Color)[s] +PreDraw(ref Color)[ov]
**BloodyMacheteSparkStyle.cs** uses: BloodyMacheteTuning, MetalSparkStyle
  class BloodyMacheteSparkStyle : MetalSparkStyle
    +ColorOverLife(Color,float)[ov]
**BloodyMacheteThrowProjectile.cs** uses: BloodyMacheteFx, BloodyMacheteProjectile, BloodyMacheteTuning, HeldSwordPose, ThrowArc
  class BloodyMacheteThrowProjectile : ModProjectile
    +Texture:string[ov] +CanDamage()[ov] +AI()[ov] +PreDraw(ref Color)[ov]
**BloodyMacheteTrailStyle.cs** uses: BloodyMacheteTuning, PixelTrailStyle
  class BloodyMacheteTrailStyle : PixelTrailStyle
    +LifeTicks:int[ov] +Layers:int[ov] +GetWidth(int,float)[ov] +GetColor(int,float)[ov]
**BloodyMacheteTuning.cs**
  static class BloodyMacheteTuning
    +ThrowDamageFactor:float[s] +ReturnDamageFactor:float[s] +ThrowKnockbackFactor:float[s] +ReturnKnockbackFactor:float[s] +FrenzyDamageFactor:float[s] +SnapDamageFactor:float[s] +SnapKnockbackFactor:float[s] +BleedTicks:int[s] +HitboxPx:int[s] +BladeLengthPx:float[s] +ShowHitboxDebug:bool[s] +DrawScale:float[s] +SpriteTipAngleDeg:float[s] +GripPx:float[s] +ThrowWindupTicks:int[s] +ThrowSnapTicks:int[s] +ThrowRecoverTicks:int[s] +ThrowRestArmDeg:float[s] +ThrowRaisedArmDeg:float[s] +ThrowAvgSpeed:float[s] +ThrowMinFlightTicks:int[s] +ThrowMaxSpeed:float[s] +Gravity:float[s] +MaxFallSpeed:float[s] +SpinPerSpeed:float[s] +WallBounce:float[s] +WallReachPx:float[s] +BounceMinSpeed:float[s] +BounceShake:float[s] +BloodFlickChance:float[s] +SinkPx:float[s] +VibrateTicks:int[s] +VibrateDeg:float[s] +VibrateSpeed:float[s] +VibrateJitterPx:float[s] +ImplantTicks:int[s] +ImpactShake:float[s] +SparkCount:int[s] +SparkSpreadDeg:float[s] +SparkMinSpeed:float[s] +SparkMaxSpeed:float[s] +SparkColor:Color[s] +SparkEndColor:Color[s] +ReturnStartSpeed:float[s] +ReturnAcceleration:float[s] +ReturnMaxSpeed:float[s] +ReturnCatchDistance:float[s] +ReturnTurnTicks:int[s] +ReturnTimeoutTicks:int[s] +MaxDistancePx:float[s] +LatchSinkPx:float[s] +LatchBehindEnemy:bool[s] +StillTicks:int[s] +FrenzyTicks:int[s] +FrenzyFirstInterval:int[s] +FrenzyLastInterval:int[s] +FrenzyShakePx:float[s] +FrenzyShakeSpeed:float[s] +OutlineMinPx:float[s] +OutlineMaxPx:float[s] +OutlineGlowScale:float[s] +OutlineColor:Color[s] +OutlineCoreColor:Color[s] +EchoFirstInterval:int[s] +EchoLastInterval:int[s] +EchoFirstScale:float[s] +EchoLastScale:float[s] +EchoLifeTicks:int[s] +EchoColor:Color[s] +SnapShake:float[s] +SnapReturnStartSpeed:float[s] +SnapReturnAcceleration:float[s] +SnapReturnMaxSpeed:float[s] +SnapReturnTurnTicks:int[s] +TrailLifeTicks:int[s] +TrailWidth:float[s] +TrailHeadColor:Color[s] +TrailTailColor:Color[s]

### Content/Weapons/Melee/PreHardmode/Boomerangs/CombatWrench/
**CombatWrenchDrawPlayer.cs** uses: CombatWrenchProjectile, CombatWrenchSwingProjectile
  class CombatWrenchDrawPlayer : ModPlayer
    +ModifyDrawInfo(ref PlayerDrawSet)[ov]
**CombatWrenchFx.cs** uses: CameraShake, CombatWrenchTuning, Spark
  static class CombatWrenchFx
    +Rattle(Vector2,float)[s] +Throw(Vector2,Vector2)[s] +Flight(Vector2,Vector2)[s] +Impact(Vector2,Vector2)[s] +Snap(Vector2,Vector2)[s] +Strike(Vector2,Vector2)[s] +Reel(Vector2,bool)[s] +Swing(Vector2,Vector2)[s] +HeavyHit(Vector2,Vector2)[s] +Retract(Vector2)[s] +Catch(Vector2)[s]
    sealed class ReelSound
      +Position:Vector2 +FadeOut() +Update(ActiveSound)
**CombatWrenchGlobalItem.cs** uses: CombatWrenchProjectile, CombatWrenchSwingProjectile, PlayerPullPlayer, ReworkToggle
  class CombatWrenchGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**CombatWrenchProjectile.cs** uses: CarriedNPC, CombatWrenchFx, CombatWrenchRopeLook, CombatWrenchSwingProjectile, CombatWrenchTrailStyle, CombatWrenchTuning, DetachedTrails, EllipsePath, HeldAim, HeldSwordPose, IBehindHandDrawer, PixelTrail, PlayerPull, ReelSound, SegmentHit, Snarable, VerletRope
  class CombatWrenchProjectile : ModProjectile, IBehindHandDrawer
    +Texture:string[ov] +CurrentPhase:Phase +Load()[ov] +Unload()[ov] +WrenchTexture()[s] +CanDamage()[ov] +CanHitNPC(NPC)[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +AI()[ov] ~StopDistance(NPC,Vector2)[s] ~GrantImmunity(Player,int)[s] +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov] +AddBehindHandDrawData(ref PlayerDrawSet)
    enum Phase
      {Out, Back, Snap, Reel, Retract, HandOver, Return}
**CombatWrenchSweepTrailStyle.cs** uses: CombatWrenchTuning, SweepFade, SweepTrailStyle
  class CombatWrenchSweepTrailStyle : SweepTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +Fade:SweepFade[ov] +TailLifeScale:float[ov] +GetColor(float,float)[ov]
**CombatWrenchSwingProjectile.cs** uses: CarriedNPC, CombatWrenchFx, CombatWrenchProjectile, CombatWrenchSweepTrailStyle, CombatWrenchTuning, DetachedTrails, HeldAim, HeldSwordPose, IBehindHandDrawer, PixelFan, PlayerPull, SweepTrail
  class CombatWrenchSwingProjectile : ModProjectile, IBehindHandDrawer
    +Texture:string[ov] +Started:bool +AI()[ov] +CanDamage()[ov] +CanHitNPC(NPC)[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov] +AddBehindHandDrawData(ref PlayerDrawSet)
**CombatWrenchTrailStyle.cs** uses: CombatWrenchTuning, PixelTrailStyle
  class CombatWrenchTrailStyle : PixelTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Layers:int[ov] +Jitter:float[ov] +GetWidth(int,float)[ov] +GetColor(int,float)[ov]
**CombatWrenchTuning.cs** uses: IRopeLook
  static class CombatWrenchTuning
    +HitDamageMultiplier:float[s] +LaunchSpeed:float[s] +LaunchLift:float[s] +RopeLengthPx:float[s] +ReachMarginPx:float[s] +PassTicks:int[s] +PassWidthRatio:float[s] +PassEase:float[s] +SpinPerTick:float[s] +ThroughPlatforms:bool[s] +MaxDistancePx:float[s] +HitboxSize:int[s] +CollisionStepPx:float[s] +HeadReachPx:float[s] +HeadHitWidthPx:float[s] +RopeHitWidthPx:float[s] +MaxHoldSize:float[s] +SnapTicks:int[s] +ReelSpeedPx:float[s] +MinReelTicks:int[s] +PickupProgress:float[s] +ReelAimTurnRad:float[s] +ReelAimMinDistancePx:float[s] +ReelAimSyncDelta:float[s] +SwingDistancePx:float[s] +RetractTicks:int[s] +HandOverHoldTicks:int[s] +StrainDragFraction:float[s] +StrainDragTicks:int[s] +StrikeShake:float[s] +StrikeSparkCount:int[s] +WindupTicks:int[s] +StrikeTicks:int[s] +VibrateTicks:int[s] +VibrateAmpDeg:float[s] +VibrateFreq:float[s] +VibrateDecay:float[s] +VibrateJitterPx:float[s] +SettleTicks:int[s] +ArmStartDeg:float[s] +ArmEndDeg:float[s] +RestArmDeg:float[s] +StrikeEasePower:float[s] +SwingStartTiltDeg:float[s] +WindupTiltDeg:float[s] +SwingEndTiltDeg:float[s] +SwingStartArmDeg:float[s] +GripOffsetPx:float[s] +SwingApproachDecay:float[s] +SpriteScale:float[s] +FaceDeadzonePx:float[s] +ReturnStartSpeed:float[s] +ReturnAccel:float[s] +ReturnMaxSpeed:float[s] +CatchDistancePx:float[s] +PointFollow:float[s] +ArmFollow:float[s] +ThrowArmStartDeg:float[s] +ThrowArmBlendTicks:int[s] +CatchArmDeg:float[s] +CatchArmBlendDistance:float[s] +RopeColor:Color[s] +RopeAltColor:Color[s] +RopeOutlineColor:Color[s] +RopeWidth:float[s] +RopeOutlineWidth:float[s] +RopeAttachPx:float[s] +HeadAngleDeg:float[s] +RopePoints:int[s] +RopeSlackFactor:float[s] +RopeExtraSlack:float[s] +RopeGravity:float[s] +RopeTightenSpeed:float[s] +RopeMinLength:float[s] +RopeDamping:float[s] +RopeIterations:int[s] +RopeCollides:bool[s] +RopeSubdivisions:int[s] +RopeStripePieces:int[s] +ThrowTrailGrid:float[s] +ThrowTrailLifeTicks:int[s] +ThrowTrailWidth:float[s] +ThrowTrailJitter:float[s] +ThrowTrailOuterColor:Color[s] +ThrowTrailInnerColor:Color[s] +TrailOuter:float[s] +TrailInner:float[s] +TrailExpandBy:float[s] +TrailLagTicks:float[s] +TrailLifeTicks:int[s] +TrailRails:int[s] +TrailSamplesPerTick:int[s] +TrailPixelSize:float[s] +TrailOpacity:float[s] +TrailTailLifeScale:float[s] +TrailOuterColor:Color[s] +TrailInnerColor:Color[s] +FlightSparkChance:float[s] +ThrowSparkCount:int[s] +ImpactSparkCount:int[s] +CatchSparkCount:int[s] +SnapSparkCount:int[s] +HitShake:float[s] +HitSparkCount:int[s] +HitSmokeCount:int[s] +RattleSparkChance:float[s] +HitSoundVolume:float[s] +ReelSoundVolume:float[s] +ReelSoundPitchVariance:float[s] +ReelSoundFadeTicks:int[s] +PullMaxSpeedPx:float[s] +PullEdgeGapPx:float[s] +PullBodyRayPx:float[s] +RecoilSpeedPx:float[s] +PullImmuneAfterHitTicks:int[s] +RecoilLift:float[s] +ShowHitboxDebug:bool[s]
  class CombatWrenchRopeLook : IRopeLook
    +RopePoints:int +RopeMinLength:float +RopeDamping:float +RopeIterations:int +RopeCollides:bool +RopeSubdivisions:int +RopeStripePieces:int +RopeWidth:float +RopeOutlineWidth:float +RopeColor:Color +RopeAltColor:Color +RopeOutlineColor:Color

### Content/Weapons/Melee/PreHardmode/Boomerangs/EnchantedBoomerang/
**EnchantedBoomerangBase.cs** uses: AfterimageTrail, BoomerangFlight, DetachedTrails, EnchantedBoomerangFx, EnchantedBoomerangTuning, EtherealBoomerangProjectile, RemoteHitTracker, StardustBurstProjectile
  abstract class EnchantedBoomerangBase : ModProjectile
    +Texture:string[ov] #Ethereal:bool[ab] +Load()[ov] +Unload()[ov] +AI()[ov] +OnTileCollide(Vector2)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +Colliding(Rectangle,Rectangle)[ov] +PostAI()[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
    enum Phase
      {Outbound, Returning, Bounced}
**EnchantedBoomerangFx.cs**
  static class EnchantedBoomerangFx
    +FlightDust(Vector2,Vector2,bool)[s] +HitSparks(Vector2,bool)[s] +Catch(Vector2,bool)[s] +BounceSparks(Vector2)[s] +Burst(Vector2,float)[s]
**EnchantedBoomerangGlobalItem.cs** uses: EnchantedBoomerangProjectile, EnchantedBoomerangTuning, EtherealBoomerangProjectile, ReworkToggle
  class EnchantedBoomerangGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +AltFunctionUse(Item,Player)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**EnchantedBoomerangProjectile.cs** uses: EnchantedBoomerangBase
  class EnchantedBoomerangProjectile : EnchantedBoomerangBase
    #Ethereal:bool[ov]
**EnchantedBoomerangTuning.cs**
  static class EnchantedBoomerangTuning
    +ThrowSpeed:float[s] +ThrowRange:float[s] +BrakeDistance:float[s] +BrakeMinSpeed:float[s] +ReturnAcceleration:float[s] +ReturnDrag:float[s] +ReturnMaxSpeed:float[s] +CatchDistance:float[s] +FlightMaxTicks:int[s] +HitCooldownTicks:int[s] +SpinSpeed:float[s] +CollideRadius:float[s] +BounceSpeed:float[s] +BurstRadius:float[s] +BurstDamageMultiplier:float[s] +BurstLifeTicks:int[s] +NormalColor:Color[s] +EtherealColor:Color[s] +EtherealOpacity:float[s] +PixelSize:float[s]
**EtherealBoomerangProjectile.cs** uses: EnchantedBoomerangBase
  class EtherealBoomerangProjectile : EnchantedBoomerangBase
    #Ethereal:bool[ov]
**StardustBurstProjectile.cs** uses: EnchantedBoomerangFx, EnchantedBoomerangTuning, IceFx, RemoteHitTracker
  class StardustBurstProjectile : ModProjectile
    +Texture:string[ov] +Colliding(Rectangle,Rectangle)[ov] +AI()[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PreDraw(ref Color)[ov]

### Content/Weapons/Melee/PreHardmode/Boomerangs/Flamerang/
**FlamerangBlastProjectile.cs** uses: FlamerangBurn, FlamerangFx, FlamerangTuning, IceFx, RemoteHitTracker
  class FlamerangBlastProjectile : ModProjectile
    +Texture:string[ov] +Colliding(Rectangle,Rectangle)[ov] +AI()[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PreDraw(ref Color)[ov]
**FlamerangFx.cs** uses: FlamerangTuning
  static class FlamerangFx
    +FlightDust(Vector2,Vector2,float)[s] +Gather(Vector2,float)[s] +HitSparks(Vector2)[s] +Catch(Vector2)[s] +Blast(Vector2,float)[s] +MoltenBorn(Vector2,Vector2)[s] +TrailEmber(Vector2)[s] +ShardLand(Vector2)[s] +ShardShatter(Vector2)[s] +ShardGlow(Vector2,float)[s]
**FlamerangGlobalItem.cs** uses: FlamerangProjectile, FlamerangTuning, ReworkToggle
  class FlamerangGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**FlamerangProjectile.cs** uses: AfterimageTrail, BoomerangFlight, DetachedTrails, FlamerangBlastProjectile, FlamerangFx, FlamerangTuning, MoltenBoomerangProjectile, ObsidianShardProjectile, RemoteHitTracker
  class FlamerangProjectile : ModProjectile
    +Texture:string[ov] +Load()[ov] +Unload()[ov] +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] +AI()[ov] +OnTileCollide(Vector2)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PostAI()[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
    enum Phase
      {Outbound, Settling, Spent}
**FlamerangTuning.cs**
  static class FlamerangTuning
    +ThrowSpeed:float[s] +MinThrowRange:float[s] +MaxThrowRange:float[s] +SettleTicks:int[s] +BrakeDistance:float[s] +BrakeMinSpeed:float[s] +FlightMaxTicks:int[s] +BlastRadius:float[s] +BlastDamageMultiplier:float[s] +BlastLifeTicks:int[s] +MoltenDamageMultiplier:float[s] +MoltenArcSpeed:float[s] +ReturnStartSpeed:float[s] +ReturnAcceleration:float[s] +ReturnDrag:float[s] +ReturnMaxSpeed:float[s] +CatchDistance:float[s] +MoltenHitCooldownTicks:int[s] +SpinSpeed:float[s] +TrailLifeTicks:int[s] +TrailRadius:float[s] +BurnCheckInterval:int[s] +BurnTicks:int[s] +BurnRefreshBelowTicks:int[s] +TrailWidth:float[s] +TrailJitter:float[s] +TrailBurnFade:float[s] +ShardCount:int[s] +ShardDamageMultiplier:float[s] +ShardMinSpeed:float[s] +ShardMaxSpeed:float[s] +ShardSpreadDeg:float[s] +ShardGravity:float[s] +ShardMaxFallSpeed:float[s] +ShardLingerTicks:int[s] +ShardMaxHits:int[s] +ShardMaxAlive:int[s] +ShardCoolTicks:int[s] +ShardHitCooldownTicks:int[s] +PixelSize:float[s] +HotColor:Color[s] +FireColor:Color[s] +EmberColor:Color[s] +ObsidianColor:Color[s]
  static class FlamerangBurn
    +Apply(NPC)[s]
**MoltenBoomerangProjectile.cs** uses: AfterimageTrail, BoomerangFlight, DetachedTrails, FlamerangBurn, FlamerangFx, FlamerangTuning, MoltenTrailStyle, PixelTrail, RemoteHitTracker
  class MoltenBoomerangProjectile : ModProjectile
    +Texture:string[ov] +Load()[ov] +Unload()[ov] +Colliding(Rectangle,Rectangle)[ov] +AI()[ov] +OnKill(int)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PostAI()[ov] +PreDraw(ref Color)[ov]
**MoltenTrail.cs** uses: FlamerangBurn, FlamerangFx, FlamerangTuning, PixelTrail, PixelTrailStyle
  class MoltenTrailStyle : PixelTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Layers:int[ov] +Jitter:float[ov] +GetWidth(int,float)[ov] +GetColor(int,float)[ov] +Update(PixelTrail)[ov] +Create(bool)[s]
**ObsidianShardProjectile.cs** uses: FlamerangFx, FlamerangTuning, RemoteHitTracker
  class ObsidianShardProjectile : ModProjectile
    +Texture:string[ov] +Load()[ov] +Unload()[ov] +Break() +MakeRoom(int,int)[s] +CanHitNPC(NPC)[ov] +OnKill(int)[ov] +AI()[ov] +OnTileCollide(Vector2)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PreDraw(ref Color)[ov]

### Content/Weapons/Melee/PreHardmode/Boomerangs/FruitcakeChakram/
**FruitSprites.cs** uses: CandyKind, CandyKinds, FruitcakeChakramTuning
  static class FruitSprites
    +StyleBase:int[s] +RandomIndex()[s] +Draw(int,CandyKind,Vector2,float,Color,float)[s]
**FruitcakeChakramFx.cs** uses: CandyKind, CandyKinds, FruitcakeChakramTuning
  static class FruitcakeChakramFx
    +Puff(Vector2,int,float,float)[s] +Ring(Vector2,int,float,float)[s] +Trail(Vector2,Vector2,float)[s] +Shred(Vector2,int)[s] +Catch(Vector2)[s] +PlayBurst(Vector2)[s] +PlayLatch(Vector2)[s] +PlayShred(Vector2,float)[s] +PlayExplosion(Vector2)[s]
**FruitcakeChakramGlobalItem.cs** uses: FruitcakeChakramProjectile, FruitcakeChakramTuning, ReworkToggle
  class FruitcakeChakramGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**FruitcakeChakramProjectile.cs** uses: CandyCaneSwordTuning, CandyKind, CandyKinds, CandyProjectile, FruitSprites, FruitcakeChakramFx, FruitcakeChakramTune, FruitcakeChakramTuning, IChakramTuning, LatchingChakramProjectile
  class FruitcakeChakramProjectile : LatchingChakramProjectile
    +Texture:string[ov] #Tune:IChakramTuning[ov] #Art:Asset<Texture2D>[ov] +Load()[ov] +Unload()[ov] #SpawnRing(bool,float,int)[ov] #LightColor(bool,float)[ov] #FxTrail(Vector2,Vector2,float)[ov] #FxCatch(Vector2)[ov] #FxLatch(Vector2)[ov] #FxShred(Vector2,int)[ov] #FxShredSound(Vector2,float)[ov] #FxExplosion(Vector2)[ov] #FxBlockHit(Vector2)[ov] #FxHit(Vector2)[ov] #FxBurstTick(Vector2)[ov]
**FruitcakeChakramTune.cs** uses: FruitcakeChakramTuning, IChakramTuning
  class FruitcakeChakramTune : IChakramTuning
    +HitCooldownTicks:int +ThrowSpeed:float +BrakeDistance:float +BrakeMinSpeed:float +ReturnAcceleration:float +ReturnDrag:float +ReturnMaxSpeed:float +CatchDistance:float +FlightMaxTicks:int +SpinSpeed:float +BurstFirstDelayTicks:int +BurstIntervalTicks:int +LatchTicks:int +ShredIntervalTicks:int +ShredDamageMultiplier:float +LatchSpinMaxMultiplier:float +ExplosionCount:int +ExplosionSecondDelayTicks:int +AfterimageTicks:int +GlowColor:Color
**FruitcakeChakramTuning.cs**
  static class FruitcakeChakramTuning
    +ThrowSpeed:float[s] +ThrowRange:float[s] +BrakeDistance:float[s] +BrakeMinSpeed:float[s] +ReturnAcceleration:float[s] +ReturnDrag:float[s] +ReturnMaxSpeed:float[s] +CatchDistance:float[s] +FlightMaxTicks:int[s] +HitCooldownTicks:int[s] +SpinSpeed:float[s] +BurstFirstDelayTicks:int[s] +BurstIntervalTicks:int[s] +BurstCount:int[s] +BurstRadius:float[s] +BurstSpeed:float[s] +BurstDamageMultiplier:float[s] +SourceIgnoreTicks:int[s] +MaxFruits:int[s] +MaxPickupsPerRing:int[s] +LatchTicks:int[s] +ShredIntervalTicks:int[s] +ShredDamageMultiplier:float[s] +LatchSpinMaxMultiplier:float[s] +ExplosionCount:int[s] +ExplosionSpeed:float[s] +ExplosionDamageMultiplier:float[s] +ExplosionSecondDelayTicks:int[s] +AfterimageTicks:int[s] +GlowColor:Color[s] +HaloEnabled:bool[s] +HaloScale:float[s] +HaloOpacity:float[s] +FruitFrameCount:int[s] +FruitDrawScale:float[s] +RingDustCount:int[s] +RingSoundVolume:float[s]

### Content/Weapons/Melee/PreHardmode/Boomerangs/IceBoomerang/
**IceBoomerangFx.cs** uses: IceFx
  static class IceBoomerangFx
    +Burst(Vector2,int,float,float)[s] +Ring(Vector2,int,float,float)[s] +Gather(Vector2,float)[s] +PlayFormed(Vector2)[s] +PlayBlast(Vector2,int)[s] +PlayCatch(Vector2)[s] +PlayShatter(Vector2)[s]
**IceBoomerangGlobalItem.cs** uses: IceBoomerangProjectile, IceBoomerangTuning, ReworkToggle
  class IceBoomerangGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**IceBoomerangProjectile.cs** uses: AfterimageTrail, DetachedTrails, IceBoomerangFx, IceBoomerangTuning, IceCrystalBlastProjectile, IceCrystalProjectile, RemoteHitTracker
  class IceBoomerangProjectile : ModProjectile
    +Texture:string[ov] +Load()[ov] +Unload()[ov] +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] +AI()[ov] +OnTileCollide(Vector2)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PostAI()[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
    enum Phase
      {Outbound, Settling, Chain, Returning, Spent}
**IceBoomerangTuning.cs**
  static class IceBoomerangTuning
    +ThrowSpeed:float[s] +MinThrowRange:float[s] +MaxThrowRange:float[s] +SettleTicks:int[s] +BrakeDistance:float[s] +BrakeMinSpeed:float[s] +ChainSpeedGainPerLevel:float[s] +ChainMaxSpeed:float[s] +ChainMaxTargetDistance:float[s] +DamageGainPerLevel:float[s] +BlastRadius:float[s] +BlastDamageMultiplier:float[s] +BlastLifeTicks:int[s] +BlastFlashTicks:int[s] +FlightMaxTicks:int[s] +HitCooldownTicks:int[s] +MaxCrystals:int[s] +CrystalLifeTicks:int[s] +CrystalPopTicks:int[s] +ExpiryWarnTicks:int[s] +CrystalSheetFrames:int[s] +CrystalBounceLifeLossTicks:int[s] +HaloIntervalTicks:int[s] +HaloLifeTicks:int[s] +HaloMaxScale:float[s] +HaloAlpha:float[s] +ChillTicks:int[s] +ChillRefreshBelowTicks:int[s] +ChillCheckInterval:int[s]
  static class IceBoomerangChill
    +Apply(NPC)[s]
**IceCrystalBlastProjectile.cs** uses: IceBoomerangChill, IceBoomerangFx, IceBoomerangTuning, IceCrystalProjectile, RemoteHitTracker
  class IceCrystalBlastProjectile : ModProjectile
    +Texture:string[ov] +Colliding(Rectangle,Rectangle)[ov] +AI()[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PreDraw(ref Color)[ov]
**IceCrystalProjectile.cs** uses: IceBoomerangChill, IceBoomerangFx, IceBoomerangTuning
  class IceCrystalProjectile : ModProjectile
    +Texture:string[ov] +Load()[ov] +Unload()[ov] +RandomFrame()[s] +RegisterBounce(Projectile)[s] +EvictForNewCrystal(int)[s] +AI()[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]

### Content/Weapons/Melee/PreHardmode/Boomerangs/Shroomerang/
**ShroomerangBurstProjectile.cs** uses: IceFx, RemoteHitTracker, ShroomerangFx, ShroomerangTuning
  class ShroomerangBurstProjectile : ModProjectile
    +Texture:string[ov] +Colliding(Rectangle,Rectangle)[ov] +AI()[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PreDraw(ref Color)[ov]
**ShroomerangFx.cs** uses: ShroomerangTuning
  static class ShroomerangFx
    +FlightDust(Vector2,Vector2)[s] +SporePuff(Vector2,int,float,float)[s] +HitSparks(Vector2)[s] +SporeRing(Vector2,int,float,float)[s] +SporeCloud(Vector2,float,int)[s] +Trail(Vector2,Vector2,float)[s] +Catch(Vector2)[s] +PlayPop(Vector2)[s] +CloudPuff(Vector2,float)[s] +PlayPuff(Vector2)[s]
**ShroomerangGlobalItem.cs** uses: ReworkToggle, ShroomerangProjectile, ShroomerangTuning
  class ShroomerangGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**ShroomerangMushroomProjectile.cs** uses: ShroomerangBurstProjectile, ShroomerangFx, ShroomerangTuning
  class ShroomerangMushroomProjectile : ModProjectile
    +Texture:string[ov] +EvictForNewMushroom(int)[s] +AI()[ov] +OnTileCollide(Vector2)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**ShroomerangProjectile.cs** uses: AfterimageTrail, BoomerangFlight, DetachedTrails, RemoteHitTracker, ShroomerangFx, ShroomerangMushroomProjectile, ShroomerangTuning
  class ShroomerangProjectile : ModProjectile
    +Texture:string[ov] +Load()[ov] +Unload()[ov] +AI()[ov] +OnTileCollide(Vector2)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +Colliding(Rectangle,Rectangle)[ov] +PostAI()[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
    enum Phase
      {Outbound, Returning}
**ShroomerangTuning.cs**
  static class ShroomerangTuning
    +ThrowSpeed:float[s] +ThrowRange:float[s] +BrakeDistance:float[s] +BrakeMinSpeed:float[s] +ReturnAcceleration:float[s] +ReturnDrag:float[s] +ReturnMaxSpeed:float[s] +CatchDistance:float[s] +FlightMaxTicks:int[s] +HitCooldownTicks:int[s] +SpinSpeed:float[s] +AfterimageTicks:int[s] +FirstSpawnDelayTicks:int[s] +SpawnIntervalTicks:int[s] +MaxMushrooms:int[s] +MushroomLifeTicks:int[s] +PopTicks:int[s] +WarnTicks:int[s] +InheritVelocity:float[s] +ScatterSpeed:float[s] +Drag:float[s] +MushroomSpinSpeed:float[s] +ArmTicks:int[s] +TriggerPadding:float[s] +TriggerCheckInterval:int[s] +BurstRadius:float[s] +BurstDamageMultiplier:float[s] +BurstLifeTicks:int[s] +GlowColor:Color[s] +CloudColor:Color[s]

### Content/Weapons/Melee/PreHardmode/Boomerangs/ThornChakram/
**ThornChakramFx.cs** uses: ThornChakramTuning
  static class ThornChakramFx
    +Puff(Vector2,int,float,float)[s] +HitSparks(Vector2)[s] +Ring(Vector2,int,float,float)[s] +Trail(Vector2,Vector2,float)[s] +Shred(Vector2,int)[s] +Catch(Vector2)[s] +PlayBurst(Vector2)[s] +PlayLatch(Vector2)[s] +PlayShred(Vector2,float)[s] +PlayExplosion(Vector2)[s]
**ThornChakramGlobalItem.cs** uses: ReworkToggle, ThornChakramProjectile, ThornChakramTuning
  class ThornChakramGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**ThornChakramProjectile.cs** uses: IChakramTuning, LatchingChakramProjectile, ThornChakramFx, ThornChakramStingerProjectile, ThornChakramTune, ThornChakramTuning
  class ThornChakramProjectile : LatchingChakramProjectile
    +Texture:string[ov] #Tune:IChakramTuning[ov] #Art:Asset<Texture2D>[ov] +Load()[ov] +Unload()[ov] #SpawnRing(bool,float,int)[ov] #LightColor(bool,float)[ov] #FxTrail(Vector2,Vector2,float)[ov] #FxCatch(Vector2)[ov] #FxLatch(Vector2)[ov] #FxShred(Vector2,int)[ov] #FxShredSound(Vector2,float)[ov] #FxExplosion(Vector2)[ov] #FxBlockHit(Vector2)[ov] #FxHit(Vector2)[ov]
**ThornChakramStingerProjectile.cs** uses: ThornChakramFx, ThornChakramTuning
  class ThornChakramStingerProjectile : ModProjectile
    +Texture:string[ov] +AI()[ov] +CanHitNPC(NPC)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov]
**ThornChakramTune.cs** uses: IChakramTuning, ThornChakramTuning
  class ThornChakramTune : IChakramTuning
    +HitCooldownTicks:int +ThrowSpeed:float +BrakeDistance:float +BrakeMinSpeed:float +ReturnAcceleration:float +ReturnDrag:float +ReturnMaxSpeed:float +CatchDistance:float +FlightMaxTicks:int +SpinSpeed:float +BurstFirstDelayTicks:int +BurstIntervalTicks:int +LatchTicks:int +ShredIntervalTicks:int +ShredDamageMultiplier:float +LatchSpinMaxMultiplier:float +ExplosionCount:int +ExplosionSecondDelayTicks:int +AfterimageTicks:int +GlowColor:Color
**ThornChakramTuning.cs**
  static class ThornChakramTuning
    +ThrowSpeed:float[s] +ThrowRange:float[s] +BrakeDistance:float[s] +BrakeMinSpeed:float[s] +ReturnAcceleration:float[s] +ReturnDrag:float[s] +ReturnMaxSpeed:float[s] +CatchDistance:float[s] +FlightMaxTicks:int[s] +HitCooldownTicks:int[s] +SpinSpeed:float[s] +BurstFirstDelayTicks:int[s] +BurstIntervalTicks:int[s] +BurstCount:int[s] +BurstRadius:float[s] +BurstSpeed:float[s] +BurstStingerLifeTicks:int[s] +BurstDamageMultiplier:float[s] +LatchTicks:int[s] +LatchOffset:float[s] +ShredIntervalTicks:int[s] +ShredDamageMultiplier:float[s] +LatchSpinMaxMultiplier:float[s] +ExplosionCount:int[s] +ExplosionSpeed:float[s] +ExplosionStingerLifeTicks:int[s] +ExplosionDamageMultiplier:float[s] +ExplosionHitCooldownTicks:int[s] +ExplosionSecondDelayTicks:int[s] +AfterimageTicks:int[s] +GlowColor:Color[s] +StingerSpriteRotationOffset:float[s] +StingerSpriteId:int[s] +LeafDust:int[s] +PoisonDust:int[s] +BloodDust:int[s]

### Content/Weapons/Melee/PreHardmode/Boomerangs/Trimarang/
**TrimarangEtherealProjectile.cs** uses: AfterimageTrail, BoomerangFlight, DetachedTrails, RemoteHitTracker, TrimarangFx, TrimarangTuning
  class TrimarangEtherealProjectile : ModProjectile
    +Texture:string[ov] +Load()[ov] +Unload()[ov] +BeginDying() +AI()[ov] +FindTarget(Vector2,int,Projectile)[s] +CanHitNPC(NPC)[ov] +CanDamage()[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PostAI()[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**TrimarangFx.cs**
  static class TrimarangFx
    +Spinning(Vector2,float,int)[s] +HitSparks(Vector2)[s] +Catch(Vector2)[s] +EtherealSpawn(Vector2,Vector2)[s] +EtherealTrail(Vector2,Vector2)[s] +EtherealExplode(Vector2)[s]
**TrimarangGlobalItem.cs** uses: ReworkToggle, TrimarangProjectile, TrimarangTuning
  class TrimarangGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**TrimarangProjectile.cs** uses: AfterimageTrail, BoomerangFlight, DetachedTrails, RemoteHitTracker, TrimarangEtherealProjectile, TrimarangFx, TrimarangTuning
  class TrimarangProjectile : ModProjectile
    +Texture:string[ov] +Load()[ov] +Unload()[ov] +AI()[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +Colliding(Rectangle,Rectangle)[ov] +PostAI()[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
    enum Phase
      {Outbound, Hold, Returning}
**TrimarangTuning.cs**
  static class TrimarangTuning
    +ThrowSpeed:float[s] +HoldRange:float[s] +MinThrowSpeed:float[s] +StopSnapDistance:float[s] +LeashDistance:float[s] +FlightMaxTicks:int[s] +SteerTurn:float[s] +HoldSteerSpeed:float[s] +HoldSteerSmoothing:float[s] +HoldSteerDeadzone:float[s] +SteerSyncTicks:int[s] +SpinStart:float[s] +SpinCap:float[s] +SpinRampTicks:int[s] +HitCooldownSlow:int[s] +HitCooldownFast:int[s] +HitRadius:float[s] +HoldKnockbackMultiplier:float[s] +ReturnStartSpeed:float[s] +ReturnAcceleration:float[s] +ReturnMaxSpeed:float[s] +CatchDistance:float[s] +HitsPerEthereal:int[s] +EtherealDamageMultiplier:float[s] +EtherealMaxAlive:int[s] +EtherealHitsToExplode:int[s] +EtherealLaunchSpeed:float[s] +EtherealLaunchTicks:int[s] +EtherealHomingSpeed:float[s] +EtherealTurn:float[s] +EtherealSearchRange:float[s] +EtherealRetargetTicks:int[s] +EtherealReturnAcceleration:float[s] +EtherealReturnDrag:float[s] +EtherealReturnMaxSpeed:float[s] +EtherealHitCooldownTicks:int[s] +EtherealLifeTicks:int[s] +GoldenAngleDeg:float[s] +MainColor:Color[s] +EtherealColor:Color[s] +EtherealOpacity:float[s]

### Content/Weapons/Melee/PreHardmode/Boomerangs/WoodenBoomerang/
**WoodenBoomerangFx.cs** uses: WoodenBoomerangTuning
  static class WoodenBoomerangFx
    +Splinters(Vector2,int,float,float)[s] +HitSparks(Vector2)[s] +Trail(Vector2,Vector2,float)[s] +Catch(Vector2)[s] +PlayShardBreak(Vector2)[s] +PlayBreak(Vector2)[s]
**WoodenBoomerangGlobalItem.cs** uses: ReworkToggle, WoodenBoomerangProjectile, WoodenBoomerangTuning
  class WoodenBoomerangGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**WoodenBoomerangProjectile.cs** uses: AfterimageTrail, BoomerangFlight, DetachedTrails, WoodenBoomerangFx, WoodenBoomerangShardProjectile, WoodenBoomerangTuning
  class WoodenBoomerangProjectile : ModProjectile
    +Texture:string[ov] +Art()[s] +Load()[ov] +Unload()[ov] +CanDamage()[ov] +AI()[ov] +OnTileCollide(Vector2)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +Colliding(Rectangle,Rectangle)[ov] +PostAI()[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
    enum Phase
      {Outbound, Returning, Broken}
**WoodenBoomerangShardProjectile.cs** uses: RemoteHitTracker, WoodenBoomerangFx, WoodenBoomerangProjectile, WoodenBoomerangTuning
  class WoodenBoomerangShardProjectile : ModProjectile
    +Texture:string[ov] +Load()[ov] +Unload()[ov] +CanDamage()[ov] +AI()[ov] +OnTileCollide(Vector2)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**WoodenBoomerangTuning.cs**
  static class WoodenBoomerangTuning
    +ThrowSpeed:float[s] +ThrowRange:float[s] +BrakeDistance:float[s] +BrakeMinSpeed:float[s] +ReturnAcceleration:float[s] +ReturnDrag:float[s] +ReturnMaxSpeed:float[s] +CatchDistance:float[s] +FlightMaxTicks:int[s] +SpinSpeed:float[s] +AfterimageTicks:int[s] +ShardDamageMultiplier:float[s] +ShardMaxHits:int[s] +ShardLifeTicks:int[s] +ShardHitCooldownTicks:int[s] +ShardSpeed:float[s] +ShardSpreadAngle:float[s] +ShardHop:float[s] +ShardGravity:float[s] +ShardMaxFallSpeed:float[s] +ShardDrag:float[s] +BreakOnTilesWhileReturning:bool[s] +GlowColor:Color[s] +WoodDust:int[s]

### Content/Weapons/Melee/PreHardmode/Broadsword/BatBat/
**BatBatCloudGore.cs** uses: BatBatTuning, CloudGore
  abstract class BatBatCloudGore : CloudGore
    #Drag:float[ov] #Rise:float[ov] #SpinMax:float[ov] #GrowPerTick:float[ov] #FadePerTick:int[ov] #LightInfluence:float[ov] #Tint:Color[ov]
  class BatBatCloudGore1 : BatBatCloudGore
    #Variant:int[ov]
  class BatBatCloudGore2 : BatBatCloudGore
    #Variant:int[ov]
  class BatBatCloudGore3 : BatBatCloudGore
    #Variant:int[ov]
**BatBatFx.cs** uses: BatBatTuning, CameraShake
  static class BatBatFx
    +PlayWindUp(Vector2)[s] +PlaySlam(Vector2)[s] +Hit(Vector2,Vector2,bool)[s]
**BatBatGlobalItem.cs** uses: BatBatSwingProjectile, ReworkToggle
  class BatBatGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov]
**BatBatGustFx.cs** uses: BatBatCloudGore1, BatBatCloudGore2, BatBatCloudGore3, BatBatGustStreakStyle, BatBatTuning, CameraShake, Sparks
  static class BatBatGustFx
    +Born(Vector2,Vector2)[s] +Streak(Vector2,Vector2)[s] +Puff(Vector2,Vector2,Vector2)[s] +Cloud(Vector2,Vector2)[s] +Hit(Vector2,Vector2)[s]
**BatBatGustNet.cs** uses: BatBatGustFx, BatBatGustPushTune, IwrNet, IwrPacket, ThrownNPC
  static class BatBatGustNet
    +Push(Player,NPC,Vector2)[s] +Read(BinaryReader,int)[s]
**BatBatGustProjectile.cs** uses: BatBatGustFx, BatBatGustNet, BatBatTuning, CrescentPainter
  class BatBatGustProjectile : ModProjectile
    +Texture:string[ov] +OnSpawn(IEntitySource)[ov] +Colliding(Rectangle,Rectangle)[ov] +AI()[ov] +PreDraw(ref Color)[ov]
**BatBatGustPushTune.cs** uses: BatBatTuning, IThrownNpcTuning
  class BatBatGustPushTune : IThrownNpcTuning
    +AiOffTicks:int +Gravity:float +MaxFall:float +ImpactReferenceSpeed:float +ImpactMinSpeed:float +ImpactCooldownTicks:int +ImpactDamageMultiplier:float +ImpactMaxMultiplier:float +ImpactShake:float +CollisionMinSpeed:float +CollisionPadding:float +CollisionVictimDamageMultiplier:float +CollisionThrownDamageMultiplier:float +CollisionKnockback:float +ImpactFx(Vector2,Vector2,float)
**BatBatGustStreakStyle.cs** uses: BatBatTuning, SparkStyle
  class BatBatGustStreakStyle : SparkStyle
    +Length:float[ov] +Thickness:float[ov] +LifeTicks:int[ov] +Drag:float[ov] +Opacity:float[ov] +Stretch:bool[ov] +StretchPerSpeed:float[ov]
**BatBatMesh.cs** uses: BentSpriteMesh
  class BatBatMesh : ModSystem
    +SpineLength:float[s] +Draw(Vector2,int,float,float)[s] +Unload()[ov]
**BatBatSpineTrailStyle.cs** uses: BatBatTuning, SweepTrailStyle
  class BatBatSpineTrailStyle : SweepTrailStyle
    +LifeTicks:int[ov] +WidthRampTicks:int[ov] +GetColor(float,float)[ov]
**BatBatSwingProjectile.cs** uses: BatBatFx, BatBatGustProjectile, BatBatMesh, BatBatSpineTrailStyle, BatBatSwingTrailStyle, BatBatTuning, Contact, DetachedTrails, FallBrakePlayer, HeldSwordPose, ILagSpineSource, LagSpine, RemoteHitTracker, SweepTrail, SwingMath
  class BatBatSwingProjectile : ModProjectile, ILagSpineSource
    +Texture:string[ov] +Spawn(Player,IEntitySource,int,float)[s] +OnSpawn(IEntitySource)[ov] +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +AI()[ov] +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] +CutTiles()[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**BatBatSwingTrailStyle.cs** uses: BatBatTuning, SweepTrailStyle
  class BatBatSwingTrailStyle : SweepTrailStyle
    +LifeTicks:int[ov] +WidthRampTicks:int[ov] +GetColor(float,float)[ov]
**BatBatTuning.cs**
  static class BatBatTuning
    +RestArmDeg:float[s] +RestBladeDeg:float[s] +RaiseArmDeg:float[s] +RaiseBladeDeg:float[s] +CockDeg:float[s] +SlamArmDeg:float[s] +SlamBladeDeg:float[s] +AimTiltMaxDeg:float[s] +GrowTicks:int[s] +WindUpTicks:int[s] +HoldTicks:int[s] +SlamTicks:int[s] +RecoverTicks:int[s] +PutAwayTicks:int[s] +ArmDropTicks:int[s] +SlamPeak:float[s] +MinHitSize:float[s] +FlapFallSpeed:float[s] +FlapBrakePerTick:float[s] +LagTicks:float[s] +LagPower:float[s] +MaxBendDeg:float[s] +CurlDeg:float[s] +Segments:int[s] +BatScale:float[s] +GripOffset:float[s] +SwingDamageMultiplier:float[s] +SwingKnockbackMultiplier:float[s] +HealPerHit:int[s] +HitStart:float[s] +HitLengthScale:float[s] +HitWidth:float[s] +SweepHitSteps:int[s] +ShowHitboxDebug:bool[s] +Spine1Along:float[s] +Spine1AcrossPx:float[s] +Spine2Along:float[s] +Spine2AcrossPx:float[s] +ShowSpineDebug:bool[s] +SpineTrailOuterPx:float[s] +SpineTrailInnerPx:float[s] +SpineTrailLagTicks:float[s] +SpineTrailSamplesPerTick:int[s] +SpineTrailLifeTicks:int[s] +SpineTrailOpacity:float[s] +SpineTrailWhiteAt:float[s] +SpineTrailMinSpeed:float[s] +SpineTrailRampTicks:int[s] +SpineTrailsInWindUp:bool[s] +SwingTrailOuterPx:float[s] +SwingTrailInner:float[s] +SwingTrailLagTicks:float[s] +SwingTrailLifeTicks:int[s] +SwingTrailOpacity:float[s] +SwingTrailWhiteAt:float[s] +SwingTrailRampTicks:int[s] +GustSpawnDelayTicks:float[s] +GustRangePx:float[s] +GustLifeTicks:int[s] +GustSpeedPx:float[s] +GustSpawnDistancePx:float[s] +GustPushSpeed:float[s] +GustPushLift:float[s] +GustPushAiOffTicks:int[s] +GustPushGravity:float[s] +GustPushMaxFall:float[s] +GustHitArcHalfDeg:float[s] +GustHitRadiusScale:float[s] +GustHitReachPx:float[s] +GustHitPoints:int[s] +ShowGustHitboxDebug:bool[s] +PlayerPushSpeed:float[s] +PlayerPushGroundFactor:float[s] +PlayerPushMaxSpeed:float[s] +GustPixelSize:float[s] +GustCrescentCount:int[s] +GustRadius:float[s] +GustThickness:float[s] +GustArcHalfDeg:float[s] +GustGrowth:float[s] +GustRampTicks:int[s] +GustFadeStart:float[s] +GustNestSpacingPx:float[s] +GustNestShrink:float[s] +GustNestThinning:float[s] +GustNestDelayTicks:float[s] +GustNestDimming:float[s] +GustLight:float[s] +GustHaloColor:Color[s] +GustMidColor:Color[s] +GustCoreColor:Color[s] +GustStreaksPerTick:int[s] +StreakSpeedMin:float[s] +StreakSpeedMax:float[s] +StreakSpreadDeg:float[s] +StreakLength:float[s] +StreakThickness:float[s] +StreakLifeTicks:int[s] +StreakDrag:float[s] +StreakStretchPerSpeed:float[s] +StreakOpacity:float[s] +StreakColor:Color[s] +GustDustPerTick:int[s] +GustSmokeColor:Color[s] +CloudBurstCount:int[s] +CloudBurstSpeed:float[s] +CloudBurstSpreadPx:float[s] +CloudTrickleChance:float[s] +CloudTrickleSpeed:float[s] +CloudScaleMin:float[s] +CloudScaleMax:float[s] +CloudStartAlphaMin:int[s] +CloudStartAlphaMax:int[s] +CloudGrowPerTick:float[s] +CloudSpinMax:float[s] +CloudDrag:float[s] +CloudRise:float[s] +CloudFadePerTick:int[s] +CloudLightInfluence:float[s] +CloudColor:Color[s] +GustShake:float[s] +GustShakeFrames:int[s] +GustSoundVolume:float[s] +HitShake:float[s] +HitSoundVolume:float[s] +SlamSoundVolume:float[s] +FlapSoundVolume:float[s]

### Content/Weapons/Melee/PreHardmode/Broadsword/BeeKeeper/
**BeeKeeperBeeProjectile.cs** uses: BeeKeeperFx, BeeKeeperPlayer, BeeKeeperTuning
  enum BeeState
    {Idle, Leaving, Travel, Latched, Return}
  abstract class BeeKeeperBeeProjectile : ModProjectile
    #IsBig:bool[ab] #VanillaProjectile:int[ab] #ArtPath:string[ab] +Texture:string[ov] +IsIdle:bool +IsBigBee:bool +IsSentAt(int) +Load()[ov] +Unload()[ov] +AI()[ov] +Dismiss() +Recruit(NPC,int) +PreDraw(ref Color)[ov]
  class BeeKeeperBigBeeProjectile : BeeKeeperBeeProjectile
    #IsBig:bool[ov] #VanillaProjectile:int[ov] #ArtPath:string[ov]
  class BeeKeeperSmallBeeProjectile : BeeKeeperBeeProjectile
    #IsBig:bool[ov] #VanillaProjectile:int[ov] #ArtPath:string[ov]
**BeeKeeperBladePlayer.cs** uses: BeeKeeperBladeProjectile, ReworkToggle
  class BeeKeeperBladePlayer : ModPlayer
    +PostUpdate()[ov]
**BeeKeeperBladeProjectile.cs** uses: BeeKeeperBladeTune, BeeKeeperFx, BeeKeeperPlayer, BeeKeeperSweepTrailStyle, BeeKeeperTuning, ChargedBladePose, ChargedBladeProjectile, ChargedBladeTrailStyle, IChargedBladeTuning
  class BeeKeeperBladeProjectile : ChargedBladeProjectile
    +Texture:string[ov] #Tune:IChargedBladeTuning[ov] #ItemType:int[ov] #SpriteBehindHand:bool[ov] #OwnerCharge(Player)[ov] #AddOwnerCharge(Player,float)[ov] #CreateTrailStyle()[ov] #StabAvailable(Player)[ov] #OnStabImpacted(Player)[ov] #FxPlaySwing(Vector2,float)[ov] #FxSwingDust(Vector2,Vector2,float)[ov] #SwingLight(float)[ov] #FxHitSpark(Vector2,float)[ov] #OnOwnerHit(NPC,HitInfo,bool)[ov] #FxChargeHit(Vector2)[ov] #FxCharged(Vector2,Vector2)[ov] #FxPlayStabWindup(Vector2)[ov] #FxStabImpact(Vector2)[ov] #FxSparkle(Vector2,Vector2)[ov] #QueueBehindHandGlow(ref PlayerDrawSet,Texture2D,ChargedBladePose)[ov]
**BeeKeeperBladeTune.cs** uses: BeeKeeperTuning, OreLikeBladeTune
  class BeeKeeperBladeTune : OreLikeBladeTune
    +BladeLength:float[ov] +SwordScale:float[ov] +AnticipateTicks:int[ov] +ChainAnticipateTicks:int[ov] +SwingTicks:int[ov] +RecoverTicks:int[ov] +SwingEasePower:float[ov] +SweepHitSteps:int[ov] +HitLengthScale:float[ov] +HitWidth:float[ov] +HitShake:float[ov] +DamageMultiplier:float[ov] +TrailSamplesPerTick:int[ov] +TrailLagTicks:float[ov] +TrailOuter:float[ov] +TrailInnerLow:float[ov] +TrailInnerHigh:float[ov] +TrailExpandBy:float[ov]
**BeeKeeperFx.cs** uses: BeeKeeperTuning, Spark
  static class BeeKeeperFx
    +PlaySwing(Vector2,bool)[s] +PlayHit(Vector2)[s] +PlayBeePop(Vector2)[s] +SlashDust(Vector2,Vector2)[s] +HitSpark(Vector2)[s] +BeeSpawn(Vector2)[s] +Launch(Vector2)[s] +TravelTrail(Vector2,Vector2)[s] +Sting(Vector2,bool)[s] +FinalSting(Vector2,bool)[s] +HoneyDrip(Vector2)[s] +HoneyCarry(Vector2,float,bool)[s] +Deliver(Vector2,float,bool)[s] +HoneyHeal(Vector2,float)[s]
**BeeKeeperGlobalItem.cs** uses: ReworkToggle
  class BeeKeeperGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**BeeKeeperPlayer.cs** uses: BeeKeeperBeeProjectile, BeeKeeperBigBeeProjectile, BeeKeeperFx, BeeKeeperSmallBeeProjectile, BeeKeeperTuning, ReworkToggle
  class BeeKeeperPlayer : ModPlayer
    +LastPhase:int +LastEndArm:float +LastEndTick:uint +Linger:int +OnRespawn()[ov] +PostUpdate()[ov] +RecruitBees(NPC,int) +Deliver(float)
    struct HitRecord
      +Type:int +LastTick:uint +Count:int
**BeeKeeperStyles.cs** uses: BeeKeeperTuning, ChargedBladeTrailStyle, SweepFade
  class BeeKeeperSweepTrailStyle : ChargedBladeTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +Fade:SweepFade[ov] +TailLifeScale:float[ov] +GetColor(float,float)[ov]
**BeeKeeperTuning.cs**
  static class BeeKeeperTuning
    +BladeLength:float[s] +SwordScale:float[s] +AnticipateTicks:int[s] +AnticipateDeg:float[s] +AnticipateTiltDeg:float[s] +SwingTicks:int[s] +SwingEasePower:float[s] +OvershootDeg:float[s] +RecoverTicks:int[s] +SweepHitSteps:int[s] +RestArmDeg:float[s] +SwingHighDeg:float[s] +SwingLowDeg:float[s] +TiltHighDeg:float[s] +TiltLowDeg:float[s] +ComboTicks:int[s] +HitLengthScale:float[s] +HitWidth:float[s] +HitShake:float[s] +PixelSize:float[s] +TrailLifeTicks:int[s] +TrailOpacity:float[s] +TailLifeScale:float[s] +TrailRails:int[s] +TrailExpandBy:float[s] +TrailInner:float[s] +TrailOuter:float[s] +TrailLagTicks:float[s] +TrailSamplesPerTick:int[s] +CoreColor:Color[s] +HoneyColor:Color[s] +DeepColor:Color[s] +MaxBig:int[s] +MaxSmall:int[s] +SpawnIntervalTicks:int[s] +LingerTicks:int[s] +LeaveTicks:int[s] +LeaveIntervalTicks:int[s] +BigSize:int[s] +SmallSize:int[s] +BigScale:float[s] +SmallScale:float[s] +PopTicks:int[s] +FlapTicks:int[s] +ArtFrames:int[s] +VanillaBeeFacesRight:bool[s] +HoverHeight:float[s] +BigRadiusX:float[s] +SmallRadiusX:float[s] +HoverRadiusY:float[s] +FlutterSpeed:float[s] +Spring:float[s] +Damping:float[s] +MaxSpeed:float[s] +BuzzJitter:float[s] +SnapDistance:float[s] +MaxBigPerEnemy:int[s] +MaxSmallPerEnemy:int[s] +BeesPerHit:int[s] +HitsForFullSwarm:int[s] +HitMemoryTicks:int[s] +RecruitKick:float[s] +RecruitKickSpread:float[s] +TravelSpeed:float[s] +TravelTurn:float[s] +TravelWeave:float[s] +TravelArriveDistance:float[s] +TravelTimeoutTicks:int[s] +LatchSpread:float[s] +LatchMaxSpread:float[s] +LatchWobble:float[s] +LatchWobbleSpeed:float[s] +StingIntervalTicks:int[s] +StingDamageFraction:float[s] +StingPoisonTicks:int[s] +MaxLatchTicks:int[s] +StingJab:float[s] +StingJabTicks:int[s] +StingSoundChance:float[s] +HoneyFillTicks:int[s] +HoneyMinCarry:float[s] +HoneyGlowAlpha:float[s] +HoneyOutlineEase:float[s] +HoneyOutlineWidth:float[s] +HoneyOutlineCoreFraction:float[s] +HoneyOutlinePulseTicks:int[s] +HoneyOutlineMin:float[s] +HoneyOutlineMax:float[s] +HoneyGlowScale:float[s] +HoneyOutlineColor:Color[s] +HoneyOutlineCoreColor:Color[s] +HoneyDripChance:float[s] +HoneyReturnDripChance:float[s] +HoneyDropScaleMin:float[s] +HoneyDropScaleMax:float[s] +HoneyCarryChance:float[s] +HoneyCarryOffset:float[s] +HoneyCarrySmallScale:float[s] +ReturnSpeed:float[s] +ReturnTurn:float[s] +ReturnWeave:float[s] +ReturnArriveDistance:float[s] +ReturnTimeoutTicks:int[s] +HealPerHoneyBee:float[s] +HealMaxPerBatch:int[s] +HoneyBuffTicksPerBee:int[s] +HoneyBuffMaxTicks:int[s] +DeliveryBatchTicks:int[s] +DeliverSoundChance:float[s]

### Content/Weapons/Melee/PreHardmode/Broadsword/BladeOfGrass/
**BladeOfGrassBladeProjectile.cs** uses: BladeOfGrassBladeTune, BladeOfGrassFx, BladeOfGrassPlayer, BladeOfGrassSweepTrailStyle, BladeOfGrassTuning, BladeOfGrassVineSet, ChargedBladePose, ChargedBladeProjectile, ChargedBladeTrailStyle, IChargedBladeTuning
  class BladeOfGrassBladeProjectile : ChargedBladeProjectile
    +Texture:string[ov] #Tune:IChargedBladeTuning[ov] #ItemType:int[ov] #OwnerCharge(Player)[ov] #AddOwnerCharge(Player,float)[ov] #CreateTrailStyle()[ov] #StabAvailable(Player)[ov] #OnStabImpacted(Player)[ov] #FxPlaySwing(Vector2,float)[ov] #FxSwingDust(Vector2,Vector2,float)[ov] #FxHitSpark(Vector2,float)[ov] #FxChargeHit(Vector2)[ov] #FxCharged(Vector2,Vector2)[ov] #FxPlayStabWindup(Vector2)[ov] #FxStabImpact(Vector2)[ov] #FxSparkle(Vector2,Vector2)[ov] +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] #TickVisuals(ChargedBladePose)[ov] +AddVineDrawData(ref PlayerDrawSet) +TakeVines() +OnKill(int)[ov]
**BladeOfGrassBladeTune.cs** uses: BladeOfGrassTuning, IChargedBladeTuning
  class BladeOfGrassBladeTune : IChargedBladeTuning
    +ReadyArmDeg:float +ReadyTiltDeg:float +BladeLength:float +SwingLowDeg:float +SwingHighDeg:float +TiltLowDeg:float +TiltHighDeg:float +ChainAnticipateTicks:int +AnticipateTicks:int +ChainAnticipateDeg:float +AnticipateDeg:float +SwingTicks:int +RecoverTicks:int +SwingEasePower:float +OvershootDeg:float +AnticipateTiltDeg:float +SwordScale:float +ChargedAt:float +ChargeSyncStep:float +ChargeShowEase:float +OutlineFade:float +IdleBobTicks:int +IdleBobDeg:float +IdleEase:float +StabBlendOut:float +SparkleChance:float +FlashTicks:int +StabBufferTicks:int +StabTurnTicks:int +StabAimTicks:int +StabPlungeTicks:int +StabArmDeg:float +StabChestOffsetY:float +StabAimDistance:float +StabDepth:float +StabShake:float +StabHoldTicks:int +StabHitShake:float +MaxSpeedScale:float +SpeedCurvePower:float +AttackSpeedInfluence:float +MinSpeed:float +MaxSpeed:float +TrailSamplesPerTick:int +TrailLagTicks:float +TrailOuter:float +TrailInnerLow:float +TrailInnerHigh:float +TrailExpandBy:float +SweepHitSteps:int +HitLengthScale:float +HitWidth:float +DamageMultiplier:float +KnockbackMultiplier:float +HitShake:float +ChargePerHit:float +GripOffset:float +GlowMaxAlpha:float +OutlineColor:Color +GlowScale:float +OutlinePulseTicks:int +OutlineMin:float +OutlineMax:float +OutlineWidth:float +OutlineCoreColor:Color +CoreColor:Color +ShowBladeDebug:bool
**BladeOfGrassFx.cs**
  static class BladeOfGrassFx
    +ChargeLeaf(Vector2,float)[s] +Lock(Vector2)[s] +BreakOff(Vector2,float)[s] +SpineTick(Vector2)[s] +SpineHit(Vector2)[s] +Unwind(Vector2,int,int)[s] +PlaySwing(Vector2,float)[s] +SwingDust(Vector2,Vector2,float)[s] +HitSpark(Vector2,float)[s] +ChargeHit(Vector2)[s] +PlantStart(Vector2)[s] +PlantImpact(Vector2)[s] +Emerge(Vector2)[s] +PlantedLeaf(Vector2)[s] +Wither(Vector2)[s] +Release(Vector2)[s]
**BladeOfGrassGlobalItem.cs** uses: ReworkToggle
  class BladeOfGrassGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**BladeOfGrassPlantSwingProjectile.cs** uses: BladeOfGrassBladeProjectile, BladeOfGrassFx, BladeOfGrassPlantedVinesProjectile, BladeOfGrassPlayer, BladeOfGrassTuning, BladeOfGrassVineSet, CameraShake, HeldSwordPose, ReworkToggle, TileProbe
  class BladeOfGrassPlantSwingProjectile : ModProjectile
    +Texture:string[ov] +CanDamage()[ov] +Active(int)[s] +TryStart(Player,IEntitySource,int,float)[s] +AI()[ov] +AddVineDrawData(ref PlayerDrawSet) +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**BladeOfGrassPlantedVinesProjectile.cs** uses: BladeOfGrassFx, BladeOfGrassPlayer, BladeOfGrassTuning, BladeOfGrassVineSet, HeldSwordPose
  class BladeOfGrassPlantedVinesProjectile : ModProjectile
    +Texture:string[ov] +CanDamage()[ov] +Plant(Player,Vector2,IEntitySource,int,float)[s] +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +AI()[ov] +OnKill(int)[ov] +DrawBehind(int,List<int>,List<int>,List<int>,List<int>,List<int>)[ov] +PreDraw(ref Color)[ov]
**BladeOfGrassPlayer.cs** uses: BladeOfGrassBladeProjectile, BladeOfGrassPlantSwingProjectile, BladeOfGrassTuning, ReworkToggle
  class BladeOfGrassPlayer : ModPlayer
    +Lengths:float +LengthsOf(Player)[s] +ChargeOf(Player)[s] +AddCharge(Player,float)[s] +TakeLengths(Player)[s] +OnRespawn()[ov] +PostUpdate()[ov]
**BladeOfGrassSpineProjectile.cs** uses: BladeOfGrassFx, BladeOfGrassTuning, VineCoil, VineCoilStyle
  class BladeOfGrassSpineProjectile : ModProjectile
    +Texture:string[ov] +CanHitNPC(NPC)[ov] +AI()[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**BladeOfGrassSweepTrailStyle.cs** uses: BladeOfGrassTuning, ChargedBladeTrailStyle, SweepFade
  class BladeOfGrassSweepTrailStyle : ChargedBladeTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +Fade:SweepFade[ov] +TailLifeScale:float[ov] +GetColor(float,float)[ov]
**BladeOfGrassTuning.cs**
  static class BladeOfGrassTuning
    +BladeLength:float[s] +SwordScale:float[s] +GripOffset:float[s] +ReadyArmDeg:float[s] +ReadyTiltDeg:float[s] +SwingLowDeg:float[s] +SwingHighDeg:float[s] +TiltLowDeg:float[s] +TiltHighDeg:float[s] +ChainAnticipateTicks:int[s] +AnticipateTicks:int[s] +ChainAnticipateDeg:float[s] +AnticipateDeg:float[s] +SwingTicks:int[s] +RecoverTicks:int[s] +SwingEasePower:float[s] +OvershootDeg:float[s] +AnticipateTiltDeg:float[s] +ChargedAt:float[s] +ChargeSyncStep:float[s] +ChargeShowEase:float[s] +OutlineFade:float[s] +IdleBobTicks:int[s] +IdleBobDeg:float[s] +IdleEase:float[s] +StabBlendOut:float[s] +SparkleChance:float[s] +FlashTicks:int[s] +StabBufferTicks:int[s] +StabTurnTicks:int[s] +StabAimTicks:int[s] +StabPlungeTicks:int[s] +StabArmDeg:float[s] +StabChestOffsetY:float[s] +StabAimDistance:float[s] +StabDepth:float[s] +StabShake:float[s] +StabHoldTicks:int[s] +StabHitShake:float[s] +MaxSpeedScale:float[s] +SpeedCurvePower:float[s] +AttackSpeedInfluence:float[s] +MinSpeed:float[s] +MaxSpeed:float[s] +TrailSamplesPerTick:int[s] +TrailLagTicks:float[s] +TrailOuter:float[s] +TrailInnerLow:float[s] +TrailInnerHigh:float[s] +TrailExpandBy:float[s] +SweepHitSteps:int[s] +HitLengthScale:float[s] +HitWidth:float[s] +DamageMultiplier:float[s] +KnockbackMultiplier:float[s] +HitShake:float[s] +ChargePerHit:float[s] +GlowMaxAlpha:float[s] +OutlineColor:Color[s] +GlowScale:float[s] +OutlinePulseTicks:int[s] +OutlineMin:float[s] +OutlineMax:float[s] +OutlineWidth:float[s] +OutlineCoreColor:Color[s] +CoreColor:Color[s] +ShowBladeDebug:bool[s] +PixelSize:float[s] +TrailLifeTicks:int[s] +TailLifeScale:float[s] +TrailRails:int[s] +TrailOpacityLow:float[s] +TrailOpacityHigh:float[s] +TrailCoreColor:Color[s] +TrailGreenColor:Color[s] +TrailDeepColor:Color[s] +ChargeLeafChance:float[s] +VineCount:int[s] +PointsPerVine:int[s] +RootStart:float[s] +RootEnd:float[s] +MinLength:float[s] +MaxLength:float[s] +LengthPerHitPx:float[s] +DecayHoldTicks:int[s] +DecayPerTick:float[s] +FreeSlackPx:float[s] +VineVariation:float[s] +Damping:float[s] +Stiffness:float[s] +Gravity:float[s] +WrigglePx:float[s] +WriggleSpeed:float[s] +WriggleWaves:float[s] +WriggleTargetFactor:float[s] +WriggleChargeBoost:float[s] +MaxPointSpeed:float[s] +ConstraintPasses:int[s] +RootInfluenceFloor:float[s] +TipInfluencePower:float[s] +TargetStiffnessBoost:float[s] +TipMaxSpeed:float[s] +TipAccel:float[s] +TipArrive:float[s] +ReachSlack:float[s] +RetargetInterval:int[s] +SamePenalty:float[s] +SearchOrbitSpeed:float[s] +SearchSweepDeg:float[s] +SearchSweepSpeed:float[s] +SearchReachMin:float[s] +SearchReachMax:float[s] +SearchBreathSpeed:float[s] +LoopTicks:int[s] +LoopSpeed:float[s] +WrapRadiusScale:float[s] +WrapRadiusPad:float[s] +WrapTighten:float[s] +WrapTurns:float[s] +WrapSpanTicks:int[s] +WrapSpiral:float[s] +WrapSlackPx:float[s] +ShownEase:float[s] +CoilStiffness:float[s] +WrapCooldownTicks:int[s] +MaxWrapFraction:float[s] +MinWrapFraction:float[s] +MinWrapPixels:float[s] +MinRemainPixels:float[s] +SegmentLifeTicks:int[s] +SegmentFadeTicks:int[s] +HitIntervalTicks:int[s] +PoisonTicks:int[s] +SegmentDamageScale:float[s] +SegmentMinLengthFactor:float[s] +SegmentMaxLengthFactor:float[s] +MaxSegments:int[s] +EnemyCapFraction:float[s] +MinEnemyRoomPx:float[s] +CoilGrowTicks:int[s] +SpineGrowTicks:int[s] +CoilRadiusScale:float[s] +CoilRadiusPad:float[s] +CoilDrift:float[s] +MaxLoops:float[s] +CoilSamples:int[s] +VineChainName:string[s] +SpineChainName:string[s] +HeadForwardPx:float[s] +VineScale:float[s] +VineTipScale:float[s] +SpineScale:float[s] +HeadScale:float[s] +ChainSpacing:float[s] +ChainEndTrimPx:float[s] +ChainStartTrimPx:float[s] +PlantedChainStartTrimPx:float[s] +PlantLiftTicks:int[s] +PlantStabTicks:int[s] +PlantRecoverTicks:int[s] +PlantRaisedArmDeg:float[s] +PlantReachPx:float[s] +PlantGroundedDropPx:float[s] +PlantShake:float[s] +PlantGrowTicks:int[s] +PlantRetractTicks:int[s] +PlantSinkPx:float[s] +PlantedRootAlongBladeFraction:float[s] +PlantedLifeTicks:int[s] +PlantedGrowPerTick:float[s] +PlantedMaxLength:float[s] +PlantedSyncTicks:int[s] +PlantedSearchAbove:bool[s] +PlantedLeafChance:float[s] +PlantEmptyHandTicks:int[s] +PlantedEndScale:float[s] +PlantedDrawBehind:bool[s] +GlowColor:Color[s]
**BladeOfGrassVineLayer.cs** uses: BladeOfGrassBladeProjectile, BladeOfGrassPlantSwingProjectile
  class BladeOfGrassVineLayer : PlayerDrawLayer
    +GetDefaultPosition()[ov] +GetDefaultVisibility(PlayerDrawSet)[ov] #Draw(ref PlayerDrawSet)[ov]
**BladeOfGrassVineSet.cs** uses: BladeOfGrassFx, BladeOfGrassSpineProjectile, BladeOfGrassTuning, Phase
  class BladeOfGrassVineSet
    +Vines:Vine +StartTrimPx:float +Disabled:bool +DrawTint:Color +LengthScale:float +SearchAbove:bool +Tick(Projectile,Vector2,Func<int, Vector2>,float,float) +TakeSync() +Write(BinaryWriter,float) +Read(BinaryReader) +Release() +AddDrawData(ref PlayerDrawSet) +DrawNow()
    class Vine
      +P:Vector2 +Old:Vector2 +Init:bool +Length:float +SyncLength:float +Target:int +LastTarget:int +WrapTicks:int +Cooldown:int +LoopAngle:float +LoopDir:float +Seed:float +Shown:float +LoopClock:int +AimVel:Vector2 AimPos, +WaveAmp:float +Phase:float +OrbitDir:float

### Content/Weapons/Melee/PreHardmode/Broadsword/BloodButcherer/
**BloodButchererFx.cs** uses: BloodButchererTuning, IceFx
  static class BloodButchererFx
    +PlayLunge(Vector2)[s] +PlayOpen(Vector2)[s] +PlayBite(Vector2)[s] +PlayClamp(Vector2)[s] +PlaySpin(Vector2,float)[s] +PlayThrow(Vector2)[s] +ThrowBurst(Vector2,Vector2)[s] +GripDrip(Vector2)[s] +SpinFling(Vector2,Vector2)[s] +TetherDrip(Vector2)[s] +MouthMist(Vector2,Vector2)[s] +Drool(Vector2)[s] +BiteSnap(Vector2)[s] +ClampBurst(Vector2)[s] +ChompSnap(Vector2)[s] +PlayChomp(Vector2)[s] +ImpactBurst(Vector2,Vector2,float)[s] +PlayImpact(Vector2,float)[s] +HitBlood(Vector2)[s] +DrawTeeth(Vector2,Vector2,float,Vector2,float,float,Color)[s]
**BloodButchererGlobalItem.cs** uses: BloodButchererSwingProjectile, BloodButchererTuning, ReworkToggle
  class BloodButchererGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**BloodButchererGripNPC.cs** uses: BloodButchererFx, BloodButchererTuning, CameraShake, Snarable
  class BloodButchererGripNPC : GlobalNPC
    +InstancePerEntity:bool[ov] +HoldTick:long +LaunchTick:long +ImpactOwner:int +ImpactBaseDamage:int +Held:bool +Launched:bool +BeginImpact(int,int) +PreAI(NPC)[ov] +CanHitPlayer(NPC,Player,ref int)[ov]
**BloodButchererSpinTrailStyle.cs** uses: BloodButchererTuning, SweepFade, SweepTrailStyle
  class BloodButchererSpinTrailStyle : SweepTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +Fade:SweepFade[ov] +GetColor(float,float)[ov]
**BloodButchererSwingProjectile.cs** uses: BloodButchererFx, BloodButchererGripNPC, BloodButchererJawTrailStyle, BloodButchererSpinTrailStyle, BloodButchererTether, BloodButchererTuning, CameraShake, DetachedTrails, HeldAim, HeldSwordPose, PixelFan, PixelTrail, Snarable, SweepTrail, WedgeHit
  class BloodButchererSwingProjectile : ModProjectile
    +Texture:string[ov] +Finished:bool +Load()[ov] +Unload()[ov] +AI()[ov] +CanDamage()[ov] +CanHitNPC(NPC)[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
    enum Branch
      {Undecided, Miss, Clamp, Grip}
**BloodButchererTether.cs** uses: BloodButchererTuning, PixelLine
  class BloodButchererTether
    +Draw(Vector2,Vector2,Vector2,float,float,int,Color)
**BloodButchererTrail.cs** uses: BloodButchererTuning, PixelTrailStyle
  class BloodButchererJawTrailStyle : PixelTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Layers:int[ov] +GetWidth(int,float)[ov] +GetColor(int,float)[ov]
**BloodButchererTuning.cs**
  static class BloodButchererTuning
    +BladeLength:float[s] +HandleLength:float[s] +SwordScale:float[s] +WindupTicks:int[s] +ThrustTicks:int[s] +OpenTicks:int[s] +GapeTicks:int[s] +BiteTicks:int[s] +ChompCount:int[s] +ChompTicks:int[s] +ChompOpenAmount:float[s] +ChompDamageMultiplier:float[s] +ChompShake:float[s] +RecoverTicks:int[s] +DecideWaitTicks:int[s] +HandoffWaitTicks:int[s] +AttackSpeedInfluence:float[s] +SpeedScaleMin:float[s] +SpeedScaleMax:float[s] +PullTicks:int[s] +SpinTicks:int[s] +LockTicks:int[s] +SpinTopSpeed:float[s] +ChompTurnSpeed:float[s] +WindDownTicks:int[s] +WindDownRecoverTicks:int[s] +ReleaseHoldTicks:int[s] +ReleaseOpenTicks:int[s] +SpinOffset:float[s] +PinRatio:float[s] +LaunchSpeed:float[s] +LaunchAiOffTicks:int[s] +LaunchGravity:float[s] +LaunchMaxFall:float[s] +GripTickDamageMultiplier:float[s] +GripTickInterval:int[s] +LaunchDamageMultiplier:float[s] +MaxGrabSize:float[s] +LaunchShake:float[s] +SpinWhooshPitchLow:float[s] +SpinWhooshPitchHigh:float[s] +JawTrailCutTicks:int[s] +SpinSweepDamageMultiplier:float[s] +SpinSweepHitInterval:int[s] +SpinSweepMinSpeed:float[s] +SpinSweepWidth:float[s] +ImpactMinSpeed:float[s] +ImpactDamageMultiplier:float[s] +ImpactMaxMultiplier:float[s] +ImpactShake:float[s] +ImpactCooldownTicks:int[s] +CollisionMinSpeed:float[s] +CollisionPadding:float[s] +CollisionThrownDamageMultiplier:float[s] +CollisionVictimDamageMultiplier:float[s] +CollisionKnockback:float[s] +TrailFullSpeed:float[s] +TrailFillTo:float[s] +SpinTrailLifeTicks:int[s] +SpinTrailRails:int[s] +SpinTrailOpacity:float[s] +SpinTrailSamplesPerTick:int[s] +TrailOuter:float[s] +TrailLagTicks:float[s] +TetherRestLength:float[s] +TetherWidth:float[s] +TetherThinWidth:float[s] +TetherSag:float[s] +TetherMaxSag:float[s] +TetherTrailing:float[s] +TetherMaxTrailing:float[s] +TetherWobble:float[s] +TetherSegments:int[s] +TetherDarkColor:Color[s] +TetherMidColor:Color[s] +TetherGlowColor:Color[s] +WindupPullback:float[s] +ThrustDistance:float[s] +BiteLungeDistance:float[s] +BiteAimEase:float[s] +BiteAimSyncStep:float[s] +JawOpenDeg:float[s] +CatchPadding:float[s] +BiteBodyWidth:float[s] +BiteDamageMultiplier:float[s] +OtherDamageMultiplier:float[s] +ClampShake:float[s] +PixelSize:float[s] +TeethCount:int[s] +ToothLength:float[s] +FlashTicks:int[s] +TrailLifeTicks:int[s] +TrailWidth:float[s] +TrailSamplesPerTick:int[s] +CrimsonColor:Color[s] +BrightColor:Color[s] +BoneColor:Color[s]

### Content/Weapons/Melee/PreHardmode/Broadsword/BoneSword/
**BoneProjectile.cs** uses: BoneSwordFx, BoneSwordPlayer, BoneSwordTuning, PopPhysics
  class BoneProjectile : ModProjectile
    +Texture:string[ov] +Age:int +OnSpawn(IEntitySource)[ov] +EnforceCap(Player,int)[s] +SpawnOne(IEntitySource,Player,Vector2)[s] +AI()[ov] +OnTileCollide(Vector2)[ov] +PreDraw(ref Color)[ov]
**BoneSwordBladeProjectile.cs** uses: BoneProjectile, BoneSwordBladeTune, BoneSwordEdgeProjectile, BoneSwordFx, BoneSwordPlayer, BoneSwordSprites, BoneSwordSweepTrailStyle, BoneSwordTuning, ChargedBladePose, ChargedBladeProjectile, ChargedBladeTrailStyle, Contact, IChargedBladeTuning
  class BoneSwordBladeProjectile : ChargedBladeProjectile
    +Texture:string[ov] #Tune:IChargedBladeTuning[ov] #ItemType:int[ov] #SpriteAsset:Asset<Texture2D>[ov] #SpriteOverride:Texture2D[ov] +OnSpawn(IEntitySource)[ov] +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] #OnSwingBegan()[ov] +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] #FirstSwingDown:bool[ov] #OwnerCharge(Player)[ov] #AddOwnerCharge(Player,float)[ov] #DrawsTrail:bool[ov] #GripSideOffset:float[ov] #CreateTrailStyle()[ov] #StabAvailable(Player)[ov] #OnStabImpacted(Player)[ov] #FxPlaySwing(Vector2,float)[ov] #FxSwingDust(Vector2,Vector2,float)[ov] #FxChargeHit(Vector2)[ov] #FxCharged(Vector2,Vector2)[ov] #FxPlayStabWindup(Vector2)[ov] #FxStabImpact(Vector2)[ov] #FxSparkle(Vector2,Vector2)[ov] #SwingLight(float)[ov] #FxHitSpark(Vector2,float)[ov] #TickVisuals(ChargedBladePose)[ov] #DrawAfterBlade(ChargedBladePose)[ov] #OnOwnerHit(NPC,HitInfo,bool)[ov]
**BoneSwordBladeTune.cs** uses: BoneSwordSprites, BoneSwordTuning, IChargedBladeTuning, WoodenSwordBladeTune, WoodenSwordTuning
  class BoneSwordBladeTune : IChargedBladeTuning
    +BladeLength:float +SwingLowDeg:float +SwingHighDeg:float +ChainAnticipateTicks:int +AnticipateTicks:int +ChainAnticipateDeg:float +AnticipateDeg:float +SwingTicks:int +RecoverTicks:int +SwingEasePower:float +OvershootDeg:float +AnticipateTiltDeg:float +TrailLagTicks:float +TrailOuter:float +TrailInnerLow:float +TrailExpandBy:float +HitLengthScale:float +HitWidth:float +DamageMultiplier:float +KnockbackMultiplier:float +HitShake:float +GripOffset:float +ReadyArmDeg:float +ReadyTiltDeg:float +TiltLowDeg:float +TiltHighDeg:float +SwordScale:float +ChargedAt:float +ChargeSyncStep:float +ChargeShowEase:float +OutlineFade:float +IdleBobTicks:int +IdleBobDeg:float +IdleEase:float +StabBlendOut:float +SparkleChance:float +FlashTicks:int +StabBufferTicks:int +StabTurnTicks:int +StabAimTicks:int +StabPlungeTicks:int +StabArmDeg:float +StabChestOffsetY:float +StabAimDistance:float +StabDepth:float +StabShake:float +StabHoldTicks:int +StabHitShake:float +MaxSpeedScale:float +SpeedCurvePower:float +AttackSpeedInfluence:float +MinSpeed:float +MaxSpeed:float +TrailSamplesPerTick:int +TrailInnerHigh:float +SweepHitSteps:int +ChargePerHit:float +GlowMaxAlpha:float +OutlineColor:Color +GlowScale:float +OutlinePulseTicks:int +OutlineMin:float +OutlineMax:float +OutlineWidth:float +OutlineCoreColor:Color +CoreColor:Color +ShowBladeDebug:bool
**BoneSwordEdgeProjectile.cs** uses: BoneSwordFx, BoneSwordSprites, BoneSwordTuning, TileProbe
  class BoneSwordEdgeProjectile : ModProjectile
    +Texture:string[ov] +CanDamage()[ov] +DrawBehind(int,List<int>,List<int>,List<int>,List<int>,List<int>)[ov] +AI()[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**BoneSwordFx.cs** uses: BoneSwordTuning, CameraShake
  static class BoneSwordFx
    +SoundFolder:string[s] +PlaySwing(Vector2,bool)[s] +SwingDust(Vector2,Vector2)[s] +HitSpark(Vector2)[s] +EdgeTrail(Vector2,Vector2)[s] +EdgeLand(Vector2)[s] +EdgeRattle(Vector2,float)[s] +EdgeRattleDust(Vector2)[s] +EdgeFade(Vector2)[s] +BoneSpawn(Vector2)[s] +BonePickup(Vector2)[s] +BoneBreak(Vector2)[s] +Regrow(Vector2,Vector2)[s] +Break(Vector2,Vector2)[s]
**BoneSwordGlobalItem.cs** uses: BoneSwordSprites, ReworkToggle
  class BoneSwordGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Unload()[ov]
**BoneSwordPlayer.cs** uses: BoneSwordBladeProjectile, BoneSwordTuning, IwrNet, IwrPacket, ReworkToggle
  class BoneSwordPlayer : ModPlayer
    +Broken:bool +Bones:int +HoldsSword:bool +CanCollect:bool +CollectBone() +CopyClientState(ModPlayer)[ov] +SendClientChanges(ModPlayer)[ov] +SyncPlayer(int,int,bool)[ov] +ReadState(BinaryReader,int)[s] +PostUpdate()[ov]
**BoneSwordSprites.cs**
  static class BoneSwordSprites
    +Folder:string[s] +Intact:Texture2D[s] +Handle:Texture2D[s] +Edge:Texture2D[s] +Unload()[s]
**BoneSwordSweepTrailStyle.cs** uses: BoneSwordTuning, ChargedBladeTrailStyle, SweepFade
  class BoneSwordSweepTrailStyle : ChargedBladeTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +Fade:SweepFade[ov] +TailLifeScale:float[ov] +GetColor(float,float)[ov]
**BoneSwordTuning.cs** uses: PopTune
  static class BoneSwordTuning
    +HeavySwingLowDeg:float[s] +HeavySwingHighDeg:float[s] +HeavyAnticipateTicks:int[s] +HeavyChainAnticipateTicks:int[s] +HeavyAnticipateDeg:float[s] +HeavyChainAnticipateDeg:float[s] +HeavySwingTicks:int[s] +HeavyRecoverTicks:int[s] +HeavySwingEasePower:float[s] +HeavyOvershootDeg:float[s] +HeavyAnticipateTiltDeg:float[s] +HeavyHitLengthScale:float[s] +HeavyHitWidth:float[s] +HeavySweepHitSteps:int[s] +HeavyDamageMultiplier:float[s] +HeavyKnockbackMultiplier:float[s] +HeavyHitShake:float[s] +HeavyTrailLagTicks:float[s] +HeavyTrailOuter:float[s] +HeavyTrailInnerLow:float[s] +HeavyTrailExpandBy:float[s] +HeavyTrailLifeTicks:int[s] +HeavyTrailRails:int[s] +HeavyTrailOpacity:float[s] +BrokenSwingLowDeg:float[s] +BrokenSwingHighDeg:float[s] +BrokenAnticipateTicks:int[s] +BrokenChainAnticipateTicks:int[s] +BrokenAnticipateDeg:float[s] +BrokenChainAnticipateDeg:float[s] +BrokenSwingTicks:int[s] +BrokenRecoverTicks:int[s] +BrokenSwingEasePower:float[s] +BrokenOvershootDeg:float[s] +BrokenAnticipateTiltDeg:float[s] +BrokenHitLengthScale:float[s] +BrokenHitWidth:float[s] +BrokenSweepHitSteps:int[s] +BrokenDamageMultiplier:float[s] +BrokenKnockbackMultiplier:float[s] +BrokenHitShake:float[s] +BrokenTrailLagTicks:float[s] +BrokenTrailOuter:float[s] +BrokenTrailInnerLow:float[s] +BrokenTrailExpandBy:float[s] +BrokenTrailLifeTicks:int[s] +BrokenTrailRails:int[s] +BrokenTrailOpacity:float[s] +ShowBrokenHitboxDebug:bool[s] +ShowHeavyHitboxDebug:bool[s] +GripOffset:float[s] +GripSideOffset:float[s] +SwingLight:float[s] +PixelSize:float[s] +TailLifeScale:float[s] +TrailCore:Color[s] +TrailMid:Color[s] +TrailDeep:Color[s] +BreakAlong:float[s] +BreakDustCount:int[s] +BreakChipCount:int[s] +BreakDustSpeed:float[s] +BreakShake:float[s] +BreakShakeFrames:int[s] +BreakSoundVolume:float[s] +HitSparkCount:int[s] +SwingDustChance:float[s] +HeavySwingSoundVolume:float[s] +HeavySwingSoundPitch:float[s] +BrokenSwingSoundVolume:float[s] +BrokenSwingSoundPitch:float[s] +BoneChance:float[s] +MaxBones:int[s] +BoneLifeTicks:int[s] +BonesToRegrow:int[s] +PickupDelayTicks:int[s] +PickupRange:int[s] +MagnetRange:float[s] +BoneHitboxSize:int[s] +BoneDrawScale:float[s] +PopInTicks:int[s] +BoneLight:float[s] +PopSpeedMin:float[s] +PopSpeedMax:float[s] +PopSideSpeed:float[s] +BoneGravity:float[s] +BoneMaxFallSpeed:float[s] +BoneAirDrag:float[s] +BoneBounceKeep:float[s] +BoneGroundFriction:float[s] +BoneSettleSpeed:float[s] +BoneSpinMin:float[s] +BoneSpinMax:float[s] +BoneGroundSpinKeep:float[s] +BoneMagnetAccel:float[s] +BoneMagnetMaxSpeed:float[s] +BoneMagnetDamp:float[s] +BoneSpawnDustCount:int[s] +BonePickupDustCount:int[s] +BoneBreakDustCount:int[s] +BoneSpawnSoundVolume:float[s] +BonePickupSoundVolume:float[s] +BoneBreakSoundVolume:float[s] +Pop:PopTune[s] +RegrowDustCount:int[s] +RegrowBurstCount:int[s] +RegrowSoundVolume:float[s] +RegrowLightTicks:int[s] +RegrowLight:float[s] +EdgeThrowSpeedMin:float[s] +EdgeThrowSpeedMax:float[s] +EdgeThrowUp:float[s] +EdgeGravity:float[s] +EdgeMaxFallSpeed:float[s] +EdgeAirDrag:float[s] +EdgeSpinMin:float[s] +EdgeSpinMax:float[s] +EdgeWallBounce:float[s] +EdgeWallReachPx:float[s] +EdgeFloorSnapPx:float[s] +EdgeBoxPx:int[s] +EdgeTipFactor:float[s] +EdgeEmbedPx:float[s] +EdgeStuckTiltDeg:float[s] +EdgeFallbackScale:float[s] +EdgeFlightMaxTicks:int[s] +EdgeSnapTicks:int[s] +EdgeRattleTicks:int[s] +EdgeRattleAmpDeg:float[s] +EdgeRattlePeriodTicks:float[s] +EdgeStuckTicks:int[s] +EdgeFadeTicks:int[s] +EdgeTrailChance:float[s] +EdgeLandDust:int[s] +EdgeLandSoundVolume:float[s] +EdgeRattleSoundVolume:float[s] +EdgeDrawBehindTiles:bool[s] +EdgeBehindTilesWhileFlying:bool[s]

### Content/Weapons/Melee/PreHardmode/Broadsword/BreathingReed/
**BreathingReedAirDust.cs** uses: BreathingReedTuning
  class BreathingReedAirDust : ModDust
    +Texture:string[ov] +OnSpawn(Dust)[ov] +Update(Dust)[ov]
**BreathingReedBubbleProjectile.cs** uses: BreathingReedFx, BreathingReedTuning
  class BreathingReedBubbleProjectile : ModProjectile
    +Texture:string[ov] +AI()[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnKill(int)[ov]
**BreathingReedFx.cs** uses: BreathingReedAirDust, BreathingReedTuning
  static class BreathingReedFx
    +Inhale(bool,Vector2)[s] +Bubbling(Vector2,Vector2)[s] +Pop(Vector2)[s] +Blow(Vector2,Vector2)[s] +Muffled(Vector2,int)[s] +Cough(bool,Vector2,Vector2)[s]
**BreathingReedGlobalItem.cs** uses: BreathingReedPlayer, ReworkToggle
  class BreathingReedGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov]
**BreathingReedLoopSound.cs** uses: BreathingReedTuning
  class BreathingReedLoopSound
    +Update(Projectile,float)
**BreathingReedPlayer.cs** uses: BreathingReedBubbleProjectile, BreathingReedProjectile, BreathingReedTuning, ReworkToggle
  class BreathingReedPlayer : ModPlayer
    +BlowHeld:bool +Load()[ov] +UpdateDead()[ov] +HideDrawLayers(PlayerDrawSet)[ov] +PostUpdate()[ov]
**BreathingReedProjectile.cs** uses: BreathingReedFx, BreathingReedLoopSound, BreathingReedTuning, HeldSwordIdle, HeldSwordPose, IBehindHandDrawer, PixelLine, ReworkToggle
  class BreathingReedProjectile : ModProjectile, IBehindHandDrawer
    +Idle:int[c] +Blowing:int[c] +Blocked:int[c] +Coughing:int[c] +Bubbling:int[c] +StrainSteps:int[c] +Strain:int +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +IsBlowing(int)[s] +InLiquid(Vector2,out int)[s] +Texture:string[ov] +Mouth(Player,int)[s] +ShouldUpdatePosition()[ov] +CanDamage()[ov] +AI()[ov] +PreDraw(ref Color)[ov] +AddBehindHandDrawData(ref PlayerDrawSet)
**BreathingReedTuning.cs**
  static class BreathingReedTuning
    +BubbleDamageMult:float[s] +BubbleKnockback:float[s] +BubbleEveryTicks:int[s] +MaxBubbles:int[s] +BubbleLifeTicks:int[s] +BubbleSpeed:float[s] +BubbleSpreadDeg:float[s] +BubbleDrag:float[s] +BubbleRise:float[s] +BubbleWobblePx:float[s] +BubbleScale:float[s] +PropelAccel:float[s] +PropelMaxSpeed:float[s] +PropelSyncTicks:int[s] +ReedLength:float[s] +MouthX:float[s] +MouthY:float[s] +ReedOffset:float[s] +ArmReach:float[s] +ShakeStartFraction:float[s] +ShakeDeg:float[s] +SpriteTurnDeg:float[s] +AimEase:float[s] +IdleBobDeg:float[s] +IdleBobTicks:int[s] +BlowSeconds:float[s] +CoughTicks:int[s] +BreathRecoverSeconds:float[s] +InhaleMinLost:float[s] +PushRange:float[s] +PushHalfAngleDeg:float[s] +PushStartWidth:float[s] +PushAccel:float[s] +PushMaxSpeed:float[s] +PushFarStrength:float[s] +PushNeedsLineOfSight:bool[s] +NetUpdateTicks:int[s] +AirDustPerTick:int[s] +AirDustSpeed:float[s] +AirDustSpreadDeg:float[s] +BlowVolume:float[s] +BubblingVolume:float[s] +LoopOverlapFraction:float[s] +BlowFadeSeconds:float[s] +CoughVolume:float[s] +InhaleVolume:float[s] +DustDrag:float[s] +DustShrink:float[s] +DustDeflect:float[s] +ShowHitboxDebug:bool[s]

### Content/Weapons/Melee/PreHardmode/Broadsword/CandyCaneSword/
**CandyBlastProjectile.cs** uses: CandyCaneSwordTuning
  class CandyBlastProjectile : ModProjectile
    +Texture:string[ov] +ShouldUpdatePosition()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +PreDraw(ref Color)[ov]
**CandyCaneSwordBladeProjectile.cs** uses: CandyCaneSwordBladeTune, CandyCaneSwordFx, CandyCaneSwordPlayer, CandyCaneSwordPurple, CandyCaneSwordSprites, CandyCaneSwordSweepTrailStyle, CandyCaneSwordTuning, CandyKind, CandyKinds, CandyProjectile, ChargedBladeProjectile, ChargedBladeTrailStyle, Contact, IChargedBladeTuning
  class CandyCaneSwordBladeProjectile : ChargedBladeProjectile
    +Texture:string[ov] #Tune:IChargedBladeTuning[ov] #ItemType:int[ov] #SpriteAsset:Asset<Texture2D>[ov] #SpriteOverride:Texture2D[ov] #TrailLag(bool)[ov] +OnSpawn(IEntitySource)[ov] #OwnerCharge(Player)[ov] #AddOwnerCharge(Player,float)[ov] #DrawsTrail:bool[ov] #GripSideOffset:float[ov] #OnOwnerSwingBegan()[ov] #CreateTrailStyle()[ov] #StabAvailable(Player)[ov] #OnStabImpacted(Player)[ov] #FxPlaySwing(Vector2,float)[ov] #FxSwingDust(Vector2,Vector2,float)[ov] #FxChargeHit(Vector2)[ov] #FxCharged(Vector2,Vector2)[ov] #FxPlayStabWindup(Vector2)[ov] #FxStabImpact(Vector2)[ov] #FxSparkle(Vector2,Vector2)[ov] #SwingLight(float)[ov] #FxHitSpark(Vector2,float)[ov] #OnOwnerHit(NPC,HitInfo,bool)[ov]
**CandyCaneSwordBladeTune.cs** uses: CandyCaneSwordSprites, CandyCaneSwordTuning, IChargedBladeTuning, WoodenSwordBladeTune, WoodenSwordTuning
  class CandyCaneSwordBladeTune : IChargedBladeTuning
    +BladeLength:float +ReadyArmDeg:float +ReadyTiltDeg:float +SwingLowDeg:float +SwingHighDeg:float +TiltLowDeg:float +TiltHighDeg:float +ChainAnticipateTicks:int +AnticipateTicks:int +ChainAnticipateDeg:float +AnticipateDeg:float +SwingTicks:int +RecoverTicks:int +SwingEasePower:float +OvershootDeg:float +AnticipateTiltDeg:float +SwordScale:float +ChargedAt:float +ChargeSyncStep:float +ChargeShowEase:float +OutlineFade:float +IdleBobTicks:int +IdleBobDeg:float +IdleEase:float +StabBlendOut:float +SparkleChance:float +FlashTicks:int +StabBufferTicks:int +StabTurnTicks:int +StabAimTicks:int +StabPlungeTicks:int +StabArmDeg:float +StabChestOffsetY:float +StabAimDistance:float +StabDepth:float +StabShake:float +StabHoldTicks:int +StabHitShake:float +MaxSpeedScale:float +SpeedCurvePower:float +AttackSpeedInfluence:float +MinSpeed:float +MaxSpeed:float +TrailSamplesPerTick:int +TrailLagTicks:float +TrailOuter:float +TrailInnerLow:float +TrailInnerHigh:float +TrailExpandBy:float +SweepHitSteps:int +HitLengthScale:float +HitWidth:float +DamageMultiplier:float +KnockbackMultiplier:float +HitShake:float +ChargePerHit:float +GripOffset:float +GlowMaxAlpha:float +OutlineColor:Color +GlowScale:float +OutlinePulseTicks:int +OutlineMin:float +OutlineMax:float +OutlineWidth:float +OutlineCoreColor:Color +CoreColor:Color +ShowBladeDebug:bool
**CandyCaneSwordFx.cs** uses: CameraShake, CandyCaneSwordTuning, CandyKind, CandyKinds
  static class CandyCaneSwordFx
    +SoundFolder:string[s] +SheetPath:string[s] +PlaySwing(Vector2)[s] +HitSpark(Vector2,CandyKind)[s] +Burst(Vector2,CandyKind,int,float,float)[s] +Spawn(Vector2,CandyKind)[s] +Break(Vector2,CandyKind)[s] +Pickup(Vector2,CandyKind)[s] +RedExplosion(Vector2)[s] +BlueStick(Vector2)[s] +BlueTick(Vector2)[s] +KillBurst(Vector2)[s]
**CandyCaneSwordGlobalItem.cs** uses: CandyCaneSwordPlayer, CandyCaneSwordPurple, CandyCaneSwordSprites, CandyCaneSwordTuning, ReworkToggle
  class CandyCaneSwordGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov] +Unload()[ov] +PreDrawInInventory(Item,SpriteBatch,Vector2,Rectangle,Color,Color,Vector2,float)[ov] +PreDrawInWorld(Item,SpriteBatch,Color,Color,ref float,ref float,int)[ov]
**CandyCaneSwordPlayer.cs** uses: CandyCaneSwordBladeProjectile, CandyKind, CandyKinds, GrapeBuff, IwrNet, IwrPacket, ReworkToggle
  class CandyCaneSwordPlayer : ModPlayer
    +NextCandy:CandyKind +CopyClientState(ModPlayer)[ov] +SendClientChanges(ModPlayer)[ov] +SyncPlayer(int,int,bool)[ov] +ReadNext(BinaryReader,int)[s] +UpdateDyes()[ov] +PostUpdateBuffs()[ov] +PostUpdate()[ov]
**CandyCaneSwordPurple.cs** uses: CandyCaneSwordTuning, CandyKind, EasterEgg
  static class CandyCaneSwordPurple
    +Active:bool[s] +CandySheet()[s] +Sword()[s] +Cell(CandyKind,int)[s] +Unload()[s]
**CandyCaneSwordSprites.cs** uses: CandyKind
  static class CandyCaneSwordSprites
    +SheetPath:string[s] +Cells:int[s] +CellSize:Vector2[s] +Cell(CandyKind)[s] +Unload()[s]
**CandyCaneSwordSweepTrailStyle.cs** uses: CandyCaneSwordTuning, CandyKind, CandyKinds, ChargedBladeTrailStyle, SweepFade
  class CandyCaneSwordSweepTrailStyle : ChargedBladeTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +Fade:SweepFade[ov] +TailLifeScale:float[ov] +GetColor(float,float)[ov]
**CandyCaneSwordTuning.cs** uses: PopTune
  static class CandyCaneSwordTuning
    +SpawnChance:float[s] +GreenChanceFullHealth:float[s] +GreenChanceNoHealth:float[s] +BlueEnabled:bool[s] +BurstMin:int[s] +BurstMax:int[s] +BurstSpreadDeg:float[s] +BurstSpeedMin:float[s] +BurstSpeedMax:float[s] +PopSpeedMin:float[s] +PopSpeedMax:float[s] +PopSideSpeed:float[s] +MaxCandies:int[s] +RedLifeTicks:int[s] +GreenLifeTicks:int[s] +BlueLifeTicks:int[s] +YellowLifeTicks:int[s] +PopInTicks:int[s] +Gravity:float[s] +MaxFallSpeed:float[s] +AirDrag:float[s] +BounceKeep:float[s] +GroundFriction:float[s] +SettleSpeed:float[s] +SpinMin:float[s] +SpinMax:float[s] +GroundSpinKeep:float[s] +Pop:PopTune[s] +PickupDelayTicks:int[s] +PickupRange:int[s] +MagnetRange:float[s] +MagnetAccel:float[s] +MagnetMaxSpeed:float[s] +MagnetDamp:float[s] +RequestRetryTicks:int[s] +ServerReachSlack:float[s] +HealAmount:int[s] +HealOnlyWhenHurt:bool[s] +SugarRushTicksPerCandy:int[s] +SugarRushMaxTicks:int[s] +SugarRushAttackSpeed:float[s] +SugarRushMoveSpeed:float[s] +GrapeTicks:int[s] +PurpleStyleCount:int[s] +PurpleText:Color[s] +RedBlastRadius:float[s] +RedExplodeOnEnemy:bool[s] +RedEnemyReach:float[s] +RedBlastTicks:int[s] +RedBlastDamageMultiplier:float[s] +RedBlastKnockback:float[s] +RedBlastShake:float[s] +BlueStickDelayTicks:int[s] +SourceIgnoreTicks:int[s] +BlueStickReach:float[s] +BlueMaxPerEnemy:int[s] +BlueDamageMultiplier:float[s] +BlueHitIntervalTicks:int[s] +StickSoundVolume:float[s] +HitboxSize:int[s] +CellSize:int[s] +Columns:int[s] +StyleCount:int[s] +DrawScale:float[s] +FallbackSize:float[s] +LightStrength:float[s] +SwingLight:float[s] +GripOffset:float[s] +GripSideOffset:float[s] +ShowHitboxDebug:bool[s] +HitSparkCount:int[s] +SpawnDustCount:int[s] +BreakDustCount:int[s] +PickupDustCount:int[s] +BlastDustCount:int[s] +BlastSmokeCount:int[s] +KillBurstDustCount:int[s] +KillBurstShake:float[s] +SwingSoundVolume:float[s] +SpawnSoundVolume:float[s] +BreakSoundVolume:float[s] +PickupSoundVolume:float[s] +BlastSoundVolume:float[s] +TrailSamplesPerTick:int[s] +TrailLagTicksDown:float[s] +TrailLagTicksUp:float[s] +TrailOuter:float[s] +TrailInnerLow:float[s] +TrailInnerHigh:float[s] +TrailExpandBy:float[s] +PixelSize:float[s] +TrailLifeTicks:int[s] +TailLifeScale:float[s] +TrailRails:int[s] +TrailOpacity:float[s] +TrailCore:Color[s] +TrailDeepScale:float[s]
**CandyKind.cs** uses: CandyCaneSwordTuning
  enum CandyKind
    {Red, Green, Blue, Yellow}
  static class CandyKinds
    +Tint(CandyKind)[s] +DustOf(CandyKind)[s] +LifeTicks(CandyKind)[s] +IsPickup(CandyKind)[s] +Pick(Player)[s]
**CandyPickup.cs** uses: CandyCaneSwordFx, CandyCaneSwordPurple, CandyCaneSwordTuning, CandyKind, CandyProjectile, GrapeBuff, IwrNet, IwrPacket, SugarRushBuff
  static class CandyPickup
    +Request(Projectile)[s] +ReadRequest(BinaryReader,int)[s] +ReadGrant(BinaryReader)[s]
**CandyProjectile.cs** uses: CandyBlastProjectile, CandyCaneSwordFx, CandyCaneSwordPurple, CandyCaneSwordTuning, CandyKind, CandyKinds, CandyPickup, FruitSprites, PopPhysics
  class CandyProjectile : ModProjectile
    +Texture:string[ov] +Age:int +Claimed:bool +SourceNpc:int +SourceIgnoreTicks:int +Kind:CandyKind +EnforceCap(Player,int)[s] +EnforceFruitCap(Player,int,int)[s] +SpawnFruit(IEntitySource,Player,Vector2,Vector2,int,CandyKind,int,int,int)[s] +SpawnOne(IEntitySource,Player,Vector2,int,CandyKind,int)[s] +SpawnBurst(IEntitySource,Player,Vector2,int)[s] +CanPick(CandyKind,Player)[s] +CanBeClaimedBy(Player) +ShouldUpdatePosition()[ov] +AI()[ov] +OnTileCollide(Vector2)[ov] +PreDraw(ref Color)[ov]

### Content/Weapons/Melee/PreHardmode/Broadsword/EnchantedSword/
**EnchantedSwordBladeProjectile.cs** uses: CameraShake, DetachedTrails, EnchantedSwordFx, EnchantedSwordPlayer, EnchantedSwordSweepTrailStyle, EnchantedSwordTuning, EtherealBeamProjectile, HeldAim, HeldSwordPose, PixelFan, PixelOutline, RemoteHitTracker, SegmentHit, Stage, SweepTrail
  class EnchantedSwordBladeProjectile : ModProjectile
    +Texture:string[ov] +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +AI()[ov] +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**EnchantedSwordFx.cs** uses: EnchantedBoomerangFx
  static class EnchantedSwordFx
    +PlaySwing(Vector2,bool)[s] +PlayHit(Vector2,float)[s] +SwingDust(Vector2,Vector2,float)[s] +HitSpark(Vector2,float)[s] +StageUp(Vector2,Vector2,int)[s] +Full(Vector2,Vector2)[s] +FullPulse(Vector2)[s] +NotReady(Vector2)[s] +Throw(Vector2,Vector2)[s] +BeamDust(Vector2,Vector2)[s] +BeamEnd(Vector2,bool)[s] +Sparkle(Vector2,Vector2)[s] +GhostAppear(Vector2)[s] +GhostDust(Vector2,Vector2)[s] +StabChargeStart(Vector2)[s] +StabCharge(Vector2,float)[s] +StabImpact(Vector2)[s] +GhostVanish(Vector2,float)[s]
**EnchantedSwordGlobalItem.cs** uses: ReworkToggle
  class EnchantedSwordGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**EnchantedSwordPlayer.cs** uses: EnchantedSwordBladeProjectile, EnchantedSwordTuning, ReworkToggle
  class EnchantedSwordPlayer : ModPlayer
    +Hits:int +Find(int,int)[s] +AddHit(Player)[s] +IsFull(Player)[s] +Spend(Player)[s] +OnRespawn()[ov] +PostUpdate()[ov]
**EnchantedSwordTrail.cs** uses: EnchantedSwordTuning, Stage, SweepFade, SweepTrailStyle
  class EnchantedSwordSweepTrailStyle : SweepTrailStyle
    +Stage:float +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +Fade:SweepFade[ov] +TailLifeScale:float[ov] +GetColor(float,float)[ov]
**EnchantedSwordTuning.cs**
  static class EnchantedSwordTuning
    +BladeLength:float[s] +SwordScale:float[s] +GripOffset:float[s] +ShowBladeDebug:bool[s] +DamageMultiplier:float[s] +KnockbackMultiplier:float[s] +ThrustDamageMultiplier:float[s] +ThrustKnockbackMultiplier:float[s] +HitLengthScale:float[s] +HitWidth:float[s] +SweepHitSteps:int[s] +HitsToDischarge:int[s] +HitsPerStage:int[s] +HitHoldTicks:int[s] +StageShowEase:float[s] +HitShake:float[s] +DischargeShake:float[s] +DischargeBurstRadius:float[s] +ThrowBufferTicks:int[s] +ThrowAnticipateTicks:int[s] +ThrowChainAnticipateTicks:int[s] +ThrowTicks:int[s] +ThrowReleaseFraction:float[s] +ThrowShake:float[s] +BeamSpeed:float[s] +BeamRangeTiles:float[s] +BeamHitWidth:float[s] +BeamDamageMultiplier:float[s] +BeamKnockbackMultiplier:float[s] +BeamExplosionDamageMultiplier:float[s] +BeamTrailLifeTicks:int[s] +BeamTrailWidth:float[s] +BeamTrailSamples:int[s] +BeamDustChance:float[s] +StartKind:int[s] +CycleResetTicks:int[s] +SwingHitsToThrust:int[s] +AttackSpeedInfluence:float[s] +MinSpeed:float[s] +MaxSpeed:float[s] +AnticipateTicks:int[s] +AnticipateDeg:float[s] +ChainAnticipateTicks:int[s] +ChainAnticipateDeg:float[s] +AnticipateTiltDeg:float[s] +SwingTicks:int[s] +SwingEasePower:float[s] +OvershootDeg:float[s] +RecoverTicks:int[s] +SwingHighDeg:float[s] +SwingLowDeg:float[s] +TiltHighDeg:float[s] +TiltLowDeg:float[s] +ThrustWindArmDeg:float[s] +ThrustAnticipateTicks:int[s] +ThrustChainAnticipateTicks:int[s] +ThrustTicks:int[s] +ThrustEasePower:float[s] +ThrustPullPx:float[s] +ThrustReachPx:float[s] +ThrustSettle:float[s] +ReadyArmDeg:float[s] +ReadyTiltDeg:float[s] +IdleBobDeg:float[s] +IdleBobTicks:int[s] +IdleEase:float[s] +PixelSize:float[s] +TrailLifeTicks:int[s] +TailLifeScale:float[s] +TrailRails:int[s] +TrailExpandBy:float[s] +TrailInnerLow:float[s] +TrailInnerHigh:float[s] +TrailInnerThrust:float[s] +TrailOuter:float[s] +TrailLagTicks:float[s] +TrailSamplesPerTick:int[s] +TrailOpacityLow:float[s] +TrailOpacityHigh:float[s] +Stage3Strength:float[s] +Stage3Width:float[s] +Stage3PulseTicks:int[s] +FullSparkleChance:float[s] +FullPulseTicks:int[s] +Stage1Strength:float[s] +Stage2Strength:float[s] +Stage1Width:float[s] +Stage2Width:float[s] +Stage1PulseTicks:int[s] +Stage2PulseTicks:int[s] +OutlineMin:float[s] +OutlineMax:float[s] +GlowScale:float[s] +SparkleChance:float[s] +FlashTicks:int[s] +GhostSpinTurns:int[s] +GhostPassSpeed:float[s] +GhostPassMinTicks:int[s] +GhostPassMaxTicks:int[s] +GhostExitMargin:float[s] +GhostTurnTicks:int[s] +GhostRunUpPx:float[s] +GhostSpinHitDeg:float[s] +GhostHoldTicks:int[s] +GhostDriveTicks:int[s] +GhostDriveEasePower:float[s] +GhostEmbedFraction:float[s] +GhostFadeOutTicks:int[s] +GhostBladeLength:float[s] +GhostTremblePx:float[s] +MaxGhosts:int[s] +GhostRetargetRange:float[s] +GhostSpinDamageMultiplier:float[s] +GhostStabDamageMultiplier:float[s] +GhostStabKnockbackMultiplier:float[s] +GhostStabShake:float[s] +GhostSpriteOffsetDeg:float[s] +GhostSpritePivotX:float[s] +GhostSpritePivotY:float[s] +GhostExplosionDamageMultiplier:float[s] +GhostOpacity:float[s] +GhostGlowScale:float[s] +GhostTrailInner:float[s] +GhostAfterimageTicks:int[s] +OutlineColor:Color[s] +OutlineCoreColor:Color[s] +CoreColor:Color[s] +BlueColor:Color[s] +PinkColor:Color[s] +OutlineStrengthAt(float)[s] +OutlineWidthAt(float)[s] +PulseTicksAt(float)[s] +Stage01(float)[s]
**EtherealBeamProjectile.cs** uses: CameraShake, DetachedTrails, EnchantedSwordFx, EnchantedSwordTuning, EtherealBeamTrailStyle, EtherealSwordProjectile, PixelTrail, SegmentHit, StardustBurstProjectile
  class EtherealBeamProjectile : ModProjectile
    +Texture:string[ov] +Spawn(Player,Vector2,Vector2,int,float,int,IEntitySource)[s] +AI()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnTileCollide(Vector2)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**EtherealBeamTrail.cs** uses: EnchantedSwordTuning, PixelTrailStyle
  class EtherealBeamTrailStyle : PixelTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Layers:int[ov] +GetWidth(int,float)[ov] +GetColor(int,float)[ov]
**EtherealSwordProjectile.cs** uses: AfterimageTrail, CameraShake, DetachedTrails, EnchantedSwordFx, EnchantedSwordSweepTrailStyle, EnchantedSwordTuning, RemoteHitTracker, SegmentHit, Stage, StardustBurstProjectile, SweepTrail
  class EtherealSwordProjectile : ModProjectile
    +Texture:string[ov] +Spawn(Player,NPC,Vector2,int,float,IEntitySource,float)[s] +AI()[ov] +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]

### Content/Weapons/Melee/PreHardmode/Broadsword/ExoticScimitar/
**ExoticScimitarFx.cs** uses: ExoticScimitarTuning
  static class ExoticScimitarFx
    +PlayArc(Vector2,bool)[s] +PlayTurn(Vector2,int)[s] +Sparkle(Vector2,Vector2,Vector2)[s]
**ExoticScimitarGlobalItem.cs** uses: ExoticScimitarSwingProjectile, ReworkToggle
  class ExoticScimitarGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov]
**ExoticScimitarIdleProjectile.cs** uses: ExoticScimitarSwingProjectile, ExoticScimitarTuning, HeldIdleSwordProjectile, HeldSwordPose
  class ExoticScimitarIdleProjectile : HeldIdleSwordProjectile
    +Holds(int)[ov] #SwingType:int[ov] #ReadyArmDeg:float[ov] #ReadyTiltDeg:float[ov] #SwordScale:float[ov] #TryGetSwingPose(Projectile,out float,out float)[ov] #DrawBlade(Texture2D,Vector2,float,Vector2,float,SpriteEffects,Color)[ov]
**ExoticScimitarSwingProjectile.cs** uses: CameraShake, Contact, DetachedFlares, DetachedTrails, ExoticScimitarFx, ExoticScimitarTrailStyle, ExoticScimitarTuning, FlareParticleSet, HeldSwordPose, MetalSparks, OreSwordFlareStyle, OreSwordFx, OreSwordTuning, PixelFan, RemoteHitTracker, SweepTrail
  class ExoticScimitarSwingProjectile : ModProjectile
    +Texture:string[ov] +Spawn(Player,IEntitySource,bool,int,float)[s] +OnSpawn(IEntitySource)[ov] +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +IdlePose(out float,out float) +AI()[ov] +CanDamage()[ov] +CanHitNPC(NPC)[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**ExoticScimitarTrailStyle.cs** uses: ExoticScimitarTuning, SweepTrailStyle
  class ExoticScimitarTrailStyle : SweepTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +GetColor(float,float)[ov]
**ExoticScimitarTuning.cs**
  static class ExoticScimitarTuning
    +ReadyArmDeg:float[s] +ReadyBladeDeg:float[s] +FaceArmDeg:float[s] +FaceArmEndDeg:float[s] +TopArmDeg:float[s] +TopBladeDeg:float[s] +CockArmDeg:float[s] +CockBladeDeg:float[s] +DropArmDeg:float[s] +DropArmEndDeg:float[s] +DropBladeDeg:float[s] +AimTiltMaxDeg:float[s] +RiseTicks:int[s] +SpinTicks:int[s] +FinishUpTicks:int[s] +ReturnTicks:int[s] +CockTicks:int[s] +DropTicks:int[s] +FinishDownTicks:int[s] +SpinTurns:int[s] +MinSpinTurns:int[s] +MaxSpinTurns:int[s] +SpeedScalesTiming:bool[s] +SpinEase:float[s] +SwordScale:float[s] +BladeLengthScale:float[s] +GripOffset:float[s] +HitStart:float[s] +HitEnd:float[s] +HitWidth:float[s] +SweepHitSteps:int[s] +ShowHitboxDebug:bool[s] +HitSoundVolume:float[s] +SpinDamageMultiplier:float[s] +SpinHitsPerTurn:float[s] +SpinKnockbackMultiplier:float[s] +TrailSamplesPerTick:int[s] +TrailLifeTicks:int[s] +TrailPixel:float[s] +TrailOpacity:float[s] +TrailInnerFade:float[s] +TrailOuter:float[s] +TrailInner:float[s] +TrailExpandTicks:int[s] +TrailRails:int[s] +SpinGhosts:int[s] +SpinGhostSpacing:float[s] +SpinGhostOpacity:float[s] +DustChance:float[s] +Light:float[s] +RemoteLingerTicks:int[s]

### Content/Weapons/Melee/PreHardmode/Broadsword/FalconBlade/
**FalconBladeFx.cs** uses: CameraShake, FalconBladeTuning, MetalSparks, OreSwordFx, TileSound
  static class FalconBladeFx
    +PlaySwing(Vector2)[s] +Throw(Vector2,Vector2)[s] +Fly(Vector2,Vector2)[s] +Whoosh(Vector2)[s] +Hit(Vector2,Vector2)[s] +Stick(Vector2,Vector2)[s] +Rattle(Vector2,float)[s] +Fade(Vector2)[s] +Shatter(Vector2,Vector2)[s]
**FalconBladeGlobalItem.cs** uses: ReworkToggle
  class FalconBladeGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov]
**FalconBladePlayer.cs** uses: FalconBladeSwingProjectile, ReworkToggle
  class FalconBladePlayer : ModPlayer
    +PostUpdate()[ov]
**FalconBladeSwingProjectile.cs** uses: ChargedBladeProjectile, ChargedBladeTrailStyle, FalconBladeFx, FalconBladeThrownProjectile, FalconBladeTune, FalconBladeTuning, IChargedBladeTuning
  class FalconBladeSwingProjectile : ChargedBladeProjectile
    +Texture:string[ov] #Tune:IChargedBladeTuning[ov] #ItemType:int[ov] #SpriteAsset:Asset<Texture2D>[ov] +OnSpawn(IEntitySource)[ov] +AI()[ov] #BladeGrow:float[ov] #BladeHidden:bool[ov] +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] +CanCutTiles()[ov] #OnOwnerSwingBegan()[ov] #OnSwingBegan()[ov] #OwnerCharge(Player)[ov] #AddOwnerCharge(Player,float)[ov] #DrawsTrail:bool[ov] #CreateTrailStyle()[ov] #StabAvailable(Player)[ov] #OnStabImpacted(Player)[ov] #FxPlaySwing(Vector2,float)[ov] #FxSwingDust(Vector2,Vector2,float)[ov] #FxChargeHit(Vector2)[ov] #FxCharged(Vector2,Vector2)[ov] #FxPlayStabWindup(Vector2)[ov] #FxStabImpact(Vector2)[ov] #FxSparkle(Vector2,Vector2)[ov] #SwingLight(float)[ov] #FxHitSpark(Vector2,float)[ov]
**FalconBladeThrownProjectile.cs** uses: Contact, DetachedTrails, FalconBladeFx, FalconBladeThrownTrailStyle, FalconBladeTuning, SegmentHit, SweepTrail
  class FalconBladeThrownProjectile : ModProjectile
    +Straight:int[c] +Falling:int[c] +Stuck:int[c] +Latched:int[c] +Texture:string[ov] +AI()[ov] +TileCollideStyle(ref int,ref int,ref bool,ref Vector2)[ov] +OnTileCollide(Vector2)[ov] +ShouldUpdatePosition()[ov] +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +CanDamage()[ov] +CanHitNPC(NPC)[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +DrawBehind(int,List<int>,List<int>,List<int>,List<int>,List<int>)[ov] +PreDraw(ref Color)[ov] +DrawDebugLine(Vector2,Vector2,float)[s]
**FalconBladeThrownTrailStyle.cs** uses: FalconBladeTuning, SweepTrailStyle
  class FalconBladeThrownTrailStyle : SweepTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +GetColor(float,float)[ov]
**FalconBladeTune.cs** uses: FalconBladeTuning, IChargedBladeTuning, WoodenSwordTuning
  class FalconBladeTune : IChargedBladeTuning
    +BladeLength:float +ReadyArmDeg:float +ReadyTiltDeg:float +SwingLowDeg:float +SwingHighDeg:float +TiltLowDeg:float +TiltHighDeg:float +ChainAnticipateTicks:int +AnticipateTicks:int +ChainAnticipateDeg:float +AnticipateDeg:float +SwingTicks:int +RecoverTicks:int +SwingEasePower:float +OvershootDeg:float +AnticipateTiltDeg:float +SwordScale:float +ChargedAt:float +ChargeSyncStep:float +ChargeShowEase:float +OutlineFade:float +IdleBobTicks:int +IdleBobDeg:float +IdleEase:float +StabBlendOut:float +SparkleChance:float +FlashTicks:int +StabBufferTicks:int +StabTurnTicks:int +StabAimTicks:int +StabPlungeTicks:int +StabArmDeg:float +StabChestOffsetY:float +StabAimDistance:float +StabDepth:float +StabShake:float +StabHoldTicks:int +StabHitShake:float +MaxSpeedScale:float +SpeedCurvePower:float +AttackSpeedInfluence:float +MinSpeed:float +MaxSpeed:float +TrailSamplesPerTick:int +TrailLagTicks:float +TrailOuter:float +TrailInnerLow:float +TrailInnerHigh:float +TrailExpandBy:float +SweepHitSteps:int +HitLengthScale:float +HitWidth:float +DamageMultiplier:float +KnockbackMultiplier:float +HitShake:float +ChargePerHit:float +GripOffset:float +GlowMaxAlpha:float +OutlineColor:Color +GlowScale:float +OutlinePulseTicks:int +OutlineMin:float +OutlineMax:float +OutlineWidth:float +OutlineCoreColor:Color +CoreColor:Color +ShowBladeDebug:bool
**FalconBladeTuning.cs**
  static class FalconBladeTuning
    +ThrownDamageMultiplier:float[s] +ThrownKnockbackMultiplier:float[s] +ThrownHitLength:float[s] +ThrownHitWidth:float[s] +ThrownHitOffset:float[s] +ThrownTileSize:int[s] +ThrownSweepSteps:int[s] +ShowHitboxDebug:bool[s] +ReadyArmDeg:float[s] +ReadyTiltDeg:float[s] +SwingLowDeg:float[s] +SwingHighDeg:float[s] +TiltLowDeg:float[s] +TiltHighDeg:float[s] +ChainAnticipateTicks:int[s] +AnticipateTicks:int[s] +ChainAnticipateDeg:float[s] +AnticipateDeg:float[s] +SwingTicks:int[s] +RecoverTicks:int[s] +SwingEasePower:float[s] +OvershootDeg:float[s] +AnticipateTiltDeg:float[s] +SwordScale:float[s] +GripOffset:float[s] +BladeLengthFactor:float[s] +BladeLengthFallback:float[s] +AttackSpeedInfluence:float[s] +MinSpeed:float[s] +MaxSpeed:float[s] +SparkColor:Color[s] +SwingLight:float[s] +GrowDelayTicks:int[s] +GrowTicks:int[s] +ReleaseProgress:float[s] +ThrowSpeed:float[s] +StraightTicks:int[s] +Gravity:float[s] +MaxFallSpeed:float[s] +TumbleDegPerTick:float[s] +TumbleEaseTicks:int[s] +LifeTicks:int[s] +ThrownScale:float[s] +ThrownLight:float[s] +ReleaseFlashTicks:int[s] +ReleaseFlashGrow:float[s] +ReleaseDustCount:int[s] +FlyDustChance:float[s] +ShatterDustCount:int[s] +ShatterSparkCount:int[s] +ShatterShake:float[s] +ThrownHitShake:float[s] +BounceSpeed:float[s] +BounceLift:float[s] +BounceSpreadDeg:float[s] +LooseBackSpeed:float[s] +LooseLift:float[s] +SinkPx:float[s] +MinStickAngleDeg:float[s] +VibrateTicks:int[s] +VibrateDeg:float[s] +VibrateSpeed:float[s] +VibrateJitterPx:float[s] +StuckHoldTicks:int[s] +FadeTicks:int[s] +FadeDustChance:float[s] +StickSparkCount:int[s] +StickShake:float[s] +ThrownTrailLifeTicks:int[s] +ThrownTrailRails:int[s] +ThrownTrailOpacity:float[s] +ThrownTrailPixelSize:float[s] +ThrownTrailWidth:float[s] +ThrownTrailAlong:float[s] +ThrownTrailBladeLength:float[s] +ThrownTrailSamplesPerTick:int[s] +ThrownTrailCoreColor:Color[s] +ThrownTrailMidColor:Color[s] +ThrownTrailHaloColor:Color[s]

### Content/Weapons/Melee/PreHardmode/Broadsword/Flymeal/
**FlymealBladeProjectile.cs** uses: CameraShake, ChargedBladePose, ChargedBladeProjectile, ChargedBladeTrailStyle, FlymealBladeTune, FlymealFx, FlymealStink, FlymealSweepTrailStyle, FlymealTuning, IChargedBladeTuning, WoodenSwordFx
  class FlymealBladeProjectile : ChargedBladeProjectile
    +Texture:string[ov] #Tune:IChargedBladeTuning[ov] #ItemType:int[ov] #SpriteAsset:Asset<Texture2D>[ov] #GripSideOffset:float[ov] +OnSpawn(IEntitySource)[ov] #OwnerCharge(Player)[ov] #AddOwnerCharge(Player,float)[ov] #DrawsTrail:bool[ov] #CreateTrailStyle()[ov] #StabAvailable(Player)[ov] #OnStabImpacted(Player)[ov] #FxPlaySwing(Vector2,float)[ov] #FxSwingDust(Vector2,Vector2,float)[ov] #FxChargeHit(Vector2)[ov] #FxCharged(Vector2,Vector2)[ov] #FxPlayStabWindup(Vector2)[ov] #FxStabImpact(Vector2)[ov] #FxSparkle(Vector2,Vector2)[ov] #SwingLight(float)[ov] #FxHitSpark(Vector2,float)[ov] #TickVisuals(ChargedBladePose)[ov] #OnOwnerHit(NPC,HitInfo,bool)[ov] #OnOwnerSwingBegan()[ov] #OnOwnerDamagingTick()[ov]
**FlymealBladeTune.cs** uses: FlymealTuning, IChargedBladeTuning, WoodenSwordBladeTune
  class FlymealBladeTune : IChargedBladeTuning
    +BladeLength:float +ReadyArmDeg:float +ReadyTiltDeg:float +SwingLowDeg:float +SwingHighDeg:float +TiltLowDeg:float +TiltHighDeg:float +ChainAnticipateTicks:int +AnticipateTicks:int +ChainAnticipateDeg:float +AnticipateDeg:float +SwingTicks:int +RecoverTicks:int +SwingEasePower:float +OvershootDeg:float +AnticipateTiltDeg:float +SwordScale:float +ChargedAt:float +ChargeSyncStep:float +ChargeShowEase:float +OutlineFade:float +IdleBobTicks:int +IdleBobDeg:float +IdleEase:float +StabBlendOut:float +SparkleChance:float +FlashTicks:int +StabBufferTicks:int +StabTurnTicks:int +StabAimTicks:int +StabPlungeTicks:int +StabArmDeg:float +StabChestOffsetY:float +StabAimDistance:float +StabDepth:float +StabShake:float +StabHoldTicks:int +StabHitShake:float +MaxSpeedScale:float +SpeedCurvePower:float +AttackSpeedInfluence:float +MinSpeed:float +MaxSpeed:float +TrailSamplesPerTick:int +TrailLagTicks:float +TrailOuter:float +TrailInnerLow:float +TrailInnerHigh:float +TrailExpandBy:float +SweepHitSteps:int +HitLengthScale:float +HitWidth:float +DamageMultiplier:float +KnockbackMultiplier:float +HitShake:float +ChargePerHit:float +GripOffset:float +GlowMaxAlpha:float +OutlineColor:Color +GlowScale:float +OutlinePulseTicks:int +OutlineMin:float +OutlineMax:float +OutlineWidth:float +OutlineCoreColor:Color +CoreColor:Color +ShowBladeDebug:bool
**FlymealCloudGore.cs** uses: CloudGore, FlymealTuning
  abstract class FlymealCloudGore : CloudGore
    #Drag:float[ov] #Rise:float[ov] #SpinMax:float[ov] #GrowPerTick:float[ov] #FadePerTick:int[ov] #LightInfluence:float[ov] #Tint:Color[ov]
  class FlymealCloudGore1 : FlymealCloudGore
    #Variant:int[ov]
  class FlymealCloudGore2 : FlymealCloudGore
    #Variant:int[ov]
  class FlymealCloudGore3 : FlymealCloudGore
    #Variant:int[ov]
**FlymealCloudProjectile.cs** uses: FlymealFx, FlymealStink, FlymealTuning
  class FlymealCloudProjectile : ModProjectile
    +Texture:string[ov] +AI()[ov] +PreDraw(ref Color)[ov]
**FlymealFx.cs** uses: FlymealCloudGore1, FlymealCloudGore2, FlymealCloudGore3, FlymealTuning, Spark
  static class FlymealFx
    +PlaySwing(Vector2,bool)[s] +PlayHit(Vector2)[s] +EdgeStink(Vector2,Vector2,bool)[s] +BugSpawn(Vector2)[s] +Sting(Vector2)[s] +BugLeave(Vector2)[s] +BugFume(Vector2)[s] +CloudPop(Vector2)[s] +CloudTick(Vector2,float,float)[s] +SlashDust(Vector2)[s] +HitSpark(Vector2)[s]
**FlymealGlobalItem.cs** uses: ReworkToggle
  class FlymealGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov]
**FlymealPlayer.cs** uses: FlymealBladeProjectile, FlymealCloudProjectile, FlymealStinkbugProjectile, FlymealTuning, ReworkToggle
  class FlymealPlayer : ModPlayer
    +OnRespawn()[ov] +Track(NPC,int) +IsStinky(int,int) +StingDamage(int,int) +FindCloserStinky(Vector2,int,float,out int,out int) +PostUpdate()[ov]
    class StinkTarget
      +Index:int +Type:int +LastCenter:Vector2 +Age:int +Damage:int +SeenStinky:bool +Grace:int
**FlymealStink.cs** uses: FlymealPlayer, FlymealTuning
  static class FlymealStink
    +Add(NPC,int,Player,int)[s]
**FlymealStinkbugProjectile.cs** uses: FlymealFx, FlymealPlayer, FlymealTuning
  class FlymealStinkbugProjectile : ModProjectile
    +Texture:string[ov] +ShouldUpdatePosition()[ov] +AI()[ov] +PreDraw(ref Color)[ov]
**FlymealSweepTrailStyle.cs** uses: ChargedBladeTrailStyle, FlymealTuning, SweepFade
  class FlymealSweepTrailStyle : ChargedBladeTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +Fade:SweepFade[ov] +TailLifeScale:float[ov] +GetColor(float,float)[ov]
**FlymealTuning.cs**
  static class FlymealTuning
    +GripOffset:float[s] +GripSideOffset:float[s] +StinkAddTicks:int[s] +StinkCapTicks:int[s] +StingDamageFraction:float[s] +StinkbugNpcId:int[s] +BugFirstTicks:int[s] +BugEveryTicks:int[s] +BugMaxPerEnemy:int[s] +BugMaxPerPlayer:int[s] +StinkGraceTicks:int[s] +StingMinTicks:int[s] +StingMaxTicks:int[s] +BugSize:int[s] +ShowBugDebug:bool[s] +BugHoverHeight:float[s] +BugRadiusScale:float[s] +BugRadiusMinX:float[s] +BugRadiusMaxX:float[s] +BugRadiusY:float[s] +BugFlutterSpeed:float[s] +BugLerp:float[s] +BugReturnLerp:float[s] +BugReturnSpeed:float[s] +BugReturnTicks:int[s] +BugSwitchCheckTicks:int[s] +BugSwitchMargin:float[s] +BugMaxSpeed:float[s] +BugBuzzJitter:float[s] +BugSnapDistance:float[s] +BugSpawnHeight:float[s] +BugScale:float[s] +BugFadeInTicks:int[s] +BugFlapTicks:int[s] +BugFrames:int[s] +BugFlyFrameStart:int[s] +BugSpriteFacesRight:bool[s] +BugLeaveTicks:int[s] +BugLeaveRise:float[s] +BugLeaveDrift:float[s] +StingDiveLerp:float[s] +StingDiveMinSpeed:float[s] +StingDiveSpeed:float[s] +StingContactDistance:float[s] +StingDiveMaxTicks:int[s] +BugFumeOneIn:int[s] +EdgeStinkChance:float[s] +EdgeStinkStrikeBoost:float[s] +EdgeStinkFrom:float[s] +EdgeStinkSpread:float[s] +EdgeStinkRiseMin:float[s] +EdgeStinkRiseMax:float[s] +EdgeStinkScaleMin:float[s] +EdgeStinkScaleMax:float[s] +CloudStinkTicks:int[s] +CloudRadiusPx:float[s] +CloudApplyTicks:int[s] +CloudTicks:int[s] +CloudAffectsTownNpcs:bool[s] +CloudRingCount:int[s] +CloudGoreCount:int[s] +CloudGoreSpawnRadius:float[s] +CloudGoreSpeed:float[s] +CloudGoreUpward:float[s] +CloudGoreScaleMin:float[s] +CloudGoreScaleMax:float[s] +CloudGoreGrowPerTick:float[s] +CloudGoreSpinMax:float[s] +CloudGoreDrag:float[s] +CloudGoreRise:float[s] +CloudGoreStartAlpha:int[s] +CloudGoreFadePerTick:int[s] +CloudGoreLightInfluence:float[s] +CloudGoreColor:Color[s] +TownDamageMultiplier:float[s] +NurseDamageMultiplier:float[s] +TrailSamplesPerTick:int[s] +TrailLagTicks:float[s] +TrailOuter:float[s] +TrailInnerLow:float[s] +TrailInnerHigh:float[s] +TrailExpandBy:float[s] +PixelSize:float[s] +TrailLifeTicks:int[s] +TailLifeScale:float[s] +TrailRails:int[s] +TrailOpacity:float[s] +CoreColor:Color[s] +MidColor:Color[s] +DeepColor:Color[s] +SmokeColor:Color[s] +SwingLight:float[s] +HitShake:float[s]

### Content/Weapons/Melee/PreHardmode/Broadsword/IceBlade/
**IceBladeFx.cs** uses: IceFx
  static class IceBladeFx
    +PlayClick(Vector2,int)[s] +PlayFreezeClick(Vector2)[s] +PlayFreeze(Vector2)[s] +PlayTapSwing(Vector2)[s] +PlaySlash(Vector2,int)[s] +PlayWaveShatter(Vector2)[s] +ClickBurst(Vector2,int)[s] +FreezeClickBurst(Vector2)[s] +ChargeGather(Vector2,int)[s] +BladeSparkle(Vector2,Vector2,int)[s] +FrostOnHand(Vector2,float)[s] +FreezeShatter(Vector2)[s] +SlashDust(Vector2,Vector2,int)[s] +WaveBorn(Vector2,Vector2,int)[s] +WaveFog(Vector2,Vector2,float)[s] +WaveSpark(Vector2,Vector2,float)[s]
**IceBladeGlobalItem.cs** uses: IceBladeSwingProjectile, ReworkToggle
  class IceBladeGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +OnHitNPC(Item,Player,NPC,HitInfo,int)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**IceBladeIdleProjectile.cs** uses: HeldIdleSwordProjectile, IceBladeSwingProjectile, IceBladeTuning
  class IceBladeIdleProjectile : HeldIdleSwordProjectile
    +Holds(int)[ov] #SwingType:int[ov] #ReadyArmDeg:float[ov] #ReadyTiltDeg:float[ov] #SwordScale:float[ov] #ReturnDelayTicks:int[ov] #IdleEase:float[ov] #SwingOwnsSword(Projectile)[ov] #DrawBlade(Texture2D,Vector2,float,Vector2,float,SpriteEffects,Color)[ov]
**IceBladeSwingProjectile.cs** uses: DetachedTrails, HeldSwordPose, IceBladeFx, IceBladeTrailStyle, IceBladeTuning, IceBladeWaveProjectile, IceFx, PixelFan, SweepTrail
  class IceBladeSwingProjectile : ModProjectile
    +Texture:string[ov] +HoldsSword:bool +AI()[ov] +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
    enum Phase
      {Charge, Slash, Tap, Frozen}
**IceBladeTrail.cs** uses: IceBladeTuning, SweepFade, SweepTrailStyle
  class IceBladeTrailStyle : SweepTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +Fade:SweepFade[ov] +GetColor(float,float)[ov]
**IceBladeTuning.cs**
  static class IceBladeTuning
    +Click1Ticks:int[s] +Click2Ticks:int[s] +Click3Ticks:int[s] +FreezeClickTicks:int[s] +ReleaseGraceTicks:int[s] +ClickTicks(int)[s] +FreezeDebuffTicks:int[s] +FrozenAnimTicks:int[s] +ArmStartDeg:float[s] +ArmEndDeg:float[s] +LiftTicks:int[s] +BladeTiltDeg:float[s] +BladeLength:float[s] +SwordScale:float[s] +ShakeStartTicks:int[s] +ShakeDeg:float[s] +ClickFlashTicks:int[s] +TapWindupTicks:int[s] +TapSwingTicks:int[s] +TapRecoverTicks:int[s] +TapStartDeg:float[s] +TapEndDeg:float[s] +SlashWaveTick:int[s] +TrailLifeTicks:int[s] +WaveSpawnFraction:float[s] +TrailOpacity(int)[s] +TrailInnerFraction(int)[s] +TrailExpandBy:float[s] +TrailRails:int[s] +TrailOuter:float[s] +TrailLagTicks:float[s] +WaveDamageMultiplier(int)[s] +WaveKnockbackMultiplier(int)[s] +WaveSpeed(int)[s] +WaveLifeTicks(int)[s] +WaveRadius(int)[s] +WaveThickness(int)[s] +WaveArcHalfDeg:float[s] +WaveDrag:float[s] +WaveGrowth:float[s] +PixelSize:float[s] +AfterimageCount:int[s] +HaloColor:Color[s] +MidColor:Color[s] +CoreColor:Color[s]
**IceBladeWaveProjectile.cs** uses: Afterimage, AfterimageTrail, CrescentPainter, DetachedTrails, IceBladeFx, IceBladeTuning, IceFx
  class IceBladeWaveProjectile : ModProjectile
    +Texture:string[ov] +Colliding(Rectangle,Rectangle)[ov] +AI()[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PostAI()[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]

### Content/Weapons/Melee/PreHardmode/Broadsword/Katana/
**KatanaBladeProjectile.cs** uses: AfterimageTrail, CameraShake, DashSettings, DetachedTrails, HeldAim, HeldSwordPose, KatanaFx, KatanaPlayer, KatanaSlashProjectile, KatanaStanceProjectile, KatanaTuning, PixelLine, PlayerDash
  class KatanaBladeProjectile : ModProjectile
    +Texture:string[ov] +Throw(Player,IEntitySource)[s] +AI()[ov] +CanDamage()[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**KatanaFx.cs** uses: KatanaTuning, Spark
  static class KatanaFx
    +Click(Vector2,Vector2)[s] +PlaySwing(Vector2,bool)[s] +SwingDust(Vector2,Vector2)[s] +Throw(Vector2,Vector2)[s] +FlightDust(Vector2,Vector2)[s] +Embed(Vector2,Vector2)[s] +DashStart(Vector2,Vector2)[s] +DashTrail(Vector2,Vector2)[s] +Ready(Vector2,Vector2)[s] +ReadySparkle(Vector2)[s] +Unstick(Vector2,Vector2)[s] +Drop(Vector2,Vector2)[s] +DropLand(Vector2,float)[s] +HitMark(Vector2,float)[s] +HitSpark(Vector2)[s]
**KatanaGlobalItem.cs** uses: DashPhase, DashPlayer, HeldAim, KatanaBladeProjectile, KatanaPlayer, KatanaStanceProjectile, KatanaSwingProjectile, KatanaTuning, Phase, ReworkToggle
  class KatanaGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +StartSwing(Player,IEntitySource,int,float)[s] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**KatanaHitStopNPC.cs** uses: KatanaTuning
  class KatanaHitStopNPC : GlobalNPC
    +InstancePerEntity:bool[ov] +Apply(NPC,int)[s] +PreAI(NPC)[ov] +DrawEffects(NPC,ref Color)[ov]
**KatanaPlayer.cs** uses: KatanaBladeProjectile, KatanaStanceProjectile, KatanaSwingProjectile, KatanaTuning, ReworkToggle
  class KatanaPlayer : ModPlayer
    +CooldownTicks:int +ThrewThisPress:bool +Ready:bool +Find(int,int)[s] +BladeFlying(int)[s] +KillReleasedBlades(int)[s] +PostUpdate()[ov]
**KatanaSlashProjectile.cs** uses: AfterimageTrail, CameraShake, HitMarkSet, KatanaFx, KatanaHitStopNPC, KatanaTuning, PixelLine
  class KatanaSlashProjectile : ModProjectile
    +Texture:string[ov] +AI()[ov] +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PreDraw(ref Color)[ov]
**KatanaStanceProjectile.cs** uses: CameraShake, HeldSwordPose, KatanaFx, KatanaPlayer, KatanaTuning, PixelOutline
  class KatanaStanceProjectile : ModProjectile
    +Texture:string[ov] +ReadyToThrow:bool +ArmLocal:float +TiltRad:float +Spawn(IEntitySource,Player,float,float,int)[s] +AI()[ov] +CanDamage()[ov] +PreDraw(ref Color)[ov]
**KatanaSwingProjectile.cs** uses: CameraShake, DetachedTrails, HeldSwordPose, KatanaFx, KatanaPlayer, KatanaStanceProjectile, KatanaSweepTrailStyle, KatanaTuning, PixelFan, SweepTrail
  class KatanaSwingProjectile : ModProjectile
    +Texture:string[ov] +AI()[ov] +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**KatanaTrail.cs** uses: KatanaTuning, SweepFade, SweepTrailStyle
  class KatanaSweepTrailStyle : SweepTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +Fade:SweepFade[ov] +TailLifeScale:float[ov] +GetColor(float,float)[ov]
**KatanaTuning.cs** uses: HitMarkStyle
  static class KatanaTuning
    +BladeLength:float[s] +SwordScale:float[s] +GripOffset:float[s] +ReadyArmDeg:float[s] +ReadyTiltDeg:float[s] +SheathArmDeg:float[s] +SheathTiltDeg:float[s] +SheathEaseTicks:int[s] +ClickKickDeg:float[s] +ClickFlashTicks:int[s] +ClickDustCount:int[s] +ClickShake:float[s] +AnticipateTicks:int[s] +AnticipateDeg:float[s] +AnticipateTiltDeg:float[s] +SwingTicks:int[s] +SwingEasePower:float[s] +OvershootDeg:float[s] +RecoverTicks:int[s] +SweepHitSteps:int[s] +SwingHitWidth:float[s] +SwingHighDeg:float[s] +SwingLowDeg:float[s] +TiltHighDeg:float[s] +TiltLowDeg:float[s] +HitShake:float[s] +FlashTicks:int[s] +TrailLifeTicks:int[s] +TailLifeScale:float[s] +TrailRails:int[s] +TrailExpandBy:float[s] +TrailOuter:float[s] +TrailInner:float[s] +TrailOpacity:float[s] +TrailSamplesPerTick:int[s] +TrailLagTicks:float[s] +TrailLengthScale:float[s] +ShowBladeDebug:bool[s] +MaxRangeTiles:float[s] +MaxChargeTicks:int[s] +MinRangePixels:float[s] +ReachEasePower:float[s] +StepPixels:float[s] +SinkDepth:float[s] +EmbedShake:float[s] +EmbedShakeDecay:float[s] +EmbedCameraShake:float[s] +VanishTicks:int[s] +CooldownTicks:int[s] +DashSpeed:float[s] +MinDashPixels:float[s] +DashGraze:float[s] +ImmuneTailTicks:int[s] +DashArrivePixels:float[s] +DashStuckTicks:int[s] +DashImpulseKeep:float[s] +VanillaShadow:bool[s] +DashShadowTicks:int[s] +SlashDamageMultiplier:float[s] +SlashWidth:float[s] +SlashHitTicks:int[s] +TrailFollowTicks:int[s] +SlashLingerTicks:int[s] +SlashLineWidth:float[s] +SlashShake:float[s] +SlashHitShake:float[s] +ReadyOutlineWidth:float[s] +ReadyPulseTicks:int[s] +ReadyOutlineMin:float[s] +ReadyOutlineMax:float[s] +ReadyFade:float[s] +ReadyGlowScale:float[s] +ReadyFlashTicks:int[s] +ReadySparkleChance:float[s] +ReadyOutlineColor:Color[s] +ReadyCoreColor:Color[s] +AfterimageSpacing:float[s] +PlayerAfterimageTicks:int[s] +AfterimageShadow:float[s] +HitStopTicks:int[s] +HitStopFlash:float[s] +HitMarkTicks:int[s] +HitMarkCount:int[s] +HitMarkLength:float[s] +HitMarkWidth:float[s] +HitMarkAngleDeg:float[s] +MaxHitMarks:int[s] +HitMarkCoverage:float[s] +HitMarkWidthGrow:float[s] +HitMarkMaxScale:float[s] +HitMarks:HitMarkStyle[s] +EmbedStayTicks:int[s] +EmbedFadeTicks:int[s] +EmbedVanishTicks:int[s] +DropGravity:float[s] +DropMaxFallSpeed:float[s] +DropKick:float[s] +DropSpin:float[s] +DropBounceKeep:float[s] +DropMaxBounces:int[s] +DropMaxTicks:int[s] +DropFadeTicks:int[s] +PixelSize:float[s] +AfterimageTicks:int[s] +CoreColor:Color[s] +GlowColor:Color[s] +EdgeColor:Color[s]

### Content/Weapons/Melee/PreHardmode/Broadsword/LightsBane/
**LightsBaneBladeProjectile.cs** uses: ChargedBladeProjectile, ChargedBladeTrailStyle, IChargedBladeTuning, LightsBaneBladeTune, LightsBaneFx, LightsBaneImbueBuff, LightsBanePlayer, LightsBaneSweepTrailStyle, LightsBaneTuning
  class LightsBaneBladeProjectile : ChargedBladeProjectile
    +Texture:string[ov] #Tune:IChargedBladeTuning[ov] #ItemType:int[ov] #OwnerCharge(Player)[ov] #AddOwnerCharge(Player,float)[ov] #CreateTrailStyle()[ov] #StabAvailable(Player)[ov] #OnStabImpacted(Player)[ov] #FxPlaySwing(Vector2,float)[ov] #FxSwingDust(Vector2,Vector2,float)[ov] #FxHitSpark(Vector2,float)[ov] #FxChargeHit(Vector2)[ov] #FxCharged(Vector2,Vector2)[ov] #FxPlayStabWindup(Vector2)[ov] #FxStabImpact(Vector2)[ov] #FxSparkle(Vector2,Vector2)[ov] #OutlineLight(float)[ov] #SwingLight(float)[ov]
**LightsBaneBladeTune.cs** uses: IChargedBladeTuning, LightsBaneTuning
  class LightsBaneBladeTune : IChargedBladeTuning
    +ReadyArmDeg:float +ReadyTiltDeg:float +BladeLength:float +SwingLowDeg:float +SwingHighDeg:float +TiltLowDeg:float +TiltHighDeg:float +ChainAnticipateTicks:int +AnticipateTicks:int +ChainAnticipateDeg:float +AnticipateDeg:float +SwingTicks:int +RecoverTicks:int +SwingEasePower:float +OvershootDeg:float +AnticipateTiltDeg:float +SwordScale:float +ChargedAt:float +ChargeSyncStep:float +ChargeShowEase:float +OutlineFade:float +IdleBobTicks:int +IdleBobDeg:float +IdleEase:float +StabBlendOut:float +SparkleChance:float +FlashTicks:int +StabBufferTicks:int +StabTurnTicks:int +StabAimTicks:int +StabPlungeTicks:int +StabArmDeg:float +StabChestOffsetY:float +StabAimDistance:float +StabDepth:float +StabShake:float +StabHoldTicks:int +StabHitShake:float +MaxSpeedScale:float +SpeedCurvePower:float +AttackSpeedInfluence:float +MinSpeed:float +MaxSpeed:float +TrailSamplesPerTick:int +TrailLagTicks:float +TrailOuter:float +TrailInnerLow:float +TrailInnerHigh:float +TrailExpandBy:float +SweepHitSteps:int +HitLengthScale:float +HitWidth:float +DamageMultiplier:float +KnockbackMultiplier:float +HitShake:float +ChargePerHit:float +GripOffset:float +GlowMaxAlpha:float +OutlineColor:Color +GlowScale:float +OutlinePulseTicks:int +OutlineMin:float +OutlineMax:float +OutlineWidth:float +OutlineCoreColor:Color +CoreColor:Color +ShowBladeDebug:bool
**LightsBaneFx.cs** uses: LightsBaneTuning
  static class LightsBaneFx
    +PlaySwing(Vector2,float)[s] +PlayHit(Vector2,float)[s] +PlayCharged(Vector2)[s] +SwingDust(Vector2,Vector2,float)[s] +HitSpark(Vector2,float)[s] +ChargeHit(Vector2)[s] +Charged(Vector2,Vector2)[s] +PlayStabWindup(Vector2)[s] +StabImpact(Vector2)[s] +ImbueTrail(Player,float)[s] +Sparkle(Vector2,Vector2)[s]
**LightsBaneGlobalItem.cs** uses: ReworkToggle
  class LightsBaneGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**LightsBaneImbueProjectile.cs** uses: AfterimageTrail, DetachedTrails, LightsBaneFx, LightsBaneImbueBuff, LightsBanePlayer, LightsBaneTuning
  class LightsBaneImbueProjectile : ModProjectile
    +Texture:string[ov] +AI()[ov] +OnKill(int)[ov] +CanDamage()[ov] +PreDraw(ref Color)[ov]
**LightsBanePlayer.cs** uses: LightsBaneBladeProjectile, LightsBaneImbueBuff, LightsBaneImbueProjectile, LightsBaneTuning, ReworkToggle
  class LightsBanePlayer : ModPlayer
    +Charge:float +ImbueTicks:int +Find(int,int)[s] +AddCharge(Player,float)[s] +ImbueLook:bool +ResetEffects()[ov] +ModifyDrawInfo(ref PlayerDrawSet)[ov] +OnRespawn()[ov] +PostUpdateRunSpeeds()[ov] +PostUpdate()[ov]
**LightsBaneTrail.cs** uses: ChargedBladeTrailStyle, LightsBaneTuning, SweepFade
  class LightsBaneSweepTrailStyle : ChargedBladeTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +Fade:SweepFade[ov] +TailLifeScale:float[ov] +GetColor(float,float)[ov]
**LightsBaneTuning.cs**
  static class LightsBaneTuning
    +BladeLength:float[s] +SwordScale:float[s] +GripOffset:float[s] +ShowBladeDebug:bool[s] +DamageMultiplier:float[s] +KnockbackMultiplier:float[s] +HitLengthScale:float[s] +HitWidth:float[s] +SweepHitSteps:int[s] +HitsToFull:int[s] +ChargePerHit:float[s] +ChargeHoldTicks:int[s] +ChargeDecayPerTick:float[s] +ChargedAt:float[s] +ChargeShowEase:float[s] +ChargeSyncStep:float[s] +MaxSpeedScale:float[s] +SpeedCurvePower:float[s] +AttackSpeedInfluence:float[s] +MinSpeed:float[s] +MaxSpeed:float[s] +AnticipateTicks:int[s] +AnticipateDeg:float[s] +ChainAnticipateTicks:int[s] +ChainAnticipateDeg:float[s] +AnticipateTiltDeg:float[s] +SwingTicks:int[s] +SwingEasePower:float[s] +OvershootDeg:float[s] +RecoverTicks:int[s] +SwingHighDeg:float[s] +SwingLowDeg:float[s] +TiltHighDeg:float[s] +TiltLowDeg:float[s] +ReadyArmDeg:float[s] +ReadyTiltDeg:float[s] +IdleBobDeg:float[s] +IdleBobTicks:int[s] +IdleEase:float[s] +PixelSize:float[s] +TrailLifeTicks:int[s] +TailLifeScale:float[s] +TrailRails:int[s] +TrailExpandBy:float[s] +TrailInnerLow:float[s] +TrailInnerHigh:float[s] +TrailOuter:float[s] +TrailLagTicks:float[s] +TrailSamplesPerTick:int[s] +TrailOpacityLow:float[s] +TrailOpacityHigh:float[s] +GlowMaxAlpha:float[s] +GlowScale:float[s] +OutlineWidth:float[s] +OutlinePulseTicks:int[s] +OutlineMin:float[s] +OutlineMax:float[s] +OutlineFade:float[s] +FlashTicks:int[s] +HitShake:float[s] +SparkleChance:float[s] +StabTurnTicks:int[s] +StabAimTicks:int[s] +StabPlungeTicks:int[s] +StabHoldTicks:int[s] +StabBufferTicks:int[s] +StabArmDeg:float[s] +StabAimDistance:float[s] +StabDepth:float[s] +StabChestOffsetY:float[s] +StabShake:float[s] +StabBlendOut:float[s] +StabHitShake:float[s] +ImbueTicks:int[s] +ImbueFadeTicks:int[s] +ImbueSpeedMultiplier:float[s] +ImbueAccelMultiplier:float[s] +ImbueDustChance:float[s] +ImbueDustMinSpeed:float[s] +ImbueFlickerCycles:int[s] +ImbueAfterimageSpacing:float[s] +ImbueAfterimageTicks:int[s] +ImbueAfterimageShadow:float[s] +ImbueBuffGraceTicks:int[s] +OutlineColor:Color[s] +OutlineCoreColor:Color[s] +CoreColor:Color[s] +PurpleColor:Color[s] +DeepColor:Color[s]

### Content/Weapons/Melee/PreHardmode/Broadsword/MandibleBlade/
**MandibleBladeFx.cs** uses: BurstRing, BurstRings, CameraShake, MandibleBladePlayer, MandibleBladeProjectile, MandibleBladeTuning, MandibleSnapRingStyle, MetalSparks
  static class MandibleBladeFx
    +Creak(Vector2,float)[s] +Sand(Vector2,Vector2)[s] +ChargeSound(Projectile)[s] +Loaded(Vector2)[s] +SnapStart(Vector2)[s] +Release(Vector2)[s] +Lock(Vector2)[s] +Bite(Vector2,Vector2)[s] +TileSnap(Vector2,Vector2)[s] +WallImpact(Vector2,Vector2,float)[s] +Push(Vector2,Vector2)[s] +Clack(Vector2,Player,Vector2)[s]
**MandibleBladeGlobalItem.cs** uses: MandibleBladePlayer, ReworkToggle
  class MandibleBladeGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov]
**MandibleBladeItemTexture.cs** uses: ReworkToggle
  class MandibleBladeItemTexture : ModSystem
    +PostSetupContent()[ov] +PostUpdateEverything()[ov] +Unload()[ov]
**MandibleBladeNet.cs** uses: IwrNet, IwrPacket, MandibleBladeFx, MandibleBladeThrowTune, MandibleRingPushTune, ThrownNPC
  static class MandibleBladeNet
    +Bite(Player,NPC,Vector2,Vector2,int)[s] +Push(Player,NPC,Vector2)[s] +ReadPush(BinaryReader,int)[s] +Read(BinaryReader,int)[s]
**MandibleBladePlayer.cs** uses: BurstRing, CarriedNPC, HeldAim, Immunity, MandibleBladeNet, MandibleBladeProjectile, MandibleBladeTuning, PlayerPull, ReworkToggle, SegmentHit, ThrownNPC
  class MandibleBladePlayer : ModPlayer
    +Clicked:bool +PostUpdate()[ov] +BeginSnap() +Rings:IReadOnlyList<BurstRing> +TrackRing(BurstRing) +OnEnterWorld()[ov] +RingLine(BurstRing,Vector2,out Vector2,out Vector2)[s] +Bitten(Vector2) +Kick(Vector2) +UpdateDead()[ov]
**MandibleBladeProjectile.cs** uses: BurstRing, Contact, HeldAim, HeldSwordPose, IBehindHandDrawer, MandibleBladeFx, MandibleBladeNet, MandibleBladePlayer, MandibleBladeTuning, PixelLine, ReworkToggle, SegmentHit, SpriteSilhouette
  class MandibleBladeProjectile : ModProjectile, IBehindHandDrawer
    +Charging:int[c] +Loaded:int[c] +Snapping:int[c] +Shut:int[c] +Idle:int[c] +Closing:int[c] +Tune:MandibleBladeTuning[s] +Texture:string[ov] +State:int +Aim:float +OpenAngle:float +OpenFraction:float +ShouldUpdatePosition()[ov] +CanDamage()[ov] +CanCutTiles()[ov] +Jaws(Player,float,float,out Vector2,out Vector2,out Vector2) +Wedge(Player,float,float,float,Vector2,out Vector2,out Vector2,out Vector2) +AI()[ov] +PreDraw(ref Color)[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +AddBehindHandDrawData(ref PlayerDrawSet)
**MandibleBladeThrowTune.cs** uses: IThrownNpcTuning, MandibleBladeFx, MandibleBladeProjectile, MandibleBladeTuning
  class MandibleBladeThrowTune : IThrownNpcTuning
    +AiOffTicks:int +Gravity:float +MaxFall:float +ImpactReferenceSpeed:float +ImpactMinSpeed:float +ImpactCooldownTicks:int +ImpactDamageMultiplier:float +ImpactMaxMultiplier:float +ImpactShake:float +CollisionMinSpeed:float +CollisionPadding:float +CollisionVictimDamageMultiplier:float +CollisionThrownDamageMultiplier:float +CollisionKnockback:float +ImpactFx(Vector2,Vector2,float)
**MandibleBladeTuning.cs**
  class MandibleBladeTuning
    +ChargeTicks:int +SnapTicks:int +ShutTicks:int +OpenAngleDeg:float +TrembleStart:float +TrembleDeg:float +LoadedJitterDeg:float +ShutBounceDeg:float +ShutBounceTicks:int +GripPoint:Vector2 +HingePoint:Vector2 +ArtAngleDeg:float +DrawScale:float +HandleOnTop:bool +JawLength:float +ChargeSoundVolume:float +ChargeSoundFadeTicks:int +ChargeSoundFullFadeTicks:int +CreakEveryTicksStart:int +CreakEveryTicksEnd:int +SandEveryTicks:int +DamageMultiplier:float +FlingSpeed:float +FlingLift:float +FlingResistFloor:float +RecoilSpeed:float +TileLaunchSpeed:float +TileLaunchLift:float +SnapImmuneTicks:int +ClackShake:float +BiteShake:float +ThrowAiOffTicks:int +ThrowGravity:float +ThrowMaxFall:float +ImpactReferenceSpeed:float +ImpactMinSpeed:float +ImpactCooldownTicks:int +ImpactDamageMultiplier:float +ImpactMaxMultiplier:float +ImpactShake:float +CollisionMinSpeed:float +CollisionPadding:float +CollisionVictimDamageMultiplier:float +CollisionThrownDamageMultiplier:float +CollisionKnockback:float +BiteLengthPx:float +BiteExtraDeg:float +BiteEdgeThicknessPx:float +BitePaddingPx:float +BiteOffsetPx:Vector2 +TileProbeStartPx:float +TileProbeLengthPx:float +TileProbeStepPx:float +PressBufferTicks:int +CloseBackTicks:int +IdleEase:float +SandCount:int +SandSpreadDeg:float +SandMinSpeed:float +SandMaxSpeed:float +RingCount:int +RingGapPx:float +RingSizeStep:float +RingLife:int +RingSpeed:float +RingDrag:float +RingStartSize:float +RingEndSize:float +RingStretch:Vector2 +RingHitThicknessPx:float +RingHitLifeFraction:float +RingPushSpeed:float +RingPushLift:float +RingPushAiOffTicks:int +AimEase:float +AimMaxTurnDeg:float +FlashTicks:int +FlashColor:Color +FlashStrength:float +ShowHitboxDebug:bool
**MandibleRingPushTune.cs** uses: IThrownNpcTuning, MandibleBladeProjectile, MandibleBladeTuning
  class MandibleRingPushTune : IThrownNpcTuning
    +AiOffTicks:int +Gravity:float +MaxFall:float +ImpactReferenceSpeed:float +ImpactMinSpeed:float +ImpactCooldownTicks:int +ImpactDamageMultiplier:float +ImpactMaxMultiplier:float +ImpactShake:float +CollisionMinSpeed:float +CollisionPadding:float +CollisionVictimDamageMultiplier:float +CollisionThrownDamageMultiplier:float +CollisionKnockback:float +ImpactFx(Vector2,Vector2,float)
**MandibleSnapRingStyle.cs** uses: BurstRingStyle, MandibleBladeProjectile, MandibleBladeTuning
  class MandibleSnapRingStyle : BurstRingStyle
    +LifeTicks:int[ov] +Speed:float[ov] +Drag:float[ov] +StartSize:float[ov] +EndSize:float[ov] +Stretch:Vector2[ov]

### Content/Weapons/Melee/PreHardmode/Broadsword/Muramasa/
**MuramasaDrawState.cs** uses: MuramasaFx, MuramasaTuning, PixelLine
  class MuramasaDrawState
    +Finished:bool +PathLength:float +Strokes:IList<Vector2> +Begin(Player) +Tick(Player,bool) +Draw()
**MuramasaFx.cs** uses: MuramasaGreen, MuramasaTuning, Spark
  static class MuramasaFx
    +PlayScrape(Vector2)[s] +PlayClick(Vector2)[s] +PlaySwing(Vector2,bool)[s] +Click(Vector2,Vector2,bool)[s] +BladeSparkle(Vector2,Vector2)[s] +DrawStart(Vector2)[s] +DrawDust(Vector2)[s] +DrawEnd(IList<Vector2>)[s] +PlaySlash(Vector2,int)[s] +SlashStart(Vector2,Vector2)[s] +SlashSweepDust(Vector2,Vector2)[s] +SlashEnd(Vector2,Vector2)[s] +IaidoDraw(Vector2,Vector2)[s] +SlashDust(Vector2,Vector2)[s] +HitSpark(Vector2)[s] +HitMark(Vector2,float)[s]
**MuramasaGlobalItem.cs** uses: HeldAim, MuramasaGreen, MuramasaIaidoProjectile, MuramasaPlayer, MuramasaStanceProjectile, MuramasaSwingProjectile, MuramasaTuning, ReworkToggle
  class MuramasaGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +StartSwing(Player,IEntitySource,int,float)[s] +ModifyTooltips(Item,List<TooltipLine>)[ov] +Unload()[ov] +PreDrawInInventory(Item,SpriteBatch,Vector2,Rectangle,Color,Color,Vector2,float)[ov] +PreDrawInWorld(Item,SpriteBatch,Color,Color,ref float,ref float,int)[ov]
**MuramasaGreen.cs** uses: EasterEgg
  static class MuramasaGreen
    +Active:bool[s] +Texture()[s] +Sprite(Texture2D)[s] +Unload()[s]
**MuramasaIaidoProjectile.cs** uses: CameraShake, HeldSwordPose, MuramasaFx, MuramasaGreen, MuramasaPlayer, MuramasaSlashProjectile, MuramasaStanceProjectile, MuramasaTuning
  class MuramasaIaidoProjectile : ModProjectile
    +Texture:string[ov] +Launch(Player,IList<Vector2>)[s] +AI()[ov] +CanDamage()[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**MuramasaPlayer.cs** uses: MuramasaIaidoProjectile, MuramasaStanceProjectile, MuramasaSwingProjectile, MuramasaTuning, ReworkToggle
  class MuramasaPlayer : ModPlayer
    +Find(int,int)[s] +PostUpdate()[ov]
**MuramasaSlashProjectile.cs** uses: AfterimageTrail, CameraShake, DetachedTrails, HeldSwordPose, HitMarkSet, MuramasaFx, MuramasaGreen, MuramasaTuning, PixelLine, RemoteHitTracker
  class MuramasaSlashProjectile : ModProjectile
    +Texture:string[ov] +TravelTicks(float)[s] +AI()[ov] +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**MuramasaStanceProjectile.cs** uses: CameraShake, HeldSwordPose, MuramasaDrawState, MuramasaFx, MuramasaGlobalItem, MuramasaGreen, MuramasaIaidoProjectile, MuramasaPlayer, MuramasaSwingProjectile, MuramasaTuning, PixelOutline
  class MuramasaStanceProjectile : ModProjectile
    +Texture:string[ov] +IsDrawing:bool +ArmLocal:float +TiltRad:float +Progress:float +FullySheathed:bool +Spawn(IEntitySource,Player,float,float)[s] +AI()[ov] +CanDamage()[ov] +PreDraw(ref Color)[ov]
**MuramasaSwingProjectile.cs** uses: CameraShake, DetachedTrails, HeldSwordPose, MuramasaFx, MuramasaGreen, MuramasaStanceProjectile, MuramasaSweepTrailStyle, MuramasaTuning, PixelFan, SweepTrail
  class MuramasaSwingProjectile : ModProjectile
    +Texture:string[ov] +AI()[ov] +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**MuramasaTrail.cs** uses: MuramasaTuning, SweepFade, SweepTrailStyle
  class MuramasaSweepTrailStyle : SweepTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +Fade:SweepFade[ov] +TailLifeScale:float[ov] +GetColor(float,float)[ov]
**MuramasaTuning.cs** uses: HitMarkStyle, MuramasaGreen
  static class MuramasaTuning
    +BladeLength:float[s] +SwordScale:float[s] +GripOffset:float[s] +SheathTicks:int[s] +ReadyArmDeg:float[s] +ReadyTiltDeg:float[s] +SheathArmDeg:float[s] +SheathTiltDeg:float[s] +ScrapeAt:float[s] +ClickKickDeg:float[s] +ClickFlashTicks:int[s] +ClickDustCount:int[s] +ClickShake:float[s] +OutlineWidth:float[s] +OutlinePulseTicks:int[s] +OutlineMin:float[s] +OutlineMax:float[s] +OutlineFade:float[s] +GlowScale:float[s] +OutlineColor:Color[s] +OutlineCoreColor:Color[s] +AnticipateTicks:int[s] +AnticipateDeg:float[s] +AnticipateTiltDeg:float[s] +SwingTicks:int[s] +SwingEasePower:float[s] +OvershootDeg:float[s] +RecoverTicks:int[s] +SweepHitSteps:int[s] +SwingHighDeg:float[s] +SwingLowDeg:float[s] +TiltHighDeg:float[s] +TiltLowDeg:float[s] +HitShake:float[s] +FlashTicks:int[s] +PixelSize:float[s] +TrailLifeTicks:int[s] +TailLifeScale:float[s] +TrailRails:int[s] +TrailExpandBy:float[s] +TrailOuter:float[s] +TrailInner:float[s] +TrailOpacity:float[s] +TrailSamplesPerTick:int[s] +CoreColor:Color[s] +BlueColor:Color[s] +DeepColor:Color[s] +TintLight(Vector3)[s] +TrailLagTicks:float[s] +TrailLengthScale:float[s] +ShowBladeDebug:bool[s] +DrawWindowTicks:int[s] +DrawSampleSpacing:float[s] +DrawMinPathPixels:float[s] +DrawMaxStrokes:int[s] +DrawSimplifyTolerance:float[s] +DrawLineWidth:float[s] +DrawRingMax:float[s] +DrawRingMin:float[s] +DrawWarnFraction:float[s] +IaidoDrawTicks:int[s] +IaidoRecoverTicks:int[s] +SlashGapTicks:int[s] +SlashSpeed:float[s] +SlashMinTravelTicks:int[s] +SlashMaxTravelTicks:int[s] +SlashEasePower:float[s] +SlashDamageMultiplier:float[s] +SlashWidth:float[s] +SlashLineWidth:float[s] +SlashLingerTicks:int[s] +SlashAfterimageTicks:int[s] +SlashShake:float[s] +SlashHitShake:float[s] +SlashPitchLow:float[s] +SlashPitchHigh:float[s] +HitMarkTicks:int[s] +HitMarkCount:int[s] +HitMarkLength:float[s] +HitMarkWidth:float[s] +HitMarkAngleDeg:float[s] +MaxHitMarks:int[s] +HitMarkCoverage:float[s] +HitMarkWidthGrow:float[s] +HitMarkMaxScale:float[s] +HitMarks:HitMarkStyle[s]

### Content/Weapons/Melee/PreHardmode/Broadsword/NightsEdge/
**NightsEdgeBladeProjectile.cs** uses: ChargedBladePose, ChargedBladeProjectile, ChargedBladeTrailStyle, IChargedBladeTuning, IImpaleTuning, LightsBaneImbueBuff, NightsEdgeBladeTune, NightsEdgeBlastProjectile, NightsEdgeDropProjectile, NightsEdgeFlameState, NightsEdgeFlames, NightsEdgeFx, NightsEdgeImpaleTune, NightsEdgeMask, NightsEdgePlayer, NightsEdgeShadowArmorBuff, NightsEdgeSweepTrailStyle, NightsEdgeTuning, NightsEdgeWaveProjectile
  class NightsEdgeBladeProjectile : ChargedBladeProjectile
    +Texture:string[ov] #Tune:IChargedBladeTuning[ov] #ItemType:int[ov] #OwnerCharge(Player)[ov] #AddOwnerCharge(Player,float)[ov] #CreateTrailStyle()[ov] #StabAvailable(Player)[ov] #OnStabImpacted(Player)[ov] #ImpaleTune:IImpaleTuning[ov] #ImpaleAvailable(Player)[ov] #FxImpaleWindup(Vector2)[ov] #FxImpalePierce(Vector2,Vector2,bool)[ov] #FxImpaleBeat(Vector2,int)[ov] #FxImpaleHold(Vector2,Vector2,Vector2,float,int)[ov] #FxImpaleFinish(Vector2)[ov] #OnImpaleFinish(Player,Vector2)[ov] #ChargeSpeedScale(Player,float)[ov] #OnOwnerStrikeStart(Vector2,Vector2)[ov] #FxPlaySwing(Vector2,float)[ov] #FxSwingDust(Vector2,Vector2,float)[ov] #FxHitSpark(Vector2,float)[ov] #FxChargeHit(Vector2)[ov] #FxCharged(Vector2,Vector2)[ov] #FxPlayStabWindup(Vector2)[ov] #FxStabImpact(Vector2)[ov] #FxSparkle(Vector2,Vector2)[ov] #TickVisuals(ChargedBladePose)[ov] #DrawAfterBlade(ChargedBladePose)[ov] #OnOwnerHit(NPC,HitInfo,bool)[ov]
**NightsEdgeBladeTune.cs** uses: IChargedBladeTuning, NightsEdgeTuning
  class NightsEdgeBladeTune : IChargedBladeTuning
    +ReadyArmDeg:float +ReadyTiltDeg:float +BladeLength:float +SwingLowDeg:float +SwingHighDeg:float +TiltLowDeg:float +TiltHighDeg:float +ChainAnticipateTicks:int +AnticipateTicks:int +ChainAnticipateDeg:float +AnticipateDeg:float +SwingTicks:int +RecoverTicks:int +SwingEasePower:float +OvershootDeg:float +AnticipateTiltDeg:float +SwordScale:float +ChargedAt:float +ChargeSyncStep:float +ChargeShowEase:float +OutlineFade:float +IdleBobTicks:int +IdleBobDeg:float +IdleEase:float +StabBlendOut:float +SparkleChance:float +FlashTicks:int +StabBufferTicks:int +StabTurnTicks:int +StabAimTicks:int +StabPlungeTicks:int +StabArmDeg:float +StabChestOffsetY:float +StabAimDistance:float +StabDepth:float +StabShake:float +StabHoldTicks:int +StabHitShake:float +MaxSpeedScale:float +SpeedCurvePower:float +AttackSpeedInfluence:float +MinSpeed:float +MaxSpeed:float +TrailSamplesPerTick:int +TrailLagTicks:float +TrailOuter:float +TrailInnerLow:float +TrailInnerHigh:float +TrailExpandBy:float +SweepHitSteps:int +HitLengthScale:float +HitWidth:float +DamageMultiplier:float +KnockbackMultiplier:float +HitShake:float +ChargePerHit:float +GripOffset:float +GlowMaxAlpha:float +OutlineColor:Color +GlowScale:float +OutlinePulseTicks:int +OutlineMin:float +OutlineMax:float +OutlineWidth:float +OutlineCoreColor:Color +CoreColor:Color +ShowBladeDebug:bool
**NightsEdgeBlastProjectile.cs** uses: CameraShake, NightsEdgeFx, NightsEdgeTuning
  class NightsEdgeBlastProjectile : ModProjectile
    +Texture:string[ov] +AI()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PreDraw(ref Color)[ov]
**NightsEdgeDropProjectile.cs** uses: MetaballLayer, MetaballLayers, NightsEdgeBurstStyle, NightsEdgeFlameStyle, NightsEdgeFx, NightsEdgeTuning
  class NightsEdgeDropProjectile : ModProjectile
    +Texture:string[ov] +Throw(Player,int)[s] +AI()[ov] +CanDamage()[ov] +PreDraw(ref Color)[ov]
    enum Phase
      {Falling, Landed, Gone}
**NightsEdgeFlameState.cs** uses: ChargedBladePose, NightsEdgeTuning
  class NightsEdgeFlameState
    +Strength:float +Update(ChargedBladePose)
**NightsEdgeFlames.cs** uses: ChargedBladePose, MetaballLayer, MetaballLayers, NightsEdgeEdgeStyle, NightsEdgeFlameState, NightsEdgeFlameStyle, NightsEdgeFx, NightsEdgeTuning
  class NightsEdgeMask
    +Count:int +Size:Vector2 +Reported:bool +EnsureLoaded() +SpritePixel(int,Vector2)
  static class NightsEdgeFlames
    +DrawMaskDebug(ChargedBladePose,NightsEdgeMask)[s] +FillSweep(ChargedBladePose,NightsEdgeMask,float)[s] +Feed(ChargedBladePose,NightsEdgeMask,NightsEdgeFlameState)[s]
**NightsEdgeFx.cs** uses: MetaballLayer, MetaballLayers, NightsEdgeBurstStyle, NightsEdgeEdgeStyle, NightsEdgeFlameStyle, NightsEdgeTuning
  static class NightsEdgeFx
    +PlaySwing(Vector2,float)[s] +PlayHit(Vector2,float)[s] +PlayCharged(Vector2)[s] +SwingDust(Vector2,Vector2,float)[s] +HitSpark(Vector2,float)[s] +ChargeHit(Vector2)[s] +Charged(Vector2,Vector2)[s] +Sparkle(Vector2,Vector2)[s] +Ember(Vector2,Vector2)[s] +DrawLayers()[s] +PlayWave(Vector2)[s] +WaveBreak(Vector2,Vector2)[s] +WaveShed(Vector2,Vector2,float,bool,bool)[s] +ArmorLook(Player,float)[s] +ArmorIgnite(Player)[s] +DropLand(Vector2,float)[s] +DropHiss(Vector2,bool)[s] +Blast(Vector2,float)[s] +ImpaleWindup(Vector2)[s] +ImpalePierce(Vector2,Vector2,bool)[s] +ImpaleBeat(Vector2,int)[s] +ImpaleStream(Vector2,Vector2,Vector2,float,int)[s] +ImpaleFinish(Vector2)[s] +PlayStabWindup(Vector2)[s] +StabImpact(Vector2)[s]
**NightsEdgeGlobalItem.cs** uses: ReworkToggle
  class NightsEdgeGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**NightsEdgeImpaleTune.cs** uses: IImpaleTuning, NightsEdgeTuning
  class NightsEdgeImpaleTune : IImpaleTuning
    +ImpaleBufferTicks:int +ImpaleWindupTicks:int +ImpaleWindupArmDeg:float +ImpaleSwingEndDeg:float +ImpaleBladeAngleDeg:float +ImpaleWindupPull:float +ImpaleSwingTicks:int +ImpaleSwingLerp:float +ImpaleReach:float +ImpaleMaxSize:float +ImpaleWaitTicks:int +ImpaleMissTicks:int +ImpaleSeatTicks:int +ImpaleAnchorFraction:float +ImpaleBeats:int +ImpaleBeatTicks:int +ImpaleRisePortion:float +ImpaleHeldAngleDeg:float +ImpaleShake:float +ImpaleShakeGrowth:float +ImpaleFinishTicks:int +ImpaleHitShake:float +ImpaleBeatShake:float +ImpaleStabDamageMultiplier:float +ImpaleBeatDamageMultiplier:float
**NightsEdgePlayer.cs** uses: NightsEdgeBladeProjectile, NightsEdgeDropProjectile, NightsEdgeFx, NightsEdgeShadowArmorBuff, NightsEdgeTuning, ReworkToggle
  class NightsEdgePlayer : ModPlayer
    +Charge:float +ShadowTicks:int +Find(int,int)[s] +AddCharge(Player,float)[s] +OnRespawn()[ov] +PostUpdate()[ov]
**NightsEdgeStyles.cs** uses: MetaballStyle, NightsEdgeTuning
  abstract class NightsEdgeBlobStyle : MetaballStyle
    +Grid:float[ov] +Bands:int[ov] +DrawInProjectile:bool[ov] +GetFill(float)[ov] +GetOutline()[ov] +GetGlow()[ov]
  class NightsEdgeEdgeStyle : NightsEdgeBlobStyle
    +Merge:float[ov] +OutlineWidth:float[ov] +GlowStrength:float[ov] +MaxParticles:int[ov]
  class NightsEdgeFlameStyle : NightsEdgeBlobStyle
    +Merge:float[ov] +OutlineWidth:float[ov] +GlowStrength:float[ov] +MaxParticles:int[ov] +Rise:float[ov] +Drag:float[ov] +Wobble:float[ov] +SizeOverLife(float)[ov] +HeatOverLife(float)[ov]
  class NightsEdgeBurstStyle : NightsEdgeBlobStyle
    +Merge:float[ov] +OutlineWidth:float[ov] +GlowStrength:float[ov] +MaxParticles:int[ov] +Rise:float[ov] +Drag:float[ov] +SizeOverLife(float)[ov] +HeatOverLife(float)[ov]
**NightsEdgeTrail.cs** uses: ChargedBladeTrailStyle, NightsEdgeTuning, SweepFade
  class NightsEdgeSweepTrailStyle : ChargedBladeTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +Fade:SweepFade[ov] +TailLifeScale:float[ov] +GetColor(float,float)[ov]
**NightsEdgeTuning.cs**
  static class NightsEdgeTuning
    +BladeLength:float[s] +SwordScale:float[s] +GripOffset:float[s] +ShowBladeDebug:bool[s] +DamageMultiplier:float[s] +KnockbackMultiplier:float[s] +HitLengthScale:float[s] +HitWidth:float[s] +SweepHitSteps:int[s] +BlastDamageMultiplier:float[s] +BlastSize:int[s] +BlastTicks:int[s] +BlastShadowflameTicks:int[s] +WaveDamageMultiplier:float[s] +WaveKnockbackMultiplier:float[s] +WaveSpeed:float[s] +WaveRangeTiles:float[s] +WaveSpawnProgress:float[s] +WaveFadeTicks:float[s] +WaveSpawnFraction:float[s] +WaveShadowflameTicks:int[s] +WaveRadius:float[s] +WaveThickness:float[s] +WaveArcHalfDeg:float[s] +WaveGrowth:float[s] +WaveAfterimages:int[s] +WaveFlameRate:float[s] +WaveFlameSize:float[s] +WaveDustChance:float[s] +WaveTipTrailWidth:float[s] +WaveTipTrailLifeTicks:int[s] +WaveTipTrailFadeSpeed:float[s] +WaveTipTrailArcDeg:float[s] +WaveTipTrailOutward:float[s] +WaveTipTrailForward:float[s] +ImpaleStabDamageMultiplier:float[s] +ImpaleBeatDamageMultiplier:float[s] +ImpaleFinishDamageMultiplier:float[s] +DropDamageMultiplier:float[s] +DropHitCooldownTicks:int[s] +ImpaleMaxSize:float[s] +HitsToFull:int[s] +ChargePerHit:float[s] +ChargedAt:float[s] +ChargeShowEase:float[s] +ChargeSyncStep:float[s] +MaxSpeedScale:float[s] +SpeedCurvePower:float[s] +FullTimeScale:float[s] +ArmorTimeScale:float[s] +FadeGraceTicks:int[s] +FadeDrainTicks:int[s] +AttackSpeedInfluence:float[s] +MinSpeed:float[s] +MaxSpeed:float[s] +AnticipateTicks:int[s] +AnticipateDeg:float[s] +ChainAnticipateTicks:int[s] +ChainAnticipateDeg:float[s] +AnticipateTiltDeg:float[s] +SwingTicks:int[s] +SwingEasePower:float[s] +OvershootDeg:float[s] +RecoverTicks:int[s] +SwingHighDeg:float[s] +SwingLowDeg:float[s] +TiltHighDeg:float[s] +TiltLowDeg:float[s] +ReadyArmDeg:float[s] +ReadyTiltDeg:float[s] +IdleBobDeg:float[s] +IdleBobTicks:int[s] +IdleEase:float[s] +PixelSize:float[s] +TrailLifeTicks:int[s] +TailLifeScale:float[s] +TrailRails:int[s] +TrailExpandBy:float[s] +TrailInnerLow:float[s] +TrailInnerHigh:float[s] +TrailOuter:float[s] +TrailLagTicks:float[s] +TrailSamplesPerTick:int[s] +TrailOpacityLow:float[s] +TrailOpacityHigh:float[s] +GlowMaxAlpha:float[s] +GlowScale:float[s] +OutlineWidth:float[s] +OutlinePulseTicks:int[s] +OutlineMin:float[s] +OutlineMax:float[s] +OutlineFade:float[s] +FlashTicks:int[s] +HitShake:float[s] +SparkleChance:float[s] +StabTurnTicks:int[s] +StabAimTicks:int[s] +StabPlungeTicks:int[s] +StabHoldTicks:int[s] +StabBufferTicks:int[s] +StabArmDeg:float[s] +StabAimDistance:float[s] +StabDepth:float[s] +StabChestOffsetY:float[s] +StabShake:float[s] +StabBlendOut:float[s] +StabHitShake:float[s] +ImpaleBufferTicks:int[s] +ImpaleWindupTicks:int[s] +ImpaleWindupArmDeg:float[s] +ImpaleSwingEndDeg:float[s] +ImpaleBladeAngleDeg:float[s] +ImpaleWindupPull:float[s] +ImpaleSwingTicks:int[s] +ImpaleSwingLerp:float[s] +ImpaleReach:float[s] +ImpaleWaitTicks:int[s] +ImpaleMissTicks:int[s] +ImpaleSeatTicks:int[s] +ImpaleAnchorFraction:float[s] +ImpaleBeats:int[s] +ImpaleBeatTicks:int[s] +ImpaleRisePortion:float[s] +ImpaleHeldAngleDeg:float[s] +ImpaleShake:float[s] +ImpaleFinishTicks:int[s] +ImpaleHitShake:float[s] +ImpaleBeatShake:float[s] +ImpaleShakeGrowth:float[s] +ImpaleStreamRateMin:float[s] +ImpaleStreamRateMax:float[s] +ImpaleStreamTicks:int[s] +ImpaleFlashSize:float[s] +ImpaleFlashGrowth:float[s] +ImpaleFinishSize:float[s] +ImpaleFillSweepTicks:int[s] +ShowMaskDebug:bool[s] +ShadowArmorTicks:int[s] +ShadowArmorFadeTicks:int[s] +ShadowArmorReduction:float[s] +ArmorFlameRate:float[s] +ArmorFlameSize:float[s] +ArmorDustChance:float[s] +ArmorLightStrength:float[s] +ArmorIgniteDroplets:int[s] +DropIntervalTicks:int[s] +StabBurstDrops:int[s] +DropFanDeg:float[s] +DropSpeedMin:float[s] +DropSpeedMax:float[s] +DropGravity:float[s] +DropSizeMin:float[s] +DropSizeMax:float[s] +DropRadius:float[s] +DropHeat:float[s] +DropColdHeat:float[s] +DropFlightMaxTicks:int[s] +DropLingerTicks:int[s] +DropFadeTicks:int[s] +DropMax:int[s] +DropShadowflameTicks:int[s] +DropTouchWidth:float[s] +DropTouchHeight:float[s] +EdgeRadius:float[s] +EdgeBlobStride:int[s] +EdgeMerge:float[s] +EdgeOutline:float[s] +EdgeGlow:float[s] +EdgeHeat:float[s] +EdgeHeatFlicker:float[s] +EdgeWobble:float[s] +EdgeWobbleSpeed:float[s] +FallbackStart:float[s] +FlameRate:float[s] +FlameSize:float[s] +FlameLifeMin:int[s] +FlameLifeMax:int[s] +FlameRise:float[s] +FlameDrag:float[s] +FlameWobble:float[s] +FlameHeat:float[s] +FlameMerge:float[s] +FlameOutline:float[s] +FlameGlow:float[s] +EmberDustChance:float[s] +LightStrength:float[s] +FlameDieCharge:float[s] +FlameFollow:float[s] +FlipCalmTicks:int[s] +BlastShake:float[s] +BlastCores:int[s] +BlastCoreSizeMin:float[s] +BlastCoreSizeMax:float[s] +BlastCoreSpeed:float[s] +BlastDroplets:int[s] +BlastSpeedMin:float[s] +BlastSpeedMax:float[s] +BlastDropMin:float[s] +BlastDropMax:float[s] +BurstMerge:float[s] +BurstGravity:float[s] +BurstDrag:float[s] +BurstHeat:float[s] +OutlineColor:Color[s] +OutlineCoreColor:Color[s] +CoreColor:Color[s] +PurpleColor:Color[s] +DeepColor:Color[s]
**NightsEdgeWaveProjectile.cs** uses: Afterimage, AfterimageTrail, CrescentPainter, DetachedTrails, NightsEdgeFx, NightsEdgeTuning, PixelTrail, PixelTrailStyle
  class NightsEdgeWaveProjectile : ModProjectile
    +Texture:string[ov] +Colliding(Rectangle,Rectangle)[ov] +AI()[ov] +OnTileCollide(Vector2)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PostAI()[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
  class NightsEdgeWaveTipTrailStyle : PixelTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Layers:int[ov] +GetWidth(int,float)[ov] +GetColor(int,float)[ov]

### Content/Weapons/Melee/PreHardmode/Broadsword/OreSwords/
**OreLikeBladeTune.cs** uses: IChargedBladeTuning, OreSwordBladeTune, OreSwordTuning
  class OreLikeBladeTune : IChargedBladeTuning
    +BladeLength:float[v] +ReadyArmDeg:float[v] +ReadyTiltDeg:float[v] +SwingLowDeg:float[v] +SwingHighDeg:float[v] +TiltLowDeg:float[v] +TiltHighDeg:float[v] +ChainAnticipateTicks:int[v] +AnticipateTicks:int[v] +ChainAnticipateDeg:float[v] +AnticipateDeg:float[v] +SwingTicks:int[v] +RecoverTicks:int[v] +SwingEasePower:float[v] +OvershootDeg:float[v] +AnticipateTiltDeg:float[v] +SwordScale:float[v] +ChargedAt:float[v] +ChargeSyncStep:float[v] +ChargeShowEase:float[v] +OutlineFade:float[v] +IdleBobTicks:int[v] +IdleBobDeg:float[v] +IdleEase:float[v] +StabBlendOut:float[v] +SparkleChance:float[v] +FlashTicks:int[v] +StabBufferTicks:int[v] +StabTurnTicks:int[v] +StabAimTicks:int[v] +StabPlungeTicks:int[v] +StabArmDeg:float[v] +StabChestOffsetY:float[v] +StabAimDistance:float[v] +StabDepth:float[v] +StabShake:float[v] +StabHoldTicks:int[v] +StabHitShake:float[v] +MaxSpeedScale:float[v] +SpeedCurvePower:float[v] +AttackSpeedInfluence:float[v] +MinSpeed:float[v] +MaxSpeed:float[v] +TrailSamplesPerTick:int[v] +TrailLagTicks:float[v] +TrailOuter:float[v] +TrailInnerLow:float[v] +TrailInnerHigh:float[v] +TrailExpandBy:float[v] +SweepHitSteps:int[v] +HitLengthScale:float[v] +HitWidth:float[v] +DamageMultiplier:float[v] +KnockbackMultiplier:float[v] +HitShake:float[v] +ChargePerHit:float[v] +GripOffset:float[v] +GlowMaxAlpha:float[v] +OutlineColor:Color[v] +GlowScale:float[v] +OutlinePulseTicks:int[v] +OutlineMin:float[v] +OutlineMax:float[v] +OutlineWidth:float[v] +OutlineCoreColor:Color[v] +CoreColor:Color[v] +ShowBladeDebug:bool[v]
**OreSwordBladeProjectile.cs** uses: ChargedBladePose, ChargedBladeProjectile, ChargedBladeTrailStyle, Contact, DetachedFlares, FlareParticleSet, IChargedBladeTuning, MetalSparks, OreSpec, OreSwordBladeTune, OreSwordFlareStyle, OreSwordFx, OreSwordMetals, OreSwordSweepTrailStyle, OreSwordTuning, WoodenSwordFx
  class OreSwordBladeProjectile : ChargedBladeProjectile
    +Texture:string[ov] #Tune:IChargedBladeTuning[ov] #ItemType:int[ov] #SpriteAsset:Asset<Texture2D>[ov] +OnSpawn(IEntitySource)[ov] #OwnerCharge(Player)[ov] #AddOwnerCharge(Player,float)[ov] #DrawsTrail:bool[ov] #CreateTrailStyle()[ov] #StabAvailable(Player)[ov] #OnStabImpacted(Player)[ov] #FxPlaySwing(Vector2,float)[ov] #FxSwingDust(Vector2,Vector2,float)[ov] #FxChargeHit(Vector2)[ov] #FxCharged(Vector2,Vector2)[ov] #FxPlayStabWindup(Vector2)[ov] #FxStabImpact(Vector2)[ov] #FxSparkle(Vector2,Vector2)[ov] #SwingLight(float)[ov] #FxHitSpark(Vector2,float)[ov] #TickVisuals(ChargedBladePose)[ov] #DrawAfterBlade(ChargedBladePose)[ov] +OnKill(int)[ov]
**OreSwordBladeTune.cs** uses: IChargedBladeTuning, OreSwordTuning, WoodenSwordBladeTune
  class OreSwordBladeTune : IChargedBladeTuning
    +BladeLength:float +ReadyArmDeg:float +ReadyTiltDeg:float +SwingLowDeg:float +SwingHighDeg:float +TiltLowDeg:float +TiltHighDeg:float +ChainAnticipateTicks:int +AnticipateTicks:int +ChainAnticipateDeg:float +AnticipateDeg:float +SwingTicks:int +RecoverTicks:int +SwingEasePower:float +OvershootDeg:float +AnticipateTiltDeg:float +SwordScale:float +ChargedAt:float +ChargeSyncStep:float +ChargeShowEase:float +OutlineFade:float +IdleBobTicks:int +IdleBobDeg:float +IdleEase:float +StabBlendOut:float +SparkleChance:float +FlashTicks:int +StabBufferTicks:int +StabTurnTicks:int +StabAimTicks:int +StabPlungeTicks:int +StabArmDeg:float +StabChestOffsetY:float +StabAimDistance:float +StabDepth:float +StabShake:float +StabHoldTicks:int +StabHitShake:float +MaxSpeedScale:float +SpeedCurvePower:float +AttackSpeedInfluence:float +MinSpeed:float +MaxSpeed:float +TrailSamplesPerTick:int +TrailLagTicks:float +TrailOuter:float +TrailInnerLow:float +TrailInnerHigh:float +TrailExpandBy:float +SweepHitSteps:int +HitLengthScale:float +HitWidth:float +DamageMultiplier:float +KnockbackMultiplier:float +HitShake:float +ChargePerHit:float +GripOffset:float +GlowMaxAlpha:float +OutlineColor:Color +GlowScale:float +OutlinePulseTicks:int +OutlineMin:float +OutlineMax:float +OutlineWidth:float +OutlineCoreColor:Color +CoreColor:Color +ShowBladeDebug:bool
**OreSwordFlareStyle.cs** uses: FlareParticleStyle, OreSwordTuning
  class OreSwordFlareStyle : FlareParticleStyle
    +AssetPath:string[ov] +LifeTicks:int[ov] +PeakScale:float[ov] +GrowFraction:float[ov] +SpinMin:float[ov] +SpinMax:float[ov] +Opacity:float[ov] +Light:float[ov] +MaxParticles:int[ov]
**OreSwordFx.cs** uses: OreSwordTuning
  static class OreSwordFx
    +PlayHit(Vector2,float,float,float)[s]
**OreSwordGlobalItem.cs** uses: OreSwordMetals, ReworkToggle
  class OreSwordGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov]
**OreSwordMetals.cs**
  struct OreSpec
    +Column:int +Core:Color +Mid:Color +Deep:Color +Tint:Color
  static class OreSwordMetals
    +MetalCount:int[c] +ColumnOf(int)[s] +Spec(int)[s]
**OreSwordPlayer.cs** uses: OreSwordBladeProjectile, OreSwordMetals, ReworkToggle
  class OreSwordPlayer : ModPlayer
    +PostUpdate()[ov]
**OreSwordSweepTrailStyle.cs** uses: ChargedBladeTrailStyle, OreSpec, OreSwordMetals, OreSwordTuning, SweepFade
  class OreSwordSweepTrailStyle : ChargedBladeTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +Fade:SweepFade[ov] +TailLifeScale:float[ov] +GetColor(float,float)[ov]
**OreSwordTuning.cs**
  static class OreSwordTuning
    +TrailSamplesPerTick:int[s] +TrailLagTicks:float[s] +TrailOuter:float[s] +TrailInnerLow:float[s] +TrailInnerHigh:float[s] +TrailExpandBy:float[s] +PixelSize:float[s] +TrailLifeTicks:int[s] +TailLifeScale:float[s] +TrailRails:int[s] +TrailOpacity:float[s] +FlareLifeTicks:int[s] +FlarePeakScale:float[s] +FlareGrowFraction:float[s] +FlareSpinMin:float[s] +FlareSpinMax:float[s] +FlareTint:float[s] +FlareOpacity:float[s] +FlareLight:float[s] +SwingLight:float[s] +FlareMax:int[s] +HitShake:float[s] +HitSoundCount:int[s] +HitSoundVolume:float[s] +HitSoundPitch:float[s] +HitSoundPitchVariance:float[s] +HitSoundMaxInstances:int[s]

### Content/Weapons/Melee/PreHardmode/Broadsword/Phaseblade/
**PhasebladeFx.cs** uses: CameraShake, PhasebladeTuning, Spark, TileSound
  static class PhasebladeFx
    +PlaySwing(Vector2,bool,bool)[s] +PlayLoop(Vector2)[s] +SlashDust(Vector2,Vector2,Color)[s] +SpinDust(Vector2,Vector2,Color)[s] +PlayPlantLift(Vector2)[s] +PlayThrow(Vector2,Vector2,Color)[s] +PlayPlant(Vector2)[s] +PlantImpact(Vector2,Color)[s] +WallBounce(Vector2,int,Color)[s] +PlantEmber(Vector2,Color)[s] +PullOut(Vector2,Color)[s] +Catch(Vector2,Color)[s] +Retract(Vector2,Color)[s] +HitSpark(Vector2,Color)[s]
**PhasebladeGlobalItem.cs** uses: HeldSwordPose, Phase, PhasebladePlantedProjectile, PhasebladePlayer, PhasebladeSwingProjectile, PhasebladeTuning, ReworkToggle
  class PhasebladeGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +AltFunctionUse(Item,Player)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +StartCombo(Player,IEntitySource,int,float)[s] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**PhasebladeIdleProjectile.cs** uses: HeldIdleSwordProjectile, PhasebladePlantedProjectile, PhasebladeSwingProjectile, PhasebladeTuning
  class PhasebladeIdleProjectile : HeldIdleSwordProjectile
    +Holds(int)[ov] #SwingType:int[ov] #ReadyArmDeg:float[ov] #ReadyTiltDeg:float[ov] #SwordScale:float[ov] #Hidden(Player)[ov] #DrawBlade(Texture2D,Vector2,float,Vector2,float,SpriteEffects,Color)[ov]
**PhasebladePlantedProjectile.cs** uses: HeldSwordPose, PhasebladeFx, PhasebladeGlobalItem, PhasebladePlayer, PhasebladeTuning, RemoteHitTracker, TileProbe
  class PhasebladePlantedProjectile : ModProjectile
    +Texture:string[ov] +FindTileBelow(float,float,float,out Vector2)[s] +Has(Player,int)[s] +IsReturning(Player,int)[s] +PullBack(Player,int,bool)[s] +AI()[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +DrawBehind(int,List<int>,List<int>,List<int>,List<int>,List<int>)[ov] +PreDraw(ref Color)[ov]
**PhasebladePlayer.cs**
  class PhasebladePlayer : ModPlayer
    +LastPhase:int +LastEndArm:float +LastEndTick:uint +LastEndWorldArm:float +SwingAfterCatch:bool +LastStartTick:uint
**PhasebladeSwingProjectile.cs** uses: DetachedTrails, HeldSwordPose, PhasebladeFx, PhasebladePlantedProjectile, PhasebladePlayer, PhasebladeSweepTrailStyle, PhasebladeTuning, PixelFan, RemoteHitTracker, SweepTrail, ThrowArc
  class PhasebladeSwingProjectile : ModProjectile
    +Texture:string[ov] +InChainWindow:bool +Find(Player)[s] +AI()[ov] +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
    enum Phase
      {SwingDown, SpinDown, SpinUp, Throw}
**PhasebladeTrail.cs** uses: PhasebladeTuning, SweepFade, SweepTrailStyle
  class PhasebladeSweepTrailStyle : SweepTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +Fade:SweepFade[ov] +TailLifeScale:float[ov] +GetColor(float,float)[ov]
**PhasebladeTuning.cs**
  static class PhasebladeTuning
    +SwingDownDamageMultiplier:float[s] +SpinDamageMultiplier:float[s] +SwingDownKnockbackMultiplier:float[s] +SpinKnockbackMultiplier:float[s] +PlantedDamageMultiplier:float[s] +PlantedKnockbackMultiplier:float[s] +PlantedHitCooldownTicks:int[s] +ReturnDamageFactor:float[s] +SpinHitCooldownTicks:int[s] +BladeLength:float[s] +SwordScale:float[s] +HitWidth:float[s] +AnticipateTicks:int[s] +AnticipateDeg:float[s] +AnticipateTiltDeg:float[s] +LoopTicks:int[s] +MinLoopDeg:float[s] +SwingTicks:int[s] +SpinSwingTicks:int[s] +SwingEasePower:float[s] +OvershootDeg:float[s] +RecoverTicks:int[s] +SpinTurns:int[s] +SweepHitSteps:int[s] +RestArmDeg:float[s] +SwingHighDeg:float[s] +SwingLowDeg:float[s] +TiltHighDeg:float[s] +TiltLowDeg:float[s] +ComboTicks:int[s] +ChainEarlyTicks:int[s] +RemoteLingerTicks:int[s] +FlashTicks:int[s] +ThrowWindupTicks:int[s] +ThrowSnapTicks:int[s] +ThrowRecoverTicks:int[s] +ThrowRestArmDeg:float[s] +ThrowRaisedArmDeg:float[s] +ThrowAvgSpeed:float[s] +ThrowMinFlightTicks:int[s] +ThrowMaxSpeed:float[s] +ThrowGravity:float[s] +ThrowMaxFallSpeed:float[s] +ThrowWallBounce:float[s] +ThrowWallReachPx:float[s] +ThrowBounceMinSpeed:float[s] +ThrowBounceShake:float[s] +ThrowSpinPerSpeed:float[s] +ThrowDamageFactor:float[s] +PlantSinkPx:float[s] +PlantedMaxDistancePx:float[s] +PlantedEmberChance:float[s] +PlantShake:float[s] +PlantVibrateDeg:float[s] +PlantVibrateTicks:int[s] +PlantVibrateSpeed:float[s] +ReturnPopSpeed:float[s] +ReturnAcceleration:float[s] +ReturnDrag:float[s] +ReturnMaxSpeed:float[s] +ReturnCatchDistance:float[s] +ReturnSpinSpeed:float[s] +ReturnHitCooldownTicks:int[s] +ReturnHitboxPx:int[s] +ReturnTimeoutTicks:int[s] +PixelSize:float[s] +TrailLifeTicks:int[s] +TrailOpacity:float[s] +TailLifeScale:float[s] +TrailRails:int[s] +TrailExpandBy:float[s] +TrailInner:float[s] +TrailOuter:float[s] +TrailLagTicks:float[s] +TrailSamplesPerTick:int[s] +IsPhaseblade(int)[s] +ColorOf(int)[s] +CoreOf(Color)[s]

### Content/Weapons/Melee/PreHardmode/Broadsword/PurpleClubberfish/
**PurpleClubberfishBlastProjectile.cs** uses: PurpleClubberfishFx, PurpleClubberfishTuning
  class PurpleClubberfishBlastProjectile : ModProjectile
    +Texture:string[ov] +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +AI()[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PreDraw(ref Color)[ov]
**PurpleClubberfishBubbleProjectile.cs** uses: PurpleClubberfishBlastProjectile, PurpleClubberfishFx, PurpleClubberfishMesh, PurpleClubberfishTuning, TileDust
  class PurpleClubberfishBubbleProjectile : ModProjectile
    +Texture:string[ov] +OnSpawn(IEntitySource)[ov] +CanDamage()[ov] +AI()[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**PurpleClubberfishCloudGore.cs** uses: CloudGore, PurpleClubberfishTuning
  abstract class PurpleClubberfishCloudGore : CloudGore
    #Drag:float[ov] #Rise:float[ov] #SpinMax:float[ov] #GrowPerTick:float[ov] #FadePerTick:int[ov] #LightInfluence:float[ov] #Tint:Color[ov]
  class PurpleClubberfishCloudGore1 : PurpleClubberfishCloudGore
    #Variant:int[ov]
  class PurpleClubberfishCloudGore2 : PurpleClubberfishCloudGore
    #Variant:int[ov]
  class PurpleClubberfishCloudGore3 : PurpleClubberfishCloudGore
    #Variant:int[ov]
**PurpleClubberfishFx.cs** uses: CameraShake, PurpleClubberfishCloudGore1, PurpleClubberfishCloudGore2, PurpleClubberfishCloudGore3, PurpleClubberfishTuning, TileDust, TileSound
  static class PurpleClubberfishFx
    +PlayGrow(Vector2)[s] +PlaySlam(Vector2)[s] +Fling(Vector2,Vector2)[s] +Hit(Vector2,Vector2,bool)[s] +TileImpact(Vector2,Vector2,int,int)[s] +Burp(Vector2,Vector2)[s] +Pop(Vector2)[s] +CloudTick(Vector2,float,float)[s]
**PurpleClubberfishGlobalItem.cs** uses: PurpleClubberfishSwingProjectile, ReworkToggle
  class PurpleClubberfishGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov]
**PurpleClubberfishMesh.cs** uses: BentSpriteMesh, PremultipliedTexture
  class PurpleClubberfishMesh : ModSystem
    +SpineLength:float[s] +Draw(Vector2,int,float,float,bool)[s] +Bubble()[s] +Unload()[ov]
**PurpleClubberfishSwingProjectile.cs** uses: Contact, DetachedTrails, HeldSwordPose, ILagSpineSource, LagSpine, PurpleClubberfishBubbleProjectile, PurpleClubberfishFx, PurpleClubberfishMesh, PurpleClubberfishTrailStyle, PurpleClubberfishTuning, RemoteHitTracker, SweepTrail, SwingMath, TileDust
  class PurpleClubberfishSwingProjectile : ModProjectile, ILagSpineSource
    +Texture:string[ov] +Spawn(Player,IEntitySource,int,float)[s] +OnSpawn(IEntitySource)[ov] +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +AI()[ov] +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] +CutTiles()[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**PurpleClubberfishTrailStyle.cs** uses: PurpleClubberfishTuning, SweepTrailStyle
  class PurpleClubberfishTrailStyle : SweepTrailStyle
    +LifeTicks:int[ov] +WidthRampTicks:int[ov] +GetColor(float,float)[ov]
**PurpleClubberfishTuning.cs**
  static class PurpleClubberfishTuning
    +RestArmDeg:float[s] +RestBladeDeg:float[s] +RaiseArmDeg:float[s] +RaiseBladeDeg:float[s] +CockDeg:float[s] +SlamArmDeg:float[s] +SlamBladeDeg:float[s] +BounceArmDeg:float[s] +BounceBladeDeg:float[s] +BounceAimBlend:float[s] +BounceAimMinDeg:float[s] +BounceAimMaxDeg:float[s] +AimTiltMaxDeg:float[s] +GrowTicks:int[s] +WindUpTicks:int[s] +HoldTicks:int[s] +SlamTicks:int[s] +RecoverTicks:int[s] +BounceTicks:int[s] +BurpTicks:int[s] +BounceRecoverTicks:int[s] +PutAwayTicks:int[s] +ArmDropTicks:int[s] +SlamPeak:float[s] +MinHitSize:float[s] +LagTicks:float[s] +LagPower:float[s] +MaxBendDeg:float[s] +CurlDeg:float[s] +Segments:int[s] +FishScale:float[s] +GripOffset:float[s] +HitStart:float[s] +HitWidth:float[s] +SweepHitSteps:int[s] +SwingDamageMultiplier:float[s] +ShowHitboxDebug:bool[s] +ConfusedChance:float[s] +ConfusedMinSeconds:int[s] +ConfusedMaxSeconds:int[s] +TileHitFromAlong:float[s] +TileHitRadius:float[s] +TileProbeSteps:int[s] +TileSweepSteps:int[s] +EnemyHitShake:float[s] +TileShake:float[s] +TileShakeFrames:int[s] +HitSoundVolume:float[s] +ThudVolume:float[s] +TileDustCount:int[s] +FlingMinSpeed:float[s] +TrailOuterPx:float[s] +TrailInner:float[s] +TrailSamplesPerTick:int[s] +TrailLifeTicks:int[s] +TrailOpacity:float[s] +TrailWhiteAt:float[s] +TrailRampTicks:int[s] +MouthLingerTicks:int[s] +MouthForwardPx:float[s] +BubbleSpeed:float[s] +BubbleMoveTicks:int[s] +BubbleDecelPower:float[s] +BubbleSafeTicks:int[s] +BubbleLifeTicks:int[s] +BubbleGrowTicks:int[s] +BubbleStartScale:float[s] +BubbleScale:float[s] +BubbleHitRadiusPx:float[s] +BubbleLaunchStretch:float[s] +BubbleLaunchSettleTicks:int[s] +BubbleStretchPerSpeed:float[s] +BubbleStretchMax:float[s] +PopSquashTicks:int[s] +PopSquashAlong:float[s] +PopSquashAcross:float[s] +BubbleWobblePx:float[s] +BubbleWobbleSpeed:float[s] +BubbleWobbleScale:float[s] +BubbleRise:float[s] +BubbleRiseMax:float[s] +PopCloudCount:int[s] +PopCloudSpawnRadius:float[s] +PopCloudSpeed:float[s] +PopCloudUpward:float[s] +PopCloudScaleMin:float[s] +PopCloudScaleMax:float[s] +PopCloudGrowPerTick:float[s] +PopCloudSpinMax:float[s] +PopCloudDrag:float[s] +PopCloudRise:float[s] +PopCloudStartAlpha:int[s] +PopCloudFadePerTick:int[s] +PopCloudLightInfluence:float[s] +PopCloudColor:Color[s] +BlastDamageMultiplier:float[s] +BlastKnockbackMultiplier:float[s] +BlastRadiusPx:float[s] +BlastHitTicks:int[s] +BlastCloudTicks:int[s] +BlastDebuffTicks:int[s]

### Content/Weapons/Melee/PreHardmode/Broadsword/Starfury/
**StarfuryBladePlayer.cs** uses: ReworkToggle, StarfuryBladeProjectile
  class StarfuryBladePlayer : ModPlayer
    +PostUpdate()[ov]
**StarfuryBladeProjectile.cs** uses: ChargedBladePose, ChargedBladeProjectile, ChargedBladeTrailStyle, HeldSwordPose, IChargedBladeTuning, Mode, StarfuryBladeTune, StarfuryFx, StarfuryPlayer, StarfuryStarProjectile, StarfurySweepTrailStyle, StarfuryTuning
  class StarfuryBladeProjectile : ChargedBladeProjectile
    +Texture:string[ov] #Tune:IChargedBladeTuning[ov] #ItemType:int[ov] #SpriteBehindHand:bool[ov] #OwnerCharge(Player)[ov] #AddOwnerCharge(Player,float)[ov] #CreateTrailStyle()[ov] #StabAvailable(Player)[ov] #OnStabImpacted(Player)[ov] #FxPlaySwing(Vector2,float)[ov] #FxSwingDust(Vector2,Vector2,float)[ov] #SwingLight(float)[ov] #FxHitSpark(Vector2,float)[ov] #FxChargeHit(Vector2)[ov] #FxCharged(Vector2,Vector2)[ov] #FxPlayStabWindup(Vector2)[ov] #FxStabImpact(Vector2)[ov] #FxSparkle(Vector2,Vector2)[ov] +OnSpawn(IEntitySource)[ov] +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +AI()[ov] #CustomPoseActive:bool[ov] #CustomPose(Player,int,float,float,out float,out float)[ov] #TickVisuals(ChargedBladePose)[ov] #OnOwnerDamagingTick()[ov] #QueueBehindHandGlow(ref PlayerDrawSet,Texture2D,ChargedBladePose)[ov]
**StarfuryBladeTune.cs** uses: OreLikeBladeTune, StarfuryTuning
  class StarfuryBladeTune : OreLikeBladeTune
    +BladeLength:float[ov] +SwordScale:float[ov] +AnticipateTicks:int[ov] +ChainAnticipateTicks:int[ov] +SwingTicks:int[ov] +RecoverTicks:int[ov] +SwingEasePower:float[ov] +SweepHitSteps:int[ov] +DamageMultiplier:float[ov] +TrailSamplesPerTick:int[ov] +TrailLagTicks:float[ov] +TrailOuter:float[ov] +TrailInnerLow:float[ov] +TrailInnerHigh:float[ov] +TrailExpandBy:float[ov]
**StarfuryBlastProjectile.cs** uses: CameraShake, StarfuryFx, StarfuryTuning
  class StarfuryBlastProjectile : ModProjectile
    +Texture:string[ov] +AI()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +PreDraw(ref Color)[ov]
**StarfuryFx.cs** uses: Spark
  static class StarfuryFx
    +PlaySwing(Vector2,bool)[s] +PlayCall(Vector2)[s] +PlayStarImpact(Vector2)[s] +PlayBat(Vector2,int)[s] +PlayBounce(Vector2)[s] +CallGather(Vector2)[s] +CallBurst(Vector2)[s] +SlashDust(Vector2,Vector2)[s] +BladeSparkle(Vector2,Vector2)[s] +HitSpark(Vector2)[s] +StarTrail(Vector2,Vector2,int)[s] +StarImpact(Vector2,int)[s] +BatBurst(Vector2,int)[s] +BounceBurst(Vector2,int)[s] +ChargeHit(Vector2,int)[s] +ChargeUp(Vector2,int)[s] +PlayChargeUp(Vector2,int)[s] +ChargeRelease(Vector2,int)[s] +ChargeSparkle(Vector2,Vector2,int)[s] +BlastBurst(Vector2)[s] +PlayBlast(Vector2)[s]
**StarfuryGlobalItem.cs** uses: ReworkToggle
  class StarfuryGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**StarfuryPlayer.cs** uses: StarfuryTuning
  class StarfuryPlayer : ModPlayer
    +LastPhase:int +LastEndArm:float +LastEndTick:uint +LastCallTick:uint +LastEndWorldArm:float +ChargeHits:int +AddHit() +PostUpdate()[ov]
**StarfuryStarProjectile.cs** uses: AfterimageTrail, DetachedTrails, StarfuryBlastProjectile, StarfuryFx, StarfuryTuning
  class StarfuryStarProjectile : ModProjectile
    +Texture:string[ov] +Generation:int +CurrentMode:Mode +CanBeBatted:bool +WeaponDamage:int +WeaponKnockback:float +Spawn(IEntitySource,Vector2,Vector2,int,Mode,float,int,float,int)[s] +SolveToss(Vector2,Player,int)[s] +CountOwned(int)[s] +Launch(Vector2,int,int,float) +AI()[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PostAI()[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
    enum Mode
      {Straight, Launched, Parabolic, Arc, Toss}
**StarfuryTrail.cs** uses: ChargedBladeTrailStyle, StarfuryTuning, SweepFade
  class StarfurySweepTrailStyle : ChargedBladeTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +Fade:SweepFade[ov] +TailLifeScale:float[ov] +GetColor(float,float)[ov]
**StarfuryTuning.cs**
  static class StarfuryTuning
    +BladeLength:float[s] +SwordScale:float[s] +AnticipateTicks:int[s] +AnticipateDeg:float[s] +AnticipateTiltDeg:float[s] +SwingTicks:int[s] +SwingEasePower:float[s] +OvershootDeg:float[s] +RecoverTicks:int[s] +SweepHitSteps:int[s] +RestArmDeg:float[s] +SwingHighDeg:float[s] +SwingLowDeg:float[s] +TiltHighDeg:float[s] +TiltLowDeg:float[s] +ComboTicks:int[s] +CallLiftTicks:int[s] +CallSpawnTick:int[s] +CallTicks:int[s] +CallArmDeg:float[s] +CallTiltDeg:float[s] +CallKickDeg:float[s] +CallCooldownTicks:int[s] +CallFrontDistance:float[s] +CallTargetHeight:float[s] +CallRestArmDeg:float[s] +FlashTicks:int[s] +CallHopHeight:float[s] +CallBlockGraceTicks:int[s] +CalledStarDamageMultiplier:float[s] +CalledStarKnockbackMultiplier:float[s] +StarLifeTicks:int[s] +StarSize:int[s] +StarSpin:float[s] +AfterimageCount:int[s] +GenerationGrowth:float[s] +MaxBats:int[s] +MaxStars:int[s] +BatPadding:float[s] +BatGraceTicks:int[s] +BatTargetRange:float[s] +BatPrefersBosses:bool[s] +LaunchSpeed(int)[s] +LaunchDamageMultiplier(int)[s] +LaunchKnockbackMultiplier:float[s] +LaunchLifeTicks:int[s] +BounceFrontDistance:float[s] +BounceTargetHeight:float[s] +BounceSpeedTarget:float[s] +BounceMinTicks:int[s] +BounceMaxTicks:int[s] +BounceLead:float[s] +ArcMaxFallSpeed:float[s] +Gravity:float[s] +MaxFallSpeed:float[s] +BounceImmunityTicks:int[s] +BouncedLifeTicks:int[s] +BlastSize:int[s] +BlastTicks:int[s] +BlastDamageMultiplier:float[s] +BlastKnockbackMultiplier:float[s] +BlastShake:float[s] +HitsPerLevel:int[s] +MaxLevel:int[s] +MaxHits:int[s] +LevelOf(int)[s] +PixelSize:float[s] +TrailLifeTicks:int[s] +TrailOpacityLow:float[s] +TrailOpacityMid:float[s] +TrailOpacityHigh:float[s] +TrailOpacityAt(float)[s] +TailLifeScale:float[s] +TrailRails:int[s] +TrailExpandBy:float[s] +TrailInnerLow:float[s] +TrailInnerMid:float[s] +TrailInnerHigh:float[s] +TrailOuter:float[s] +TrailLagTicks:float[s] +TrailInnerAt(float)[s] +TrailSamplesPerTick:int[s] +GoldColor:Color[s] +PinkColor:Color[s] +CoreColor:Color[s] +GenerationColor(int)[s]

### Content/Weapons/Melee/PreHardmode/Broadsword/StylishScissors/
**StylishScissorsArt.cs**
  class StylishScissorsArt : ModSystem
    +Ready:bool[s] +Half(bool)[s] +Load()[ov] +Unload()[ov]
**StylishScissorsFx.cs** uses: CameraShake, MetalSparks, StylishScissorsTuning, TileSound
  static class StylishScissorsFx
    +SoundFolder:string[s] +PlayLunge(Vector2)[s] +PlaySnap(Vector2,float)[s] +PlayHit(Vector2)[s] +PlayThrow(Vector2)[s] +Whoosh(Vector2)[s] +PullOut(Vector2)[s] +Bounce(Vector2,int)[s] +Implant(Vector2)[s] +Rattle(Vector2,float)[s] +Stick(Vector2,Vector2)[s] +Drip(Vector2)[s] +Bleed(Vector2)[s] +TearOut(Vector2,Vector2)[s] +Unsheathe(Vector2,Vector2)[s] +SnipGlint(Vector2,Vector2)[s] +DrawDebugLine(Vector2,Vector2,Color)[s]
**StylishScissorsGlobalItem.cs** uses: HeldAim, ReworkToggle, StylishScissorsPlayer, StylishScissorsSnipProjectile, StylishScissorsTuning
  class StylishScissorsGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**StylishScissorsPlayer.cs** uses: HeldAim, ReworkToggle, StylishScissorsSnipProjectile, StylishScissorsThrowProjectile, StylishScissorsThrownProjectile
  class StylishScissorsPlayer : ModPlayer
    +TakeStep() +Find(int,int)[s] +BlocksSnip:bool +PostUpdate()[ov]
**StylishScissorsRecallTrailStyle.cs** uses: PixelTrailStyle
  class StylishScissorsRecallTrailStyle : PixelTrailStyle
    +LifeTicks:int[ov] +Layers:int[ov] +GetWidth(int,float)[ov] +GetColor(int,float)[ov]
**StylishScissorsSnipProjectile.cs** uses: DetachedTrails, HeldAim, HeldSwordPose, PixelTrail, StylishScissorsFx, StylishScissorsTrailStyle, WedgeHit
  class StylishScissorsSnipProjectile : ModProjectile
    +Texture:string[ov] +Finished:bool +Load()[ov] +Unload()[ov] +AI()[ov] +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**StylishScissorsThrowProjectile.cs** uses: HeldSwordPose, StylishScissorsFx, StylishScissorsThrownProjectile, ThrowArc
  class StylishScissorsThrowProjectile : ModProjectile
    +Texture:string[ov] +CanDamage()[ov] +AI()[ov] +PreDraw(ref Color)[ov]
**StylishScissorsThrownProjectile.cs** uses: Contact, DetachedTrails, PixelTrail, StylishScissorsArt, StylishScissorsFx, StylishScissorsRecallTrailStyle, StylishScissorsTrailStyle, TileProbe
  class StylishScissorsThrownProjectile : ModProjectile
    +Flying:int[c] +Implanted:int[c] +Stuck:int[c] +Returning:int[c] +SnapReturn:int[c] +Dropping:int[c] +Texture:string[ov] +Recall() +AI()[ov] +ShouldUpdatePosition()[ov] +CanDamage()[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +DrawBehind(int,List<int>,List<int>,List<int>,List<int>,List<int>)[ov] +PreDraw(ref Color)[ov] +DrawScissors(Vector2,float,int,float,Color)[s]
**StylishScissorsTrailStyle.cs** uses: PixelTrailStyle, StylishScissorsTuning
  class StylishScissorsTrailStyle : PixelTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Layers:int[ov] +GetWidth(int,float)[ov] +GetColor(int,float)[ov]
**StylishScissorsTuning.cs**
  static class StylishScissorsTuning
    +SnipDamageMultiplier:float[s] +SnipKnockbackMultiplier:float[s] +TripleDamageMultiplier:float[s] +TripleEarlyKnockback:float[s] +NormalSnips:int[s] +TripleSnips:int[s] +ShutTicks:int[s] +ReopenTicks:int[s] +ReaimBetweenSnips:bool[s] +ComboResetTicks:int[s] +ThrowDamageMultiplier:float[s] +ThrowKnockbackMultiplier:float[s] +RightClickBufferTicks:int[s] +ThrowWindupTicks:int[s] +ThrowSnapTicks:int[s] +ThrowRecoverTicks:int[s] +ThrowRestArmDeg:float[s] +ThrowRaisedArmDeg:float[s] +ThrowAvgSpeed:float[s] +ThrowMinFlightTicks:int[s] +ThrowMaxSpeed:float[s] +ThrowGravity:float[s] +ThrowMaxFallSpeed:float[s] +SpinPerSpeed:float[s] +ThrownHitboxPx:int[s] +ThrownTipPx:float[s] +WallBounce:float[s] +BounceMinSpeed:float[s] +SinkPx:float[s] +RattleTicks:int[s] +RattleDeg:float[s] +RattleSpeed:float[s] +ImpactShake:float[s] +ReturnStartSpeed:float[s] +ReturnAcceleration:float[s] +ReturnMaxSpeed:float[s] +ReturnCatchDistance:float[s] +ReturnTurnTicks:int[s] +ReturnTimeoutTicks:int[s] +ThrownMaxDistancePx:float[s] +StickSinkPx:float[s] +StickShudderTicks:int[s] +BleedTicks:int[s] +BleedRefreshTicks:int[s] +DripIntervalTicks:int[s] +BleedSoundIntervalTicks:int[s] +BleedSoundVolume:float[s] +BleedSoundPitch:float[s] +DropPopSpeed:float[s] +SnapReturnStartSpeed:float[s] +SnapReturnAcceleration:float[s] +SnapReturnMaxSpeed:float[s] +TearShake:float[s] +RecallTrailLifeTicks:int[s] +RecallTrailWidth:float[s] +RecallTrailHeadColor:Color[s] +RecallTrailTailColor:Color[s] +BladeLength:float[s] +HandleLength:float[s] +OpenDeg:float[s] +HitLengthScale:float[s] +HitSpreadScale:float[s] +BodyWidth:float[s] +HitPadding:float[s] +DebugHitbox:bool[s] +WindupTicks:int[s] +ThrustTicks:int[s] +HoldTicks:int[s] +SnipTicks:int[s] +RecoverTicks:int[s] +OpenWindupFraction:float[s] +HandoffWaitTicks:int[s] +AttackSpeedInfluence:float[s] +SpeedScaleMin:float[s] +SpeedScaleMax:float[s] +WindupPullback:float[s] +ThrustDistance:float[s] +SnipLungeDistance:float[s] +AimEase:float[s] +AimSyncStep:float[s] +SwordScale:float[s] +FlashTicks:int[s] +GlowColor:Color[s] +PixelSize:float[s] +TrailLifeTicks:int[s] +TrailWidth:float[s] +TrailSamplesPerTick:int[s] +TrailOuter:float[s] +TrailLagTicks:float[s] +TrailColor:Color[s] +TrailCoreColor:Color[s] +LungeSoundVolume:float[s] +SnapPitchStep:float[s] +SnapSoundVolume:float[s] +HitSoundVolume:float[s]

### Content/Weapons/Melee/PreHardmode/Broadsword/TentacleSpike/
**TentacleSpikeFx.cs** uses: CameraShake, TentacleSpikeTuning
  static class TentacleSpikeFx
    +PlayGrow(Vector2)[s] +PlayShrink(Vector2)[s] +PlaySwing(Vector2,bool)[s] +Drip(Vector2,Vector2)[s] +Hit(Vector2,Vector2,bool)[s]
**TentacleSpikeGlobalItem.cs** uses: ReworkToggle, TentacleSpikeSwingProjectile
  class TentacleSpikeGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov]
**TentacleSpikeMesh.cs** uses: BentSpriteMesh
  class TentacleSpikeMesh : ModSystem
    +SpineLength:float[s] +Draw(Vector2,int,float,float)[s] +Unload()[ov]
**TentacleSpikeNPC.cs** uses: TentacleSpikeProjectile, TentacleSpikeTuning
  class TentacleSpikeNPC : GlobalNPC
    +UpdateLifeRegen(NPC,ref int)[ov]
  class TentacleSpikeTally : ModSystem
    +Stuck:int[s] +PreUpdateNPCs()[ov]
**TentacleSpikeProjectile.cs** uses: Contact, DetachedTrails, SweepTrail, TentacleSpikeTrailStyle, TentacleSpikeTuning
  class TentacleSpikeProjectile : ModProjectile
    +Flying:int[s] +InTile:int[s] +Evicted:int[s] +Texture:string[ov] +ShouldUpdatePosition()[ov] +Art()[s] +Root(NPC)[s] +CanStick(NPC)[s] +StuckIn(int)[s] +Full(int)[s] +Stick(IEntitySource,int,NPC,Vector2,Vector2)[s] +Bounce(IEntitySource,int,Vector2,Vector2,int)[s] +AI()[ov] +OnTileCollide(Vector2)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**TentacleSpikeSwingProjectile.cs** uses: Contact, DetachedTrails, HeldSwordPose, ILagSpineSource, LagSpine, RemoteHitTracker, SweepTrail, SwingMath, TentacleSpikeFx, TentacleSpikeMesh, TentacleSpikeProjectile, TentacleSpikeTrailStyle, TentacleSpikeTuning
  class TentacleSpikeSwingProjectile : ModProjectile, ILagSpineSource
    +Texture:string[ov] +Spawn(Player,IEntitySource,int,float)[s] +OnSpawn(IEntitySource)[ov] +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +AI()[ov] +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] +CutTiles()[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**TentacleSpikeTrailStyle.cs** uses: SweepTrailStyle, TentacleSpikeTuning
  class TentacleSpikeTrailStyle : SweepTrailStyle
    +LifeTicks:int[ov] +GetColor(float,float)[ov]
**TentacleSpikeTuning.cs**
  static class TentacleSpikeTuning
    +LowArmDeg:float[s] +LowBladeDeg:float[s] +TopArmDeg:float[s] +TopBladeDeg:float[s] +TopDriftDeg:float[s] +AimTiltMaxDeg:float[s] +GrowTicks:int[s] +UpTicks:int[s] +TurnTicks:int[s] +DownTicks:int[s] +ShrinkTicks:int[s] +PauseTicks:int[s] +ArmDropTicks:int[s] +UpPeak:float[s] +DownPeak:float[s] +MinHitSize:float[s] +LagTicks:float[s] +LagPower:float[s] +MaxBendDeg:float[s] +WhipDeg:float[s] +WhipTicks:int[s] +CurlDeg:float[s] +Segments:int[s] +SwordScale:float[s] +GripOffset:float[s] +HitStart:float[s] +HitWidth:float[s] +SweepHitSteps:int[s] +SwingDamageMultiplier:float[s] +ShowHitboxDebug:bool[s] +SpikesPerSwing:int[s] +MaxSpikes:int[s] +SpikesPerEnemy:int[s] +SpikeDps:int[s] +SpikeStickTicks:int[s] +SpikeTileTicks:int[s] +SpikeFlyTicks:int[s] +SpikeFadeTicks:int[s] +SpikeScale:float[s] +SpikeSink:float[s] +SpikeBuryPx:int[s] +SpikeQuiverDeg:float[s] +BounceSpeed:float[s] +BounceUp:float[s] +BounceSpread:float[s] +SpikeGravity:float[s] +SpikeMaxFall:float[s] +SpikeSpinTicks:int[s] +SpikeTrailWidthPx:float[s] +SpikeBasePx:float[s] +SpikeLeanDeg:float[s] +Spike1Along:float[s] +Spike2Along:float[s] +Spike3Along:float[s] +SpikeSidePx:float[s] +TrailWidthPx:float[s] +TrailSamplesPerTick:int[s] +TrailLifeTicks:int[s] +TrailOpacity:float[s] +TrailWhiteAt:float[s] +HitShake:float[s] +HitSoundVolume:float[s]

### Content/Weapons/Melee/PreHardmode/Broadsword/Volcano/
**VolcanoBlade.cs** uses: HeldSwordPose, MetaballLayer, MetaballLayers, VolcanoBlobStyle, VolcanoDripStyle, VolcanoFx, VolcanoTuning
  static class VolcanoBlade
    +DrawHandle(Asset<Texture2D>,Texture2D,Vector2,Vector2,float,int,float,Color,float,float)[s] +Feed(Vector2,Vector2,float,float,float,float,float,Vector2,float,float)[s]
**VolcanoBladeProjectile.cs** uses: CameraShake, DetachedTrails, HeldAim, HeldSwordPose, PixelFan, RemoteHitTracker, SweepTrail, VolcanoBlade, VolcanoBlastProjectile, VolcanoFx, VolcanoPlayer, VolcanoSweepTrailStyle, VolcanoThrownProjectile, VolcanoTuning
  class VolcanoBladeProjectile : ModProjectile
    +Texture:string[ov] +HandleArt:Asset<Texture2D>[s] +Load()[ov] +Unload()[ov] +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +AI()[ov] +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**VolcanoBlastProjectile.cs** uses: CameraShake, VolcanoFx, VolcanoTuning
  class VolcanoBlastProjectile : ModProjectile
    +Texture:string[ov] +AI()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PreDraw(ref Color)[ov]
**VolcanoFx.cs** uses: CameraShake, MetaballLayer, MetaballLayers, VolcanoBlobStyle, VolcanoBurstStyle, VolcanoDripStyle, VolcanoTuning
  static class VolcanoFx
    +PlaySwing(Vector2,float)[s] +PlayHit(Vector2,float)[s] +PlayCharged(Vector2)[s] +Ember(Vector2,Vector2)[s] +SwingEmbers(Vector2,Vector2,float)[s] +HitSpark(Vector2,float)[s] +PlayThrow(Vector2)[s] +Throw(Vector2,Vector2)[s] +Stick(Vector2,Vector2,bool)[s] +PlaySizzle(Vector2,float)[s] +DrawLayers()[s] +Eruption(Vector2)[s] +Catch(Vector2)[s] +Hiss(Vector2,bool)[s] +DropLand(Vector2,float)[s] +Blast(Vector2,float)[s] +Charged(Vector2,Vector2)[s]
**VolcanoGlobalItem.cs** uses: ReworkToggle
  class VolcanoGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**VolcanoLavaDropProjectile.cs** uses: MetaballLayer, MetaballLayers, VolcanoBlobStyle, VolcanoDripStyle, VolcanoFx, VolcanoTuning
  class VolcanoLavaDropProjectile : ModProjectile
    +Texture:string[ov] +Rain(Projectile,Vector2,Vector2)[s] +FreeSpot(Vector2,Vector2)[s] +FanAxis(Vector2,Vector2)[s] +AI()[ov] +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PreDraw(ref Color)[ov]
    enum Phase
      {Falling, Landed, Gone}
**VolcanoPlayer.cs** uses: ReworkToggle, VolcanoBladeProjectile, VolcanoThrownProjectile, VolcanoTuning
  class VolcanoPlayer : ModPlayer
    +Heat:float +Find(int,int)[s] +AddHeat(Player,float)[s] +ResetHeat(Player)[s] +OnRespawn()[ov] +PostUpdate()[ov]
**VolcanoStyles.cs** uses: MetaballParticle, MetaballStyle, SweepFade, SweepTrailStyle, VolcanoTuning
  class VolcanoBlobStyle : MetaballStyle
    +Grid:float[ov] +Merge:float[ov] +OutlineWidth:float[ov] +Bands:int[ov] +GlowStrength:float[ov] +MaxParticles:int[ov] +EdgeCool:float[ov] +DrawInProjectile:bool[ov] +Rise:float[ov] +Drag:float[ov] +Wobble:float[ov] +SizeOverLife(float)[ov] +HeatOverLife(float)[ov] +GetFill(float)[ov] +GetOutline()[ov] +GetGlow()[ov]
  class VolcanoDripStyle : MetaballStyle
    +Grid:float[ov] +Merge:float[ov] +OutlineWidth:float[ov] +Bands:int[ov] +GlowStrength:float[ov] +MaxParticles:int[ov] +EdgeCool:float[ov] +DrawInProjectile:bool[ov] +Rise:float[ov] +Drag:float[ov] +SizeOverLife(float)[ov] +HeatOverLife(float)[ov] +GetFill(float)[ov] +GetOutline()[ov] +GetGlow()[ov] +Step(MetaballParticle)[ov]
  class VolcanoBurstStyle : VolcanoDripStyle
    +Merge:float[ov] +MaxParticles:int[ov] +Rise:float[ov] +Drag:float[ov] +SizeOverLife(float)[ov] +HeatOverLife(float)[ov]
  class VolcanoSweepTrailStyle : SweepTrailStyle
    +Heat:float +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +Fade:SweepFade[ov] +TailLifeScale:float[ov] +GetColor(float,float)[ov]
**VolcanoThrownProjectile.cs** uses: CameraShake, Contact, MetaballLayer, MetaballLayers, VolcanoBlade, VolcanoBladeProjectile, VolcanoBlastProjectile, VolcanoBlobStyle, VolcanoDripStyle, VolcanoFx, VolcanoLavaDropProjectile, VolcanoPlayer, VolcanoTuning
  class VolcanoThrownProjectile : ModProjectile
    +Texture:string[ov] +Setup(float) +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +AI()[ov] +CanDamage()[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PreDraw(ref Color)[ov]
    enum Phase
      {Flying, Stuck, Returning}
**VolcanoTuning.cs**
  static class VolcanoTuning
    +HandleLength:float[s] +BladeLength:float[s] +SwordScale:float[s] +HandleCrop:float[s] +ShowBladeDebug:bool[s] +HeatPerHit:float[s] +HeatHoldTicks:int[s] +HeatDecayPerTick:float[s] +HeatShowEase:float[s] +HeatSyncStep:float[s] +ChargedAt:float[s] +AnticipateTicks:int[s] +AnticipateDeg:float[s] +AnticipateTiltDeg:float[s] +SwingTicks:int[s] +SwingEasePower:float[s] +OvershootDeg:float[s] +RecoverTicks:int[s] +SweepHitSteps:int[s] +HitLengthScale:float[s] +HitWidth:float[s] +SwingHighDeg:float[s] +SwingLowDeg:float[s] +TiltHighDeg:float[s] +TiltLowDeg:float[s] +MinSpeed:float[s] +MaxSpeed:float[s] +HeavyTimeScale:float[s] +HeavyDamageMultiplier:float[s] +HeavyKnockbackMultiplier:float[s] +TurnNoInheritTicks:int[s] +ChargedReadyArmDeg:float[s] +ChargedReadyTiltDeg:float[s] +ReadyArmDeg:float[s] +ReadyTiltDeg:float[s] +IdleBobDeg:float[s] +IdleBobTicks:int[s] +IdleEase:float[s] +OnFireTicks:int[s] +OnFireHeatBonusTicks:int[s] +HitShake:float[s] +FlashTicks:int[s] +PixelSize:float[s] +BlobSpacing:float[s] +BlobMerge:float[s] +BlobOutline:float[s] +BlobGlow:float[s] +EdgeCool:float[s] +EdgeRadiusLow:float[s] +EdgeRadiusHigh:float[s] +WobbleLow:float[s] +WobbleHigh:float[s] +WobbleSpeedLow:float[s] +WobbleSpeedHigh:float[s] +HeatLow:float[s] +HeatHigh:float[s] +HeatFlicker:float[s] +CoreFrom:float[s] +CoreHeat:float[s] +FlameHeat:float[s] +BodyStart:float[s] +BodyEndLow:float[s] +BodyEndHigh:float[s] +BodyScatter:float[s] +CoreScatter:float[s] +FlameStart:float[s] +FlameEnd:float[s] +DripStart:float[s] +DripEnd:float[s] +SpitStart:float[s] +SpitEnd:float[s] +FlameRise:float[s] +FlameDrag:float[s] +FlameWobble:float[s] +FlameRateLow:float[s] +FlameRateHigh:float[s] +FlameSize:float[s] +FlameSizeHeat:float[s] +FlameLifeMin:int[s] +FlameLifeMax:int[s] +DripGravity:float[s] +DripHeat:float[s] +DripMerge:float[s] +DripFrom:float[s] +DripRateHigh:float[s] +DripSizeMin:float[s] +DripSizeMax:float[s] +SpitFrom:float[s] +SpitRateHigh:float[s] +SpitSpeedMin:float[s] +SpitSpeedMax:float[s] +EmberDustFrom:float[s] +EmberDustChance:float[s] +TrailLifeTicks:int[s] +TailLifeScale:float[s] +TrailRails:int[s] +TrailExpandBy:float[s] +TrailInner:float[s] +TrailSamplesPerTick:int[s] +TrailLagTicks:float[s] +TrailLengthScale:float[s] +TrailOpacityLow:float[s] +TrailOpacityHigh:float[s] +ThrowSpeed:float[s] +ThrowMaxTicks:int[s] +ThrowHitWidth:float[s] +ThrowDamageMultiplier:float[s] +ThrowKnockbackMultiplier:float[s] +ThrowShake:float[s] +ThrowArmTicks:int[s] +FlightDripRate:float[s] +FuseTicks:int[s] +MeltPower:float[s] +SinkDepth:float[s] +FuseShake:float[s] +FuseSwell:float[s] +FuseBrighten:float[s] +PoolRadiusStart:float[s] +PoolRadiusEnd:float[s] +FuseDripRate:float[s] +SizzleTicks:int[s] +StickSizzleVolume:float[s] +StickShake:float[s] +RegrowTicks:int[s] +BlastSize:int[s] +BlastTicks:int[s] +BlastDamageMultiplier:float[s] +BlastOnFireTicks:int[s] +BlastShake:float[s] +BlastCores:int[s] +BlastCoreSizeMin:float[s] +BlastCoreSizeMax:float[s] +BlastCoreSpeed:float[s] +BlastDroplets:int[s] +BlastSpeedMin:float[s] +BlastSpeedMax:float[s] +BlastDropMin:float[s] +BlastDropMax:float[s] +BurstMerge:float[s] +BurstGravity:float[s] +BurstDrag:float[s] +BurstHeat:float[s] +EruptionSize:int[s] +EruptionDamageMultiplier:float[s] +EruptionOnFireTicks:int[s] +EruptionShake:float[s] +EruptionCores:int[s] +EruptionDroplets:int[s] +EruptionDrops:int[s] +EruptionFanDeg:float[s] +DropSpeedMin:float[s] +DropSpeedMax:float[s] +DropGravity:float[s] +DropRadius:float[s] +DropDamageMultiplier:float[s] +DropHitCooldown:int[s] +DropOnFireTicks:int[s] +DropFlightMaxTicks:int[s] +DropLingerTicks:int[s] +DropFadeTicks:int[s] +DropMax:int[s] +DropHeat:float[s] +DropColdHeat:float[s] +HandleSpinOffset:float[s] +BounceKickSpeed:float[s] +BounceKickUp:float[s] +BounceArcTicks:int[s] +BounceGravity:float[s] +BounceDrag:float[s] +BounceSpinDeg:float[s] +ReturnAccel:float[s] +ReturnSpeedMax:float[s] +ReturnTurn:float[s] +CatchDistance:float[s] +ReturnMaxTicks:int[s] +ReturnCoolTicks:int[s] +CoreColor:Color[s] +OrangeColor:Color[s] +DeepColor:Color[s] +OutlineColor:Color[s] +GlowColor:Color[s] +HandleGlowColor:Color[s] +LavaFill(float)[s]

### Content/Weapons/Melee/PreHardmode/Broadsword/WoodenSwords/
**SplinterProjectile.cs** uses: CameraShake, WoodSpec, WoodenSwordFx, WoodenSwordTuning, WoodenSwordWoods
  class SplinterProjectile : ModProjectile
    +Texture:string[ov] +ShouldUpdatePosition()[ov] +Attach(IEntitySource,Player,NPC,Vector2,int)[s] +AI()[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**WoodenSwordBladeProjectile.cs** uses: ChargedBladeProjectile, ChargedBladeTrailStyle, Contact, IChargedBladeTuning, SplinterProjectile, WoodenSwordBladeTune, WoodenSwordFx, WoodenSwordSweepTrailStyle, WoodenSwordWoods
  class WoodenSwordBladeProjectile : ChargedBladeProjectile
    +Texture:string[ov] #Tune:IChargedBladeTuning[ov] #ItemType:int[ov] #SpriteAsset:Asset<Texture2D>[ov] +OnSpawn(IEntitySource)[ov] #OwnerCharge(Player)[ov] #AddOwnerCharge(Player,float)[ov] #DrawsTrail:bool[ov] #CreateTrailStyle()[ov] #StabAvailable(Player)[ov] #OnStabImpacted(Player)[ov] #FxPlaySwing(Vector2,float)[ov] #FxSwingDust(Vector2,Vector2,float)[ov] #FxHitSpark(Vector2,float)[ov] #FxChargeHit(Vector2)[ov] #FxCharged(Vector2,Vector2)[ov] #FxPlayStabWindup(Vector2)[ov] #FxStabImpact(Vector2)[ov] #FxSparkle(Vector2,Vector2)[ov] #OnOwnerHit(NPC,HitInfo,bool)[ov]
**WoodenSwordBladeTune.cs** uses: IChargedBladeTuning, WoodenSwordTuning
  class WoodenSwordBladeTune : IChargedBladeTuning
    +ReadyArmDeg:float +ReadyTiltDeg:float +BladeLength:float +SwingLowDeg:float +SwingHighDeg:float +TiltLowDeg:float +TiltHighDeg:float +ChainAnticipateTicks:int +AnticipateTicks:int +ChainAnticipateDeg:float +AnticipateDeg:float +SwingTicks:int +RecoverTicks:int +SwingEasePower:float +OvershootDeg:float +AnticipateTiltDeg:float +SwordScale:float +ChargedAt:float +ChargeSyncStep:float +ChargeShowEase:float +OutlineFade:float +IdleBobTicks:int +IdleBobDeg:float +IdleEase:float +StabBlendOut:float +SparkleChance:float +FlashTicks:int +StabBufferTicks:int +StabTurnTicks:int +StabAimTicks:int +StabPlungeTicks:int +StabArmDeg:float +StabChestOffsetY:float +StabAimDistance:float +StabDepth:float +StabShake:float +StabHoldTicks:int +StabHitShake:float +MaxSpeedScale:float +SpeedCurvePower:float +AttackSpeedInfluence:float +MinSpeed:float +MaxSpeed:float +TrailSamplesPerTick:int +TrailLagTicks:float +TrailOuter:float +TrailInnerLow:float +TrailInnerHigh:float +TrailExpandBy:float +SweepHitSteps:int +HitLengthScale:float +HitWidth:float +DamageMultiplier:float +KnockbackMultiplier:float +HitShake:float +ChargePerHit:float +GripOffset:float +GlowMaxAlpha:float +OutlineColor:Color +GlowScale:float +OutlinePulseTicks:int +OutlineMin:float +OutlineMax:float +OutlineWidth:float +OutlineCoreColor:Color +CoreColor:Color +ShowBladeDebug:bool
**WoodenSwordFx.cs** uses: WoodenSwordWoods
  static class WoodenSwordFx
    +PlaySwing(Vector2)[s] +PlayStick(Vector2)[s] +HitSpark(Vector2)[s] +Chips(Vector2,int,int,float)[s] +Break(Vector2,int,int,float)[s]
**WoodenSwordGlobalItem.cs** uses: ReworkToggle, WoodenSwordWoods
  class WoodenSwordGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**WoodenSwordPlayer.cs** uses: ReworkToggle, WoodenSwordBladeProjectile, WoodenSwordWoods
  class WoodenSwordPlayer : ModPlayer
    +PostUpdate()[ov]
**WoodenSwordSweepTrailStyle.cs** uses: ChargedBladeTrailStyle, SweepFade, WoodSpec, WoodenSwordTuning, WoodenSwordWoods
  class WoodenSwordSweepTrailStyle : ChargedBladeTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +Fade:SweepFade[ov] +TailLifeScale:float[ov] +GetColor(float,float)[ov]
**WoodenSwordTuning.cs**
  static class WoodenSwordTuning
    +BladeLengthFactor:float[s] +BladeLengthFallback:float[s] +SwordScale:float[s] +GripOffset:float[s] +ReadyArmDeg:float[s] +ReadyTiltDeg:float[s] +SwingLowDeg:float[s] +SwingHighDeg:float[s] +TiltLowDeg:float[s] +TiltHighDeg:float[s] +ChainAnticipateTicks:int[s] +AnticipateTicks:int[s] +ChainAnticipateDeg:float[s] +AnticipateDeg:float[s] +SwingTicks:int[s] +RecoverTicks:int[s] +SwingEasePower:float[s] +OvershootDeg:float[s] +AnticipateTiltDeg:float[s] +ChargedAt:float[s] +ChargeSyncStep:float[s] +ChargeShowEase:float[s] +OutlineFade:float[s] +IdleBobTicks:int[s] +IdleBobDeg:float[s] +IdleEase:float[s] +StabBlendOut:float[s] +SparkleChance:float[s] +FlashTicks:int[s] +StabBufferTicks:int[s] +StabTurnTicks:int[s] +StabAimTicks:int[s] +StabPlungeTicks:int[s] +StabArmDeg:float[s] +StabChestOffsetY:float[s] +StabAimDistance:float[s] +StabDepth:float[s] +StabShake:float[s] +StabHoldTicks:int[s] +StabHitShake:float[s] +MaxSpeedScale:float[s] +SpeedCurvePower:float[s] +AttackSpeedInfluence:float[s] +MinSpeed:float[s] +MaxSpeed:float[s] +TrailSamplesPerTick:int[s] +TrailLagTicks:float[s] +TrailOuter:float[s] +TrailInnerLow:float[s] +TrailInnerHigh:float[s] +TrailExpandBy:float[s] +SweepHitSteps:int[s] +HitLengthScale:float[s] +HitWidth:float[s] +DamageMultiplier:float[s] +KnockbackMultiplier:float[s] +HitShake:float[s] +ChargePerHit:float[s] +GlowMaxAlpha:float[s] +OutlineColor:Color[s] +GlowScale:float[s] +OutlinePulseTicks:int[s] +OutlineMin:float[s] +OutlineMax:float[s] +OutlineWidth:float[s] +OutlineCoreColor:Color[s] +CoreColor:Color[s] +ShowBladeDebug:bool[s] +PixelSize:float[s] +TrailLifeTicks:int[s] +TailLifeScale:float[s] +TrailRails:int[s] +TrailOpacity:float[s] +HitIntervalTicks:int[s] +DamagePerHit:int[s] +MaxSplinters:int[s] +LifeTicks:int[s] +CactusMaxSplinters:int[s] +CactusLifeTicks:int[s] +CellSize:int[s] +StyleCount:int[s] +SplinterScale:float[s] +StickShake:float[s] +StickDustCount:int[s] +TickDustCount:int[s] +BreakDustCount:int[s] +BreakDustSpeed:float[s] +WaitForNpcTicks:int[s]
**WoodenSwordWoods.cs** uses: WoodenSwordTuning
  struct WoodSpec
    +Column:int +MaxSplinters:int +LifeTicks:int +Core:Color +Mid:Color +Deep:Color
  static class WoodenSwordWoods
    +WoodCount:int[c] +ColumnOf(int)[s] +DustOf(int)[s] +Spec(int)[s]

### Content/Weapons/Melee/PreHardmode/Broadsword/ZombieArm/
**ZombieArmBladeProjectile.cs** uses: ChargedBladeProjectile, ChargedBladeTrailStyle, IChargedBladeTuning, OreSwordBladeTune, WoodenSwordFx, ZombieArmFx, ZombieArmPlayer, ZombieArmSweepTrailStyle, ZombieArmTuning
  class ZombieArmBladeProjectile : ChargedBladeProjectile
    +Texture:string[ov] #Tune:IChargedBladeTuning[ov] #ItemType:int[ov] #SpriteAsset:Asset<Texture2D>[ov] +OnSpawn(IEntitySource)[ov] +ReadyBurst() #TintSword(Color)[ov] #OwnerCharge(Player)[ov] #AddOwnerCharge(Player,float)[ov] #DrawsTrail:bool[ov] #CreateTrailStyle()[ov] #StabAvailable(Player)[ov] #OnStabImpacted(Player)[ov] #FxPlaySwing(Vector2,float)[ov] #FxSwingDust(Vector2,Vector2,float)[ov] #FxChargeHit(Vector2)[ov] #FxCharged(Vector2,Vector2)[ov] #FxPlayStabWindup(Vector2)[ov] #FxStabImpact(Vector2)[ov] #FxSparkle(Vector2,Vector2)[ov] #FxHitSpark(Vector2,float)[ov]
**ZombieArmFx.cs** uses: ZombieArmTuning
  static class ZombieArmFx
    +Slap(Vector2)[s] +Windup(Vector2)[s] +Lunge(Vector2,Vector2)[s] +Hold(Vector2,float,int)[s] +Release(Vector2,bool)[s] +Throw(Vector2,Vector2)[s] +ThrowImpact(Vector2,Vector2,float,float)[s] +Tired(Vector2)[s] +Clamp(Vector2,bool,bool)[s]
**ZombieArmGlobalItem.cs** uses: ReworkToggle
  class ZombieArmGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**ZombieArmGrabProjectile.cs** uses: CameraShake, CarriedNPC, Contact, HeldAim, HeldSwordPose, IChargedBladeTuning, IThrownNpcTuning, OreSwordBladeTune, PlayerPull, ReworkToggle, SegmentHit, Snarable, ThrownNPC, ZombieArmBladeProjectile, ZombieArmFx, ZombieArmPlayer, ZombieArmThrowTune, ZombieArmTuning
  class ZombieArmGrabProjectile : ModProjectile
    +Texture:string[ov] +CanDamage()[ov] +Active(int)[s] +TryStart(Player,IEntitySource,int,float)[s] +AI()[ov] +OnKill(int)[ov] +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +PreDraw(ref Color)[ov]
    enum ArmPhase
      {Windup, Lunge, Clamp, Hold, Lift, Retract}
    enum GripKind
      {None, Movable, Immovable}
**ZombieArmPlayer.cs** uses: ReworkToggle, ZombieArmBladeProjectile, ZombieArmFx, ZombieArmGrabProjectile, ZombieArmTuning
  class ZombieArmPlayer : ModPlayer
    +Cooldown:int +RefractoryTicks:int +TiredAmount:float +Fatigue:float +StartRefractory(int,float) +PostUpdate()[ov]
**ZombieArmSweepTrailStyle.cs** uses: ChargedBladeTrailStyle, OreSwordTuning, SweepFade, ZombieArmTuning
  class ZombieArmSweepTrailStyle : ChargedBladeTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +Fade:SweepFade[ov] +TailLifeScale:float[ov] +GetColor(float,float)[ov]
**ZombieArmThrowTune.cs** uses: IThrownNpcTuning, ZombieArmFx, ZombieArmTuning
  class ZombieArmThrowTune : IThrownNpcTuning
    +AiOffTicks:int +Gravity:float +MaxFall:float +ImpactReferenceSpeed:float +ImpactMinSpeed:float +ImpactCooldownTicks:int +ImpactDamageMultiplier:float +ImpactMaxMultiplier:float +ImpactShake:float +CollisionMinSpeed:float +CollisionPadding:float +CollisionVictimDamageMultiplier:float +CollisionThrownDamageMultiplier:float +CollisionKnockback:float +ImpactFx(Vector2,Vector2,float)
**ZombieArmTuning.cs**
  static class ZombieArmTuning
    +TrailCore:Color[s] +TrailMid:Color[s] +TrailDeep:Color[s] +MaxHoldTicks:int[s] +HoldMinTicks:int[s] +HoldAimEase:float[s] +HoldReachEase:float[s] +HoldMinReachPx:float[s] +HoldMaxReachPx:float[s] +HoldBreakPx:float[s] +HoldBreakTicks:int[s] +HoldShakePx:float[s] +TiredColor:Color[s] +TiredTint:float[s] +RefractoryMinTicks:int[s] +FatigueDecayTicks:int[s] +RefractoryTicksPerFatigue:int[s] +ThrowMinAimSpeed:float[s] +ThrowFullAimSpeed:float[s] +ThrowSpeedMemory:float[s] +ThrowSpeedMin:float[s] +ThrowSpeedMax:float[s] +ThrowAiOffTicks:int[s] +ThrowGravity:float[s] +ThrowMaxFall:float[s] +ThrowShake:float[s] +ImpactReferenceSpeed:float[s] +ImpactMinSpeed:float[s] +ImpactDamageMultiplier:float[s] +ImpactMaxMultiplier:float[s] +ImpactCooldownTicks:int[s] +ImpactShake:float[s] +CollisionMinSpeed:float[s] +CollisionPadding:float[s] +CollisionVictimDamageMultiplier:float[s] +CollisionThrownDamageMultiplier:float[s] +CollisionKnockback:float[s] +HoldGripAlongPx:float[s] +GripPullEase:float[s] +GrabNeedsLineOfSight:bool[s] +LiftHangPx:float[s] +LiftReelSpeedPx:float[s] +LiftAngleEase:float[s] +LiftMaxSpeedPx:float[s] +LiftStuckPx:float[s] +LiftStuckTicks:int[s] +LiftBlockGraceTicks:int[s] +LiftSnapPx:float[s] +LiftAimEase:float[s] +LiftFlipCos:float[s] +LiftThroughPlatforms:bool[s] +LiftMinReachPx:float[s] +SlapSoundVolume:float[s] +SlapPitchVariance:float[s] +SlapMaxInstances:int[s] +WindupTicks:int[s] +LungeTicks:int[s] +ClampTicks:int[s] +RetractTicks:int[s] +CooldownTicks:int[s] +WindupPullPx:float[s] +LungeReachPx:float[s] +GrabWidthPx:float[s] +GrabTipFraction:float[s] +GripMaxSize:float[s] +GrabShake:float[s] +ShowHitboxDebug:bool[s]

### Content/Weapons/Melee/PreHardmode/Flails/BallOHurt/
**BallOHurtBallProjectile.cs** uses: AfterimageTrail, BallOHurtFx, BallOHurtTuning, DetachedTrails, FlailTrailStyle, PixelTrail, RemoteHitTracker, Snarable
  class BallOHurtBallProjectile : ModProjectile
    +Texture:string[ov] +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +AI()[ov] +MakeRoom(int,int)[s] +Colliding(Rectangle,Rectangle)[ov] +CanDamage()[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
    enum Stage
      {Free, Hop, Return}
**BallOHurtFlailProjectile.cs** uses: BallOHurtBallProjectile, BallOHurtFx, BallOHurtTuning, FlailFx, FlailProjectile, FlailTuning, Phase
  class BallOHurtFlailProjectile : FlailProjectile
    +Texture:string[ov] #ItemType:int[ov] #Tuning:FlailTuning[ov] #Fx:FlailFx[ov] #SweepsPath:bool[ov] #HeadHidden:bool[ov] #BeginSpecial(Player)[ov] #UpdateSpecial(Player)[ov]
**BallOHurtFx.cs** uses: FlailFx
  class BallOHurtFx : FlailFx
    +Instance:BallOHurtFx[s] +ChargeGather(Vector2,int,float)[ov] +SpinEmbers(Vector2,Vector2,int,float)[ov] +TierComplete(Vector2,int)[ov] +ThrowWhoosh(Vector2,int)[ov] +ApexJingle(Vector2,int)[ov] +Caught(Vector2,int)[ov] +Fizzle(Vector2)[ov] +LockedChain(Vector2)[ov] +Mistimed(Vector2)[ov] +CatchHead(Vector2)[ov] +FlightDust(Vector2,Vector2,int)[ov] +SpecialLaunch(Vector2)[ov] +HitSparks(Vector2,int)[ov] +DrawLayers()[ov] +Detach(Vector2,Vector2) +TileBounce(Vector2) +Hop(Vector2,int) +Recall(Vector2)
**BallOHurtGlobalItem.cs** uses: BallOHurtFlailProjectile, FlailGlobalItem
  class BallOHurtGlobalItem : FlailGlobalItem
    #ItemType:int[ov] #ProjectileType:int[ov]
**BallOHurtTuning.cs** uses: FlailTuning
  class BallOHurtTuning : FlailTuning
    +Instance:BallOHurtTuning[s] +SpinOmegaEnd(int)[ov] +SpecialMinReach:float[ov] +SpecialMaxReach:float[ov] +SpecialPathDamageMultiplier:float[ov] +SpecialHangTicks:int[ov] +RetractSpeed:float[ov] +AfterimageTicks:int[ov] +TrailLifeTicks:int[ov] +MinReach:float[ov] +MaxReach:float[ov] +SpecialSpeed:float +BallSpeed:float +BallDamageMultiplier:float +BallHitCooldownTicks:int +BallBoxPx:float +FreeMaxTicks:int +ResyncTicks:int +MaxBalls:int +BallReturnSpeed:float +MaxHops:int +HopRangePx:float +ArriveRadiusPx:float +ReboundPx:float +HopMaxTicks:int +LightColor:Vector3[ov] +GlowColor(int)[ov] +HotColor(int)[ov] +ChainName:string[ov]

### Content/Weapons/Melee/PreHardmode/Flails/BlueMoon/
**BlueMoonBlastProjectile.cs** uses: BlueMoonFx, BlueMoonTuning, IceFx, RemoteHitTracker
  class BlueMoonBlastProjectile : ModProjectile
    +Texture:string[ov] +Colliding(Rectangle,Rectangle)[ov] +AI()[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PreDraw(ref Color)[ov]
**BlueMoonFlailProjectile.cs** uses: BlueMoonBlastProjectile, BlueMoonFx, BlueMoonTuning, FlailFx, FlailProjectile, FlailTuning, Phase
  class BlueMoonFlailProjectile : FlailProjectile
    +Texture:string[ov] #ItemType:int[ov] #Tuning:FlailTuning[ov] #Fx:FlailFx[ov] #SweepsPath:bool[ov] #BeginSpecial(Player)[ov] #UpdateSpecial(Player)[ov] #OnFlailHit(NPC,HitInfo,int)[ov]
**BlueMoonFx.cs** uses: FlailFx
  class BlueMoonFx : FlailFx
    +Instance:BlueMoonFx[s] +ChargeGather(Vector2,int,float)[ov] +SpinEmbers(Vector2,Vector2,int,float)[ov] +TierComplete(Vector2,int)[ov] +ThrowWhoosh(Vector2,int)[ov] +ApexJingle(Vector2,int)[ov] +Caught(Vector2,int)[ov] +Fizzle(Vector2)[ov] +LockedChain(Vector2)[ov] +Mistimed(Vector2)[ov] +CatchHead(Vector2)[ov] +FlightDust(Vector2,Vector2,int)[ov] +SpecialLaunch(Vector2)[ov] +HitSparks(Vector2,int)[ov] +DrawLayers()[ov] +WaterBlast(Vector2,float)
**BlueMoonGlobalItem.cs** uses: BlueMoonFlailProjectile, FlailGlobalItem
  class BlueMoonGlobalItem : FlailGlobalItem
    #ItemType:int[ov] #ProjectileType:int[ov]
**BlueMoonTuning.cs** uses: FlailTuning
  class BlueMoonTuning : FlailTuning
    +Instance:BlueMoonTuning[s] +ThrowSpeed(int)[ov] +SpinOmegaEnd(int)[ov] +SpecialMinReach:float[ov] +SpecialMaxReach:float[ov] +SpecialPathDamageMultiplier:float[ov] +SpecialHangTicks:int[ov] +RetractSpeed:float[ov] +TrailLifeTicks:int[ov] +MinReach:float[ov] +MaxReach:float[ov] +SpecialThrows:int +SpecialThrowTicks:int +SpecialRetargets:bool +SpecialHitCooldownTicks:int +BlastRadius:float +BlastDamageMultiplier:float +BlastKnockbackMultiplier:float +BlastLifeTicks:int +BlastWetTicks:int +LightColor:Vector3[ov] +GlowColor(int)[ov] +HotColor(int)[ov] +ChainName:string[ov]

### Content/Weapons/Melee/PreHardmode/Flails/ChainKnife/
**ChainKnifeFx.cs** uses: BurstRings, CameraShake, ChainKnifeTuning, DefaultBurstRingStyle, MetalSparkStyle, Sparks
  class ChainKnifeScrapeSparkStyle : MetalSparkStyle
    +Length:float[ov] +LifeTicks:int[ov]
  static class ChainKnifeFx
    +DrawOut(Vector2)[s] +Scrape(Vector2,Vector2,Vector2,int)[s] +ScrapeSound(Vector2,float)[s] +Clink(Vector2,float)[s] +Windup(Vector2)[s] +SpinWhoosh(Vector2,float)[s] +SpinStreak(Vector2,Vector2,float)[s] +Throw(Vector2,Vector2)[s] +Flight(Vector2,Vector2)[s] +Jerk(Vector2)[s] +Hit(Vector2,Vector2)[s] +TileSnap(Vector2)[s] +Unstick(Vector2,Vector2)[s] +Pull(Vector2)[s] +PullStreak(Vector2,Vector2)[s] +Latch(Vector2)[s] +Whip(Vector2)[s] +SnapOut(Vector2,Vector2)[s] +Reel(Vector2)[s] +Catch(Vector2)[s] +Glint(Vector2,int)[s]
**ChainKnifeGlobalItem.cs** uses: ReworkToggle
  class ChainKnifeGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov]
**ChainKnifePlayer.cs** uses: ChainKnifeProjectile, ReworkToggle
  class ChainKnifePlayer : ModPlayer
    +FindKnife(int)[s] +PostUpdate()[ov]
**ChainKnifeProjectile.Attack.cs** uses: ChainKnifeFx, ChainKnifeTuning, HeldAim, HeldSwordPose, PlayerPull, SegmentHit, VerletChain
  partial class ChainKnifeProjectile
    +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitPlayer(Player,HurtInfo)[ov] +CanHitNPC(NPC)[ov] +OnHitNPC(NPC,HitInfo,int)[ov]
    enum Phase
      {Idle, Windup, Flight, Fall, Reel, Latch}
**ChainKnifeProjectile.cs** uses: ChainKnifeFx, ChainKnifeTuning, IBehindBodyDrawer, IBehindHandDrawer, Phase, ReworkToggle, VerletChain, VerletChainSettings
  partial class ChainKnifeProjectile : ModProjectile, IBehindHandDrawer, IBehindBodyDrawer
    +Texture:string[ov] +CanDamage()[ov] +CanCutTiles()[ov] +ShouldUpdatePosition()[ov] +AI()[ov] +DrawBehind(int,List<int>,List<int>,List<int>,List<int>,List<int>)[ov] +PreDraw(ref Color)[ov] +AddBehindHandDrawData(ref PlayerDrawSet) +AddBehindBodyDrawData(ref PlayerDrawSet)
**ChainKnifeTuning.cs** uses: VerletChainSettings
  static class ChainKnifeTuning
    +IdleChainPx:float[s] +IdleArmDeg:float[s] +DrawOutTicks:int[s] +WindupTicks:int[s] +SpinMinDeg:float[s] +SpinRadiusPx:float[s] +SpinEndSpeed:float[s] +SpinCarryMax:float[s] +ArmLiftPart:float[s] +ArmSwingStart:float[s] +WindupArmDeg:float[s] +ArmWobbleDeg:float[s] +ArmFollow:float[s] +ReachPx:float[s] +ThrowSpeed:float[s] +ThrowGravity:float[s] +AimLift:float[s] +SpinHeadSettleTicks:float[s] +MaxFlightTicks:int[s] +JerkKeep:float[s] +TileBounce:float[s] +FallTicks:int[s] +FallDrag:float[s] +HitBounce:float[s] +HitHangTicks:int[s] +HitThicknessPx:float[s] +ReelStartSpeed:float[s] +ReelAccel:float[s] +ReelMaxSpeed:float[s] +ReelCarry:float[s] +FlightSlackPx:float[s] +AttackIterations:int[s] +FlightHeadTurn:float[s] +HookSpeed:float[s] +HookSpeedMax:float[s] +HookLift:float[s] +HookMinPx:float[s] +HookStreakTicks:int[s] +HookBuryPx:float[s] +HookDownMin:float[s] +HookArrivePx:float[s] +HookKeep:float[s] +SpinAimFollow:float[s] +LatchPauseTicks:int[s] +WhipWaveSpeed:float[s] +WhipMinTicks:int[s] +WhipWaveHeightPx:float[s] +WhipWaveWidthPx:float[s] +WhipArmBackDeg:float[s] +WhipArmThroughDeg:float[s] +SnapDamageMult:float[s] +SnapPopSpeed:float[s] +LatchBuryPx:float[s] +LatchBreakMult:float[s] +SlackPullInPx:float[s] +WaveAmplitudePx:float[s] +WaveLengthPx:float[s] +WaveWidthPx:float[s] +WaveSpeed:float[s] +WaveLifeTicks:int[s] +Gravity:float[s] +Damping:float[s] +HeadMass:float[s] +Iterations:int[s] +HeadBoxPx:int[s] +Friction:float[s] +WaterDamping:float[s] +ScrapeSpeed:float[s] +ScrapeSparksPerPx:float[s] +ScrapeSoundTicks:int[s] +ScrapeSparkLength:float[s] +ScrapeSparkLifeTicks:int[s] +ScrapeSparkMinSpeed:float[s] +ScrapeSparkMaxSpeed:float[s] +ScrapeSparkSpreadDegrees:float[s] +ScrapeSparkColor:Color[s] +LinkOverlapPx:float[s] +HeadRotationDeg:float[s] +HeadTurn:float[s] +HeadScale:float[s] +HeadAlignPx:float[s] +HeadAlignStrength:float[s] +ClinkSpeed:float[s] +Chain(float,bool)[s]

### Content/Weapons/Melee/PreHardmode/Flails/FlamingMace/
**FlamingMaceBlastProjectile.cs** uses: FlamingMaceFx, FlamingMaceTuning, IceFx, RemoteHitTracker
  class FlamingMaceBlastProjectile : ModProjectile
    +Texture:string[ov] +Colliding(Rectangle,Rectangle)[ov] +AI()[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PreDraw(ref Color)[ov]
**FlamingMaceFlailProjectile.cs** uses: FlailFx, FlailProjectile, FlailTuning, FlamingMaceBlastProjectile, FlamingMaceFx, FlamingMaceTrailStyle, FlamingMaceTuning, Phase, PixelTrailStyle
  class FlamingMaceFlailProjectile : FlailProjectile
    +Texture:string[ov] #ItemType:int[ov] #Tuning:FlailTuning[ov] #Fx:FlailFx[ov] #CreateTrailStyle(int)[ov] #SweepsPath:bool[ov] #BeginSpecial(Player)[ov] #UpdateSpecial(Player)[ov] #OnFlailHit(NPC,HitInfo,int)[ov]
**FlamingMaceFx.cs** uses: CameraShake, FlailFx, FlamingMaceTuning
  class FlamingMaceFx : FlailFx
    +Instance:FlamingMaceFx[s] +ChargeGather(Vector2,int,float)[ov] +SpinEmbers(Vector2,Vector2,int,float)[ov] +TierComplete(Vector2,int)[ov] +ThrowWhoosh(Vector2,int)[ov] +ApexJingle(Vector2,int)[ov] +Caught(Vector2,int)[ov] +Fizzle(Vector2)[ov] +LockedChain(Vector2)[ov] +Mistimed(Vector2)[ov] +CatchHead(Vector2)[ov] +FlightDust(Vector2,Vector2,int)[ov] +SpecialLaunch(Vector2)[ov] +HitSparks(Vector2,int)[ov] +DrawLayers()[ov] +FireBlast(Vector2,float)
**FlamingMaceGlobalItem.cs** uses: FlailGlobalItem, FlamingMaceFlailProjectile
  class FlamingMaceGlobalItem : FlailGlobalItem
    #ItemType:int[ov] #ProjectileType:int[ov]
**FlamingMaceTrailStyle.cs** uses: FlamingMaceTuning, PixelTrailStyle
  class FlamingMaceTrailStyle : PixelTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Layers:int[ov] +Jitter:float[ov] +GetWidth(int,float)[ov] +GetColor(int,float)[ov]
**FlamingMaceTuning.cs** uses: FlailTuning
  class FlamingMaceTuning : FlailTuning
    +Instance:FlamingMaceTuning[s] +MinReach:float[ov] +MaxReach:float[ov] +SpecialMinReach:float[ov] +SpecialMaxReach:float[ov] +SpecialPathDamageMultiplier:float[ov] +SpecialHangTicks:int[ov] +RetractSpeed:float[ov] +TrailLifeTicks:int[ov] +TrailWidth(int)[ov] +SpinOmegaStart(int)[ov] +SpinOmegaEnd(int)[ov] +AfterimageTicks:int[ov] +SpecialThrowSpeed:float +SpecialMinTicks:int +SpecialHitCooldownFraction:float +SpecialTrailLifeTicks:int +SpecialTrailJitter:float +BlastRadius:float +BlastDamageMultiplier:float +BlastKnockbackMultiplier:float +BlastLifeTicks:int +BlastBurnTicks:int +BlastShake:float +BurnTicks:int +LightColor:Vector3[ov] +GlowColor(int)[ov] +HotColor(int)[ov] +EmberColor:Color +ChainName:string[ov]

### Content/Weapons/Melee/PreHardmode/Flails/Mace/
**MaceFlailProjectile.cs** uses: FlailFx, FlailProjectile, FlailTuning, MaceFx, MaceShrapnelProjectile, MaceTuning, Phase
  class MaceFlailProjectile : FlailProjectile
    +Texture:string[ov] #ItemType:int[ov] #Tuning:FlailTuning[ov] #Fx:FlailFx[ov] #SweepsPath:bool[ov] #HeadHidden:bool[ov] #BeginSpecial(Player)[ov] #UpdateSpecial(Player)[ov] #OnFlailHit(NPC,HitInfo,int)[ov]
**MaceFx.cs** uses: CameraShake, FlailFx
  class MaceFx : FlailFx
    +Instance:MaceFx[s] +ChargeGather(Vector2,int,float)[ov] +SpinEmbers(Vector2,Vector2,int,float)[ov] +TierComplete(Vector2,int)[ov] +ThrowWhoosh(Vector2,int)[ov] +ApexJingle(Vector2,int)[ov] +Caught(Vector2,int)[ov] +Fizzle(Vector2)[ov] +LockedChain(Vector2)[ov] +Mistimed(Vector2)[ov] +CatchHead(Vector2)[ov] +FlightDust(Vector2,Vector2,int)[ov] +SpecialLaunch(Vector2)[ov] +HitSparks(Vector2,int)[ov] +DrawLayers()[ov] +Explosion(Vector2) +ShardFlight(Vector2,Vector2) +ShardHit(Vector2) +ShardBounce(Vector2,float) +ShardBreak(Vector2)
**MaceGlobalItem.cs** uses: FlailGlobalItem, MaceFlailProjectile
  class MaceGlobalItem : FlailGlobalItem
    #ItemType:int[ov] #ProjectileType:int[ov]
**MaceShrapnelProjectile.cs** uses: DetachedTrails, MaceFx, MaceTuning, PixelTrail, PixelTrailStyle, RemoteHitTracker
  class MaceShrapnelProjectile : ModProjectile
    +Texture:string[ov] +Load()[ov] +Unload()[ov] +CanHitNPC(NPC)[ov] +AI()[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnTileCollide(Vector2)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
  class MaceShardTrailStyle : PixelTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Layers:int[ov] +GetWidth(int,float)[ov] +GetColor(int,float)[ov]
**MaceTuning.cs** uses: FlailTuning
  class MaceTuning : FlailTuning
    +Instance:MaceTuning[s] +TrailWidth(int)[ov] +SpinOmegaStart(int)[ov] +SpinOmegaEnd(int)[ov] +MinReach:float[ov] +MaxReach:float[ov] +RetractSpeed:float[ov] +TrailLifeTicks:int[ov] +AfterimageTicks:int[ov] +TierDamageMultiplier(int)[ov] +SpecialPathDamageMultiplier:float[ov] +ShardDamageMultiplier:float +ShardKnockbackMultiplier:float +SpecialMinReach:float[ov] +SpecialMaxReach:float[ov] +SpecialHangTicks:int[ov] +SpecialSpeed:float +SpecialMinTicks:int +ShardColumns:int +ShardRows:int +ShardLaunchSpeedMin:float +ShardLaunchSpeedMax:float +ShardLaunchUp:float +ShardGravity:float +ShardMaxFallSpeed:float +ShardAirDrag:float +ShardBounceDamp:float +ShardRestSpeed:float +ShardGroundFriction:float +ShardSpin:float +ShardPierce:int +ShardLifeTicks:int +ShardGraceTicks:int +ShardBoxPx:float +ShardTrailWidth:float +ShardTrailLifeTicks:int +ShardTrailMinSpeed:float +LightColor:Vector3[ov] +GlowColor(int)[ov] +HotColor(int)[ov] +ChainName:string[ov]

### Content/Weapons/Melee/PreHardmode/Flails/Meatball/
**MeatballFlailProjectile.cs** uses: Contact, FlailFx, FlailProjectile, FlailTuning, MeatballFx, MeatballHeadProjectile, MeatballPlayer, MeatballSwedish, MeatballTuning, Phase, Snarable
  class MeatballFlailProjectile : FlailProjectile
    +Texture:string[ov] #ItemType:int[ov] #Tuning:FlailTuning[ov] #Fx:FlailFx[ov] #SweepsPath:bool[ov] #HeadHidden:bool[ov] #RestartsOnHold:bool[ov] #HeadTextureOverride()[ov] #ChainTextureOverride()[ov] #BeginSpecial(Player)[ov] #UpdateSpecial(Player)[ov]
**MeatballFx.cs** uses: CameraShake, FlailFx, MeatballBloodStyle, MeatballSwedish, MeatballTuning, MetaballLayer, MetaballLayers
  class MeatballFx : FlailFx
    +Instance:MeatballFx[s] +ChargeGather(Vector2,int,float)[ov] +SpinEmbers(Vector2,Vector2,int,float)[ov] +TierComplete(Vector2,int)[ov] +ThrowWhoosh(Vector2,int)[ov] +ApexJingle(Vector2,int)[ov] +Caught(Vector2,int)[ov] +Fizzle(Vector2)[ov] +LockedChain(Vector2)[ov] +Mistimed(Vector2)[ov] +CatchHead(Vector2)[ov] +FlightDust(Vector2,Vector2,int)[ov] +SpecialLaunch(Vector2)[ov] +HitSparks(Vector2,int)[ov] +DrawLayers()[ov] +Detach(Vector2,Vector2) +BallFlight(Vector2,Vector2) +Attach(Vector2) +Beat(Vector2,float) +Drip(Vector2) +Explode(Vector2,float)
**MeatballGlobalItem.cs** uses: FlailGlobalItem, MeatballFlailProjectile, MeatballPlayer, MeatballSwedish
  class MeatballGlobalItem : FlailGlobalItem
    #ItemType:int[ov] #ProjectileType:int[ov] +CanUseItem(Item,Player)[ov] +Unload()[ov] +PreDrawInInventory(Item,SpriteBatch,Vector2,Rectangle,Color,Color,Vector2,float)[ov] +PreDrawInWorld(Item,SpriteBatch,Color,Color,ref float,ref float,int)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**MeatballHeadProjectile.cs** uses: AreaEffect, Contact, DetachedTrails, FlailTrailStyle, MeatballFx, MeatballSwedish, MeatballTuning, PixelTrail, Snarable
  class MeatballHeadProjectile : ModProjectile
    +Texture:string[ov] +AI()[ov] +MakeRoom(int,int)[s] +SpawnStuck(IEntitySource,NPC,Vector2,Vector2,int,float,int)[s] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
    enum Phase
      {Flying, Attached, Spent}
**MeatballPlayer.cs**
  class MeatballPlayer : ModPlayer
    +RegrowTicks:int +PostUpdate()[ov]
**MeatballStyles.cs** uses: MeatballTuning, MetaballStyle
  class MeatballBloodStyle : MetaballStyle
    +Grid:float[ov] +Merge:float[ov] +OutlineWidth:float[ov] +Bands:int[ov] +GlowStrength:float[ov] +MaxParticles:int[ov] +DrawInProjectile:bool[ov] +Rise:float[ov] +Drag:float[ov] +SizeOverLife(float)[ov] +HeatOverLife(float)[ov] +GetFill(float)[ov] +GetOutline()[ov] +GetGlow()[ov]
**MeatballSwedish.cs** uses: EasterEgg
  static class MeatballSwedish
    +Active:bool[s] +Texture(string,ref Asset<Texture2D>,ref bool)[s]
**MeatballTuning.cs** uses: FlailTuning, MeatballSwedish
  class MeatballTuning : FlailTuning
    +Instance:MeatballTuning[s] +SpinOmegaEnd(int)[ov] +SpecialMinReach:float[ov] +SpecialMaxReach:float[ov] +SpecialPathDamageMultiplier:float[ov] +SpecialHangTicks:int[ov] +RetractSpeed:float[ov] +TrailLifeTicks:int[ov] +MinReach:float[ov] +MaxReach:float[ov] +SpecialSpeed:float +RegrowTicks:int +BallSpeed:float +BallRangePx:float +BallGravity:float +BallMaxFall:float +BallMaxLifeTicks:int +BallHitRadius:float +MaxBalls:int +ImpactDamageMultiplier:float +ImpactKnockbackMultiplier:float +FuseTicks:int +PulsePeriodStart:float +PulsePeriodEnd:float +PulseCurve:float +SwellMax:float +PulseSwell:float +ShakePx:float +DripChanceStart:int +DripChanceEnd:int +BlastRadius:float +BlastDamageMultiplier:float +BlastKnockback:float +BleedTicks:int +ExplosionShake:float +SpentLingerTicks:int +ExplosionCores:int +ExplosionCoreSizeMin:float +ExplosionCoreSizeMax:float +ExplosionCoreSpeed:float +ExplosionDroplets:int +ExplosionSpeedMin:float +ExplosionSpeedMax:float +ExplosionDropMin:float +ExplosionDropMax:float +BloodMerge:float +BloodGravity:float +BloodDrag:float +BloodHeat:float +BloodGlow:float +BloodFill(float) +LightColor:Vector3[ov] +GlowColor(int)[ov] +HotColor(int)[ov] +SmokeTint:Color +SwellTint:Color +TintLight(Vector3)[ov] +ChainName:string[ov]

### Content/Weapons/Melee/PreHardmode/Flails/Sunfury/
**SunfuryBlastProjectile.cs** uses: IceFx, PixelLine, RemoteHitTracker, SunfuryFx, SunfuryTuning
  class SunfuryBlastProjectile : ModProjectile
    +Texture:string[ov] +Colliding(Rectangle,Rectangle)[ov] +AI()[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PreDraw(ref Color)[ov]
**SunfuryFlailFx.cs** uses: FlailFx, SunfuryFx
  class SunfuryFlailFx : FlailFx
    +ChargeGather(Vector2,int,float)[ov] +SpinEmbers(Vector2,Vector2,int,float)[ov] +TierComplete(Vector2,int)[ov] +ThrowWhoosh(Vector2,int)[ov] +ApexJingle(Vector2,int)[ov] +Caught(Vector2,int)[ov] +Fizzle(Vector2)[ov] +LockedChain(Vector2)[ov] +Mistimed(Vector2)[ov] +CatchHead(Vector2)[ov] +FlightDust(Vector2,Vector2,int)[ov] +SpecialLaunch(Vector2)[ov] +HitSparks(Vector2,int)[ov] +DrawLayers()[ov]
**SunfuryFlailProjectile.cs** uses: FlailFx, FlailProjectile, FlailTuning, PixelTrailStyle, SunfuryBlastProjectile, SunfuryFlailFx, SunfuryFlailTuning, SunfuryFx, SunfuryTrailStyle, SunfuryTuning
  class SunfuryFlailProjectile : FlailProjectile
    +Texture:string[ov] #ItemType:int[ov] #CreateTrailStyle(int)[ov] #BeginSpecial(Player)[ov] #UpdateSpecial(Player)[ov] #OnFlailHit(NPC,HitInfo,int)[ov]
**SunfuryFlailTuning.cs** uses: FlailTuning, SunfuryTuning
  class SunfuryFlailTuning : FlailTuning
    +ChargeTicks(int)[ov] +MinReach:float[ov] +MaxReach:float[ov] +EllipseWidthRatio:float[ov] +ThrowSpeed(int)[ov] +ReleaseBlendTicks:int[ov] +MinHalfTicks:int[ov] +TierDamageMultiplier(int)[ov] +HitCooldownTicks:int[ov] +SpinHitPeriodFraction:float[ov] +SpinDamageMultiplier(int)[ov] +HeadSize:float[ov] +SpinRadiusMin:float[ov] +SpinRadiusMax:float[ov] +SpinRadiusSmoothing:float[ov] +SpinOmegaStart(int)[ov] +SpinOmegaEnd(int)[ov] +SpecialMinReach:float[ov] +SpecialMaxReach:float[ov] +SpecialPathDamageMultiplier:float[ov] +SpecialHangTicks:int[ov] +RetractSpeed:float[ov] +CatchDistance:float[ov] +FailRetractSpeed:float[ov] +PixelSize:float[ov] +TrailLifeTicks:int[ov] +TrailWidth(int)[ov] +TrailJitter:float[ov] +AfterimageTicks:int[ov] +FlashTicks:int[ov] +LightColor:Vector3[ov] +GlowColor(int)[ov] +HotColor(int)[ov] +ChainName:string[ov]
**SunfuryFx.cs** uses: CameraShake, MetaballLayer, MetaballLayers, SunfuryBurstStyle, SunfuryTuning
  static class SunfuryFx
    +ChargeGather(Vector2,int,float)[s] +SpinEmbers(Vector2,Vector2,int,float)[s] +TierComplete(Vector2,int)[s] +ThrowWhoosh(Vector2,int)[s] +ApexJingle(Vector2,int)[s] +Caught(Vector2,int)[s] +Fizzle(Vector2)[s] +LockedChain(Vector2)[s] +Mistimed(Vector2)[s] +CatchHead(Vector2)[s] +FlightDust(Vector2,Vector2,int)[s] +SpecialLaunch(Vector2)[s] +HitSparks(Vector2,int)[s] +SunBlast(Vector2,float)[s] +DrawLayers()[s] +DrawDisc(Vector2,float,Color,float)[s]
**SunfuryGlobalItem.cs** uses: FlailGlobalItem, SunfuryFlailProjectile
  class SunfuryGlobalItem : FlailGlobalItem
    #ItemType:int[ov] #ProjectileType:int[ov]
**SunfuryStyles.cs** uses: MetaballStyle, SunfuryTuning
  class SunfuryBurstStyle : MetaballStyle
    +Grid:float[ov] +Merge:float[ov] +OutlineWidth:float[ov] +Bands:int[ov] +GlowStrength:float[ov] +MaxParticles:int[ov] +DrawInProjectile:bool[ov] +Rise:float[ov] +Drag:float[ov] +SizeOverLife(float)[ov] +HeatOverLife(float)[ov] +GetFill(float)[ov] +GetOutline()[ov] +GetGlow()[ov]
**SunfuryTrail.cs** uses: PixelTrailStyle, SunfuryTuning
  class SunfuryTrailStyle : PixelTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Layers:int[ov] +Jitter:float[ov] +GetWidth(int,float)[ov] +GetColor(int,float)[ov]
**SunfuryTuning.cs**
  static class SunfuryTuning
    +ChargeTicks(int)[s] +MinReach:float[s] +MaxReach:float[s] +EllipseWidthRatio:float[s] +ThrowSpeed(int)[s] +ReleaseBlendTicks:int[s] +MinHalfTicks:int[s] +TierDamageMultiplier(int)[s] +HitCooldownTicks:int[s] +SpinHitPeriodFraction:float[s] +SpinDamageMultiplier(int)[s] +HeadSize:float[s] +BurnTicks:int[s] +SpinRadiusMin:float[s] +SpinRadiusMax:float[s] +SpinRadiusSmoothing:float[s] +SpinOmegaStart(int)[s] +SpinOmegaEnd(int)[s] +SpecialSpeed:float[s] +SpecialMinReach:float[s] +SpecialMaxReach:float[s] +SpecialStopsOnTiles:bool[s] +SpecialPathDamageMultiplier:float[s] +SpecialHangTicks:int[s] +RetractSpeed:float[s] +CatchDistance:float[s] +FailRetractSpeed:float[s] +BlastRadius:float[s] +BlastDamageMultiplier:float[s] +BlastKnockbackMultiplier:float[s] +BlastLifeTicks:int[s] +BlastBurnTicks:int[s] +ShakeStrength:float[s] +PixelSize:float[s] +TrailLifeTicks:int[s] +TrailWidth(int)[s] +TrailJitter:float[s] +AfterimageTicks:int[s] +FlashTicks:int[s] +GlowColor(int)[s] +HotColor(int)[s] +ChainName:string[s] +FireMerge:float[s] +FireGlow:float[s] +FireGravity:float[s] +FireDrag:float[s] +FireHeat:float[s] +FireOutline:Color[s] +FireFill(float)[s] +CompleteDroplets(int)[s] +CompleteSpeed(int)[s] +CompleteDropSize(int)[s] +CompleteCoreSize(int)[s] +SunCores:int[s] +SunCoreSizeMin:float[s] +SunCoreSizeMax:float[s] +SunCoreSpeed:float[s] +SunDroplets:int[s] +SunSpeedMin:float[s] +SunSpeedMax:float[s] +SunDropMin:float[s] +SunDropMax:float[s]

### Content/Weapons/Melee/PreHardmode/Shortsword/Gladius/
**GladiusArt.cs** uses: PremultipliedTexture
  class GladiusArt : ModSystem
    +Folder:string[s] +Highlight() +Javelin() +JavelinHighlight() +Cloth() +Unload()[ov]
**GladiusFlareStyle.cs** uses: FlareParticleStyle, GladiusTuning
  class GladiusFlareStyle : FlareParticleStyle
    +AssetPath:string[ov] +LifeTicks:int[ov] +PeakScale:float[ov] +GrowFraction:float[ov] +SpinMin:float[ov] +SpinMax:float[ov] +Opacity:float[ov] +Light:float[ov] +MaxParticles:int[ov]
  class GladiusTipFlareStyle : GladiusFlareStyle
    +PeakScale:float[ov] +FadeStart:float[ov] +GrowPower:float[ov] +SpinMin:float[ov] +SpinMax:float[ov]
**GladiusFx.cs** uses: CameraShake, DetachedFlares, FlareParticleSet, GladiusFlareStyle, GladiusTipFlareStyle, GladiusTuning, ThrustFx
  static class GladiusFx
    +SpawnSound(Vector2)[s] +TipFlare(Vector2)[s] +FlareTick(Vector2,int)[s] +StabStart(Vector2,Vector2,float)[s] +RiseTick(Vector2,Vector2)[s] +HitFlare(Vector2)[s] +DrawTipHighlight(Texture2D,Vector2,Vector2,float,int,bool)[s]
**GladiusGlobalItem.cs** uses: GladiusThrustProjectile, HeldAim, OreShortswordTuning, ReworkToggle, ThrustPlayer
  class GladiusGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov]
**GladiusJavelinProjectile.cs** uses: ClothQuad, Contact, FlareParticleSet, GladiusArt, GladiusFx, GladiusTuning, OreSwordFx, RemoteHitTracker, SegmentHit
  class GladiusJavelinProjectile : ModProjectile
    +Texture:string[ov] +DrawBehind(int,List<int>,List<int>,List<int>,List<int>,List<int>)[ov] +AI()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PreDraw(ref Color)[ov]
**GladiusPlayer.cs** uses: GladiusJavelinProjectile, GladiusTuning, TileProbe
  class GladiusPlayer : ModPlayer
    +Stabs:int +CountStab(NPC,Projectile)
**GladiusThrustProjectile.cs** uses: Contact, DetachedFlares, FlareParticleSet, GladiusArt, GladiusPlayer, GladiusTuning, HeldSpearProjectile, MetalSparks, OreShortswordFx, OreShortswordTuning, OreSwordFlareStyle, OreSwordFx, OreSwordTuning, ThrustChain, ThrustPalette
  class GladiusThrustProjectile : HeldSpearProjectile
    +Texture:string[ov] #ItemType:int[ov] #Chain:ThrustChain[ov] #Reach:float[ov] #Palette:ThrustPalette[ov] #SpearScale:float[ov] #GripFraction:float[ov] #HitWidth:float[ov] #TrailLifeTicks:int[ov] #TrailRails:int[ov] #TrailOpacity:float[ov] #PixelSize:float[ov] #HitStartFraction:float[ov] #HitLengthFraction:float[ov] #DebugHitbox:bool[ov] #SpriteAsset:Asset<Texture2D>[ov] +AI()[ov] #ShouldContinue(int)[ov] #OnTipHit(NPC,HitInfo,int)[ov] #FxHit(Vector2,NPC)[ov] #DrawOverSprite(Color)[ov] +OnKill(int)[ov]
**GladiusTuning.cs** uses: ThrustChain, ThrustTimeline
  static class GladiusTuning
    +Stabs:int[s] +WindupTicks:int[s] +ThrustTicks:int[s] +HoldTicks:int[s] +RecoverTicks:int[s] +StabDistance:float[s] +RetractDistance:float[s] +PullBack:float[s] +EasePower:float[s] +GapTicks:int[s] +SpreadDeg:float[s] +CooldownTicks:int[s] +HitWidth:float[s] +HitStart:float[s] +HitEnd:float[s] +ShowHitbox:bool[s] +Tint:Color[s] +Chain:ThrustChain[s] +StabsPerJavelin:int[s] +MaxGroundDistance:float[s] +JavelinDamageMultiplier:float[s] +JavelinKnockback:float[s] +JavelinHitWidth:float[s] +FirstStabDelayTicks:int[s] +RiseTicks:int[s] +SettleTicks:int[s] +LifeTicks:int[s] +SinkTicks:int[s] +NearbyRange:float[s] +NearbyHeight:float[s] +RestabDelayTicks:int[s] +RetractTicks:int[s] +BuriedTicks:int[s] +RestabShakeStrength:float[s] +JavelinLength:float[s] +PlantedFraction:float[s] +Overshoot:float[s] +StartBuried:float[s] +RetractedFraction:float[s] +RisePower:float[s] +TiltDeg:float[s] +LeanDeg:float[s] +WobbleDeg:float[s] +WobbleCycles:float[s] +DrawBehindTiles:bool[s] +HighlightTicks:int[s] +HighlightFadePower:float[s] +HighlightScaleStart:float[s] +HighlightScaleEnd:float[s] +HighlightOpacity:float[s] +HighlightTint:float[s] +HighlightAdditive:bool[s] +FlareLifeTicks:int[s] +FlarePeakScale:float[s] +FlareGrowFraction:float[s] +FlareSpinMin:float[s] +FlareSpinMax:float[s] +FlareOpacity:float[s] +FlareLight:float[s] +FlareMax:int[s] +JavelinHitFlare:bool[s] +TipFlarePeakScale:float[s] +TipFlareGrowPower:float[s] +TipFlareFadeStart:float[s] +TipFlareSpinMin:float[s] +TipFlareSpinMax:float[s] +ClothSize:float[s] +ClothAnchor:float[s] +ClothSide:int[s] +ClothSpeed:float[s] +ClothFarSpeed:float[s] +ClothFarPhase:float[s] +ClothNearAmplitude:float[s] +ClothWindBias:float[s] +ClothIdleAmplitude:float[s] +ClothStabAmplitude:float[s] +ClothDrag:float[s] +ShakeStrength:float[s] +ShakeFrames:int[s] +DebrisDust:int[s]

### Content/Weapons/Melee/PreHardmode/Shortsword/OreShortswords/
**OreShortswordFx.cs** uses: OreShortswordMetals, OreShortswordTuning, SpearPose
  static class OreShortswordFx
    +HighlightPath:string[s] +DrawHighlight(Texture2D,Vector2,float,int,float,int,int)[s] +DrawHighlight(Texture2D,Vector2,float,int,float,int,Color)[s]
**OreShortswordGlobalItem.cs** uses: HeldAim, OreShortswordMetals, OreShortswordThrustProjectile, OreShortswordTuning, ReworkToggle, ThrustPlayer
  class OreShortswordGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov]
**OreShortswordHighlightArt.cs** uses: OreShortswordFx, PremultipliedTexture
  class OreShortswordHighlightArt : ModSystem
    +Texture() +Unload()[ov]
**OreShortswordMetals.cs** uses: OreSpec, OreSwordMetals
  static class OreShortswordMetals
    +MetalCount:int[c] +ColumnOf(int)[s] +ItemOf(int)[s] +Spec(int)[s]
**OreShortswordThrustProjectile.cs** uses: AfterimageTrail, Contact, DetachedFlares, DetachedTrails, FlareParticleSet, HeldSpearProjectile, MetalSparks, Mode, OreShortswordFx, OreShortswordHighlightArt, OreShortswordMetals, OreShortswordTuning, OreSpec, OreSwordFlareStyle, OreSwordFx, OreSwordTuning, SpearPose, ThrustChain, ThrustPalette
  class OreShortswordThrustProjectile : HeldSpearProjectile
    +Texture:string[ov] #ItemType:int[ov] #Chain:ThrustChain[ov] #Reach:float[ov] #Palette:ThrustPalette[ov] #SpearScale:float[ov] #GripFraction:float[ov] #HitWidth:float[ov] #TrailLifeTicks:int[ov] #TrailRails:int[ov] #TrailOpacity:float[ov] #PixelSize:float[ov] #HitStartFraction:float[ov] #HitLengthFraction:float[ov] #DebugHitbox:bool[ov] #SpriteAsset:Asset<Texture2D>[ov] +AI()[ov] +PreDraw(ref Color)[ov] #FxHit(Vector2,NPC)[ov] #DrawOverSprite(Color)[ov] +OnKill(int)[ov]
**OreShortswordTuning.cs** uses: ThrustChain, ThrustPalette, ThrustTimeline
  static class OreShortswordTuning
    +DamageMultiplier:float[s] +HitWidth:float[s] +HitStartScale:float[s] +HitLengthScale:float[s] +ShowHitbox:bool[s] +CopperTinStabs:int[s] +IronLeadStabs:int[s] +SilverTungstenStabs:int[s] +GoldPlatinumStabs:int[s] +WindupTicks:int[s] +ThrustTicks:int[s] +HoldTicks:int[s] +RecoverTicks:int[s] +PullBack:float[s] +EasePower:float[s] +GapTicks:int[s] +SpreadDeg:float[s] +CooldownTicks:int[s] +Reach:float[s] +SwordScale:float[s] +GripFraction:float[s] +PixelSize:float[s] +Palette:ThrustPalette[s] +HighlightTicks:int[s] +HighlightFadePower:float[s] +HighlightScaleStart:float[s] +HighlightScaleEnd:float[s] +HighlightTint:float[s] +HighlightOpacity:float[s] +HighlightAdditive:bool[s] +AfterimagesEnabled:bool[s] +AfterimageLifeTicks:int[s] +AfterimageOpacity:float[s] +AfterimageTint:float[s] +AfterimageAdditive:bool[s] +StabsOf(int)[s] +Chain(int)[s]

### Content/Weapons/Melee/PreHardmode/Shortsword/Ruler/
**RulerArt.cs** uses: PremultipliedTexture, RulerFx
  class RulerArt : ModSystem
    +Highlight() +Sections() +Unload()[ov]
**RulerFragmentProjectile.cs** uses: RemoteHitTracker, RulerFx, RulerTuning
  class RulerFragmentProjectile : ModProjectile
    +Texture:string[ov] +Load()[ov] +Unload()[ov] +CanHitNPC(NPC)[ov] +AI()[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnTileCollide(Vector2)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**RulerFx.cs** uses: RulerTuning
  static class RulerFx
    +Folder:string[s] +SectionsPath:string[s] +HighlightPath:string[s] +FragmentPath:string[s] +LengthOf(int)[s] +BodyCenter(int)[s] +DrawRuler(Texture2D,Vector2,Vector2,int,float,int,Color,float)[s] +DrawHighlight(Texture2D,Vector2,Vector2,int,float,int)[s] +Grow(Vector2,Vector2,int)[s] +Break(Vector2)[s] +FragmentLand(Vector2,float)[s] +FragmentHit(Vector2)[s] +FragmentBreak(Vector2)[s]
**RulerGlobalItem.cs** uses: HeldAim, ReworkToggle, RulerPlayer, RulerThrustProjectile, RulerTuning, ThrustPlayer
  class RulerGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov]
**RulerPlayer.cs** uses: ReworkToggle, RulerFragmentProjectile, RulerThrustProjectile, RulerTuning
  class RulerPlayer : ModPlayer
    +Sections:int +Hits:int +Initialize()[ov] +UpdateDead()[ov] +AddHit() +OnHurt(HurtInfo)[ov]
**RulerThrustProjectile.cs** uses: HeldSpearProjectile, Mode, RulerArt, RulerFx, RulerPlayer, RulerTuning, ThrustChain, ThrustPalette
  class RulerThrustProjectile : HeldSpearProjectile
    +Sections:int #ItemType:int[ov] #Chain:ThrustChain[ov] #Reach:float[ov] #Palette:ThrustPalette[ov] #SpearScale:float[ov] #GripFraction:float[ov] #HitWidth:float[ov] #TrailLifeTicks:int[ov] #TrailRails:int[ov] #TrailOpacity:float[ov] #HitStartFraction:float[ov] #HitLengthFraction:float[ov] #DebugHitbox:bool[ov] #TipLight:float[ov] #ShouldContinue(int)[ov] #ShaftLength()[ov] +SectionCenter(int) +SetSections(int) +AI()[ov] #OnStrikeStart(int)[ov] #OnTipHit(NPC,HitInfo,int)[ov] #FxHit(Vector2,NPC)[ov] #DrawSpearSprite(Color,float)[ov] #DrawOverSprite(Color)[ov] +OnKill(int)[ov]
**RulerTuning.cs** uses: ThrustChain, ThrustPalette, ThrustTimeline
  static class RulerTuning
    +DamageMultiplier:float[s] +HitWidth:float[s] +HitStartScale:float[s] +HitLengthScale:float[s] +ShowHitbox:bool[s] +Stabs:int[s] +WindupTicks:int[s] +ThrustTicks:int[s] +HoldTicks:int[s] +RecoverTicks:int[s] +PullBack:float[s] +EasePower:float[s] +GapTicks:int[s] +SpreadDeg:float[s] +CooldownTicks:int[s] +Reach:float[s] +RulerScale:float[s] +GripPixels:float[s] +ArtWidth:int[s] +CapHeight:int[s] +BodyHeight:int[s] +BottomHeight:int[s] +FallbackEnd:Color[s] +FallbackBody:Color[s] +StartSections:int[s] +MinSections:int[s] +MaxSections:int[s] +HitsPerSection:int[s] +ResetOnDeath:bool[s] +GrowFlashTicks:int[s] +GrowFlashOpacity:float[s] +GrowSoundVolume:float[s] +GrowPitchStart:float[s] +GrowPitchStep:float[s] +GrowSparkles:int[s] +GrowChips:int[s] +BreakSections:int[s] +BreakOnlyWhileHeld:bool[s] +BreakChips:int[s] +BreakSoundVolume:float[s] +BreakSoundPitch:float[s] +FragmentDamageMultiplier:float[s] +FragmentKnockback:float[s] +FragmentHitCooldownTicks:int[s] +FragmentHurtsWhileFalling:bool[s] +FragmentLifeTicks:int[s] +FragmentLifeVariance:int[s] +FragmentBlinkTicks:int[s] +FragmentMaxPerPlayer:int[s] +FragmentStyles:int[s] +FragmentCellSize:int[s] +FragmentBoxPx:int[s] +FragmentLaunchSideMin:float[s] +FragmentLaunchSideMax:float[s] +FragmentLaunchUpMin:float[s] +FragmentLaunchUpMax:float[s] +FragmentGravity:float[s] +FragmentMaxFallSpeed:float[s] +FragmentAirDrag:float[s] +FragmentSpin:float[s] +FragmentBounceDamp:float[s] +FragmentRestSpeed:float[s] +FragmentGroundFriction:float[s] +FragmentSettle:float[s] +FragmentHitChips:int[s] +FragmentBreakChips:int[s] +FallbackFragment:Color[s] +ChipDust:int[s] +SparkleDust:int[s] +GrowSound:SoundStyle[s] +BreakSound:SoundStyle[s] +FragmentBreakSound:SoundStyle[s] +FragmentBreakSoundVolume:float[s] +FragmentBreakSoundPitch:float[s] +Palette:ThrustPalette[s] +FlareColor:Color[s] +HighlightArtAngleDeg:float[s] +HighlightOffset:float[s] +HighlightTicks:int[s] +HighlightFadePower:float[s] +HighlightScaleStart:float[s] +HighlightScaleEnd:float[s] +HighlightColor:Color[s] +HighlightOpacity:float[s] +HighlightAdditive:bool[s] +Chain()[s]

### Content/Weapons/Melee/PreHardmode/Shortsword/TragicUmbrella/
**TragicUmbrellaGlobalItem.cs** uses: ReworkToggle, UmbrellaPlayer
  class TragicUmbrellaGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**TragicUmbrellaHeldProjectile.cs** uses: TragicUmbrellaTuning, UmbrellaProjectile, UmbrellaTuning
  class TragicUmbrellaHeldProjectile : UmbrellaProjectile
    +SharedTune:TragicUmbrellaTuning[s] +Tune:UmbrellaTuning[ov] +ItemType:int[ov] #ClosedHeadPath:string[ov] #OpenHeadPath:string[ov] #BrokenHeadPath:string[ov] #ClosedStickPath:string[ov] #OpenStickPath:string[ov]
**TragicUmbrellaTombProjectile.cs** uses: DetachedTrails, PixelTrail, TragicUmbrellaHeldProjectile, TragicUmbrellaTuning, UmbrellaFx, UmbrellaTrailStyle
  class TragicUmbrellaTombProjectile : ModProjectile
    +Styles:int[s] +Texture:string[ov] +AI()[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnTileCollide(Vector2)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**TragicUmbrellaTuning.cs** uses: UmbrellaTuning
  class TragicUmbrellaTuning : UmbrellaTuning
    +TombDamageMult:float[v] +TombPierce:int[v] +TombHitCooldown:int[v] +TombShotDamageMult:float[v] +TombShotChance:float[v] +TombShotSpeed:float[v] +OpenKnockbackMult:float[ov] +DeflectCapacity:int[ov] +GripPoint:Vector2[ov] +HeadPivot:Vector2[ov] +TombSize:int[v] +TombSpeedMult:float[v] +TombLift:float[v] +TombGravity:float[v] +TombMaxFall:float[v] +TombBounce:float[v] +TombWallBounce:float[v] +TombRollFriction:float[v] +TombLifeTicks:int[v] +OpenDust:int[ov] +SparkColor:Color[ov] +TrailColor:Color[ov] +TrailWidth:float[ov]

### Content/Weapons/Melee/PreHardmode/Shortsword/Umbrella/
**UmbrellaGlobalItem.cs** uses: ReworkToggle, UmbrellaPlayer
  class UmbrellaGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**UmbrellaHeldProjectile.cs** uses: UmbrellaProjectile, UmbrellaTuning
  class UmbrellaHeldProjectile : UmbrellaProjectile
    +SharedTune:UmbrellaTuning[s] +Tune:UmbrellaTuning[ov] +ItemType:int[ov] #ClosedHeadPath:string[ov] #OpenHeadPath:string[ov] #BrokenHeadPath:string[ov] #ClosedStickPath:string[ov] #OpenStickPath:string[ov]

### Content/Weapons/Melee/PreHardmode/Spears/DarkLance/
**DarkLanceBlastProjectile.cs** uses: AreaEffect, DarkLanceFx, DarkLanceTuning, IceFx, RemoteHitTracker, ThrustFx, ThrustPalette
  class DarkLanceBlastProjectile : ModProjectile
    +Texture:string[ov] +Colliding(Rectangle,Rectangle)[ov] +AI()[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PreDraw(ref Color)[ov]
**DarkLanceChargeProjectile.cs** uses: DarkLanceFx, DarkLanceOrbProjectile, DarkLancePlayer, DarkLanceStrikeProjectile, DarkLanceTuning, HeldAim, SpearPose, ThrustPalette, ThrustPlayer
  class DarkLanceChargeProjectile : ModProjectile
    +Texture:string[ov] +AI()[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**DarkLanceEmbers.cs** uses: DarkLanceTuning, MetaballLayer, MetaballLayers, MetaballStyle, ThrustPalette
  class DarkLanceBlobStyle : MetaballStyle
    +Grid:float[ov] +Merge:float[ov] +OutlineWidth:float[ov] +Bands:int[ov] +GlowStrength:float[ov] +MaxParticles:int[ov] +Rise:float[ov] +Drag:float[ov] +Wobble:float[ov] +HeatOverLife(float)[ov] +GetFill(float)[ov] +GetOutline()[ov] +GetGlow()[ov]
  static class DarkLanceEmbers
    +Ball(Vector2,float,float,float)[s] +Spawn(Vector2,Vector2)[s] +Shed(Vector2,Vector2)[s] +TipCharge(Vector2,int,float)[s] +Burst(Vector2,float,float)[s]
**DarkLanceFlameEmberProjectile.cs** uses: DarkLanceBlastProjectile, DarkLanceEmbers, DarkLanceFx, DarkLanceOrbTrailStyle, DarkLanceTuning, DetachedTrails, PixelTrail
  class DarkLanceEmberTrailStyle : DarkLanceOrbTrailStyle
    +GetWidth(int,float)[ov]
  class DarkLanceFlameEmberProjectile : ModProjectile
    +Texture:string[ov] +AI()[ov] +PostAI()[ov] +OnTileCollide(Vector2)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**DarkLanceFx.cs** uses: CameraShake, DarkLanceEmbers, DarkLanceTuning, OrbitRing, PixelShaderFx, PixelShaderParams, ThrustPalette
  static class DarkLanceFx
    +Glow(Color)[s] +DrawGlow(Vector2,float,float)[s] +SweepStart(Vector2)[s] +SweepWhoosh(Vector2)[s] +Flecks(Vector2,Vector2,float,ThrustPalette)[s] +CollectPing(Vector2,int)[s] +Absorb(Vector2)[s] +ThrustStart(Vector2,int)[s] +Blast(Vector2,float,float)[s] +Primed(Vector2)[s] +ChargeStart(Vector2)[s] +Gather(Vector2,float)[s] +Ring(Vector2,int,float,float)[s] +OrbBorn(Vector2,int,int)[s] +Shed(Vector2)[s] +Pop(Vector2,float)[s] +Fizzle(Vector2)[s]
**DarkLanceGlobalItem.cs** uses: DarkLanceChargeProjectile, DarkLanceStrikeProjectile, DarkLanceTuning, HeldAim, ReworkToggle, ThrustPlayer
  class DarkLanceGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +AltFunctionUse(Item,Player)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**DarkLanceOrbProjectile.cs** uses: AreaEffect, CameraShake, DarkLanceEmbers, DarkLanceFx, DarkLancePlayer, DarkLanceTuning, DetachedTrails, OrbitRing, PixelTrail
  class DarkLanceOrbProjectile : ModProjectile
    +Texture:string[ov] +PreviousCenter:Vector2 +OnSpawn(IEntitySource)[ov] +AI()[ov] +PostAI()[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**DarkLanceOrbTrail.cs** uses: DarkLanceFx, DarkLanceTuning, PixelTrailStyle, ThrustPalette
  class DarkLanceOrbTrailStyle : PixelTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Layers:int[ov] +GetWidth(int,float)[ov] +GetColor(int,float)[ov]
**DarkLancePlayer.cs** uses: DarkLanceOrbProjectile
  class DarkLancePlayer : ModPlayer
    +OrbTurn:float +Serial:int +LanceTip:Vector2 +ChainAim:float +ChainSize:float +ChainExtension:float +ChainHand:Vector2 +ChainTick:uint +NextPing() +PostUpdate()[ov]
**DarkLanceStrikeProjectile.cs** uses: CameraShake, DarkLanceBlastProjectile, DarkLanceEmbers, DarkLanceFlameEmberProjectile, DarkLanceFx, DarkLanceOrbProjectile, DarkLancePlayer, DarkLanceStrikeTrailStyle, DarkLanceTuning, DetachedTrails, HeldAim, HeldSwordPose, Mode, PixelTrail, RemoteHitTracker, SegmentHit, SpearPose, ThrustFx, ThrustPalette, ThrustPlayer
  class DarkLanceStrikeProjectile : ModProjectile
    +Texture:string[ov] +AI()[ov] +FindPrimed(Player)[s] +Ready:bool +Release() +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**DarkLanceStrikeTrail.cs** uses: DarkLanceFx, DarkLanceTuning, PixelTrailStyle, ThrustPalette
  class DarkLanceStrikeTrailStyle : PixelTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Layers:int[ov] +Smoothing:bool[ov] +GetWidth(int,float)[ov] +GetColor(int,float)[ov]
**DarkLanceTuning.cs** uses: ThrustPalette
  static class DarkLanceTuning
    +ChargeIntervalTicks:int[s] +MaxOrbs:int[s] +ChargeWindDownTicks:int[s] +ChargeCooldownTicks:int[s] +LanceScale:float[s] +LanceTilt:float[s] +ArmRaise:float[s] +HandOffsetX:float[s] +HandOffsetY:float[s] +TremblePerOrb:float[s] +AnticipationTicks:int[s] +AnticipationAngle:float[s] +AnticipationDraw:float[s] +SweepTicks:int[s] +SweepAccelPower:float[s] +DecelTicks:int[s] +SweepOvershoot:float[s] +CoilTicks:int[s] +CoilDraw:float[s] +ThrustRetarget:bool[s] +StrikeCooldownTicks:int[s] +ChainStrikes:bool[s] +ChainHandoffFraction:float[s] +SweepDamageMultiplier:float[s] +SweepScale:float[s] +SweepGrip:float[s] +SweepHitWidth:float[s] +SweepMinHitSpeed:float[s] +SweepSpeedRef:float[s] +SweepPunch:float[s] +SweepSpriteRotation:float[s] +CollectTicks:int[s] +SweepEmberChance:float[s] +SweepHitCooldownTicks:int[s] +ChargePumpDown:float[s] +ChargePumpUp:float[s] +ChargeKickDecay:float[s] +ChargeTipFlare:float[s] +ChargeAutoSweepDelayTicks:int[s] +PrimedOutlineWidth:float[s] +PrimedPulseTicks:int[s] +PrimedOutlineMin:float[s] +PrimedOutlineMax:float[s] +PrimedOutlineFade:float[s] +PrimedGlowScale:float[s] +PrimedOutlineColor:Color[s] +PrimedOutlineCoreColor:Color[s] +PrimedPunch:float[s] +PrimedAimFollow:float[s] +PrimedAimSyncDelta:float[s] +StrikeTrailGrid:float[s] +StrikeTrailLifeTicks:int[s] +StrikeTrailWidth:float[s] +StrikeTrailThrustScale:float[s] +StrikeTrailMinSpeed:float[s] +StrikeTrailSmoothing:bool[s] +StrikeTrailSubSteps:int[s] +ThrustTicks:int[s] +ThrustEasePower:float[s] +ThrustOvershoot:float[s] +ThrustHoldTicks:int[s] +RecoverTicks:int[s] +ThrustSpeedRef:float[s] +ThrustReach:float[s] +ThrustScale:float[s] +ThrustGrip:float[s] +ThrustHitWidth:float[s] +ThrustDamageMultiplier:float[s] +SizePerOrb:float[s] +DamagePerOrb:float[s] +EmberBurstMinOrbs:int[s] +FlameEmberMin:int[s] +FlameEmberMax:int[s] +FlameEmberFanDegrees:float[s] +FlameEmberSpeedMin:float[s] +FlameEmberSpeedMax:float[s] +FlameEmberGravity:float[s] +FlameEmberMaxFall:float[s] +FlameEmberDrag:float[s] +FlameEmberLifeTicks:int[s] +FlameEmberArmTicks:int[s] +FlameEmberTriggerSize:float[s] +FlameEmberBlastScale:float[s] +FlameEmberDamageMultiplier:float[s] +FlameEmberBallScale:float[s] +FlameEmberTrailScale:float[s] +BlastRadius:float[s] +BlastMinScale:float[s] +BlastScale(int)[s] +BlastDamageMultiplier:float[s] +BlastLifeTicks:int[s] +BlastShake:float[s] +BlastBuffTicks:int[s] +OrbRadius:float[s] +OrbBob:float[s] +OrbSpin:float[s] +OrbEase:float[s] +OrbFollow:float[s] +OrbSnapDistance:float[s] +OrbSpawnTicks:int[s] +OrbLifeTicks:int[s] +OrbHitSize:float[s] +OrbPopGraceTicks:int[s] +PopRadius:float[s] +PopBuffTicks:int[s] +PopShake:float[s] +TrailLifeTicks:int[s] +TrailWidth:float[s] +PixelSize:float[s] +ColorBands:int[s] +OrbUnitPx:float[s] +HaloReach:float[s] +HaloStrength:float[s] +EmberSpawnTicks:int[s] +EmberLifeTicks:int[s] +EmberSize:float[s] +EmberMerge:float[s] +EmberOutline:float[s] +EmberRise:float[s] +EmberDrag:float[s] +EmberKick:float[s] +EmberInherit:float[s] +EmberWobble:float[s] +EmberGlow:float[s] +EmberMax:int[s] +EmberHeat:float[s] +BallRadius:float[s] +BallBodyHeat:float[s] +BallCoreHeat:float[s] +TipGlowMinRadius:float[s] +TipGlowMaxRadius:float[s] +TipGlowFalloff:float[s] +TipGlowStrength:float[s] +Palette:ThrustPalette[s]

### Content/Weapons/Melee/PreHardmode/Spears/RottedFork/
**RottedForkFx.cs** uses: CameraShake, OrbitRing, RottedForkTuning, ThrustPalette
  static class RottedForkFx
    +SpinUp(Vector2,float)[s] +Whoosh(Vector2,float)[s] +Throw(Vector2)[s] +Impale(Vector2,Vector2)[s] +Drip(Vector2)[s] +Explode(Vector2,float)[s] +Flecks(Vector2,Vector2,float,ThrustPalette)[s]
**RottedForkGlobalItem.cs** uses: HeldAim, ReworkToggle, RottedForkJavelinProjectile, RottedForkSpinProjectile, RottedForkTuning, ThrustPlayer
  class RottedForkGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +AltFunctionUse(Item,Player)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +Throw(Player,IEntitySource,int,float)[s] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**RottedForkJavelinProjectile.cs** uses: AreaEffect, CarriedNPC, DetachedTrails, RemoteHitTracker, RottedForkFx, RottedForkJavelinTrailStyle, RottedForkPlayer, RottedForkTuning, SegmentHit, SpearPose, SweepTrail, ThrustFx, ThrustPalette, ThrustPlayer
  class RottedForkJavelinProjectile : ModProjectile
    +Texture:string[ov] +OnSpawn(IEntitySource)[ov] +AI()[ov] +Colliding(Rectangle,Rectangle)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +OnTileCollide(Vector2)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**RottedForkJavelinTrailStyle.cs** uses: SweepTrailStyle, ThrustPalette
  class RottedForkJavelinTrailStyle : SweepTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Rails:int[ov] +GetColor(float,float)[ov]
**RottedForkPlayer.cs** uses: RottedForkGlobalItem, RottedForkJavelinProjectile, RottedForkSpinProjectile, ThrustPlayer
  class RottedForkPlayer : ModPlayer
    +AutoThrow:bool +PreUpdate()[ov]
**RottedForkSpinProjectile.cs** uses: DetachedTrails, HeldAim, IBehindHandDrawer, RemoteHitTracker, RottedForkFx, RottedForkTuning, SegmentHit, SpearPose, SweepTrail, ThrustFx, ThrustPalette, ThrustPlayer, ThrustTrailStyle
  class RottedForkSpinProjectile : ModProjectile, IBehindHandDrawer
    +Texture:string[ov] +AI()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov] +AddBehindHandDrawData(ref PlayerDrawSet)
**RottedForkTuning.cs** uses: ThrustPalette
  static class RottedForkTuning
    +SpinSpeed:float[s] +RampTicks:int[s] +StartSpeedFraction:float[s] +WindDownTicks:int[s] +MinSpinTicks:int[s] +CooldownTicks:int[s] +DamageMultiplier:float[s] +HitCooldownTicks:int[s] +MinHitSpeed:float[s] +HitStart:float[s] +HitEnd:float[s] +HitWidth:float[s] +SpearScale:float[s] +JointOffset:float[s] +JavelinSpeed:float[s] +JavelinLifeTicks:int[s] +JavelinDamageMultiplier:float[s] +JavelinHitWidth:float[s] +JavelinCooldownTicks:int[s] +MaxImpaled:int[s] +MaxCarrySize:float[s] +CarryFollow:float[s] +CarryFrontGap:float[s] +CarryGap:float[s] +BlastRadius:float[s] +BlastDamageMultiplier:float[s] +CarriedBlastMultiplier:float[s] +BlastKnockback:float[s] +CarriedKnockback:float[s] +BlastShake:float[s] +TrailLifeTicks:int[s] +TrailRails:int[s] +TrailOpacity:float[s] +TrailInnerFraction:float[s] +TrailOuter:float[s] +TrailLagTicks:float[s] +PixelSize:float[s] +JavelinTrailWidth:float[s] +JavelinTrailAlong:float[s] +JavelinTrailAcross:float[s] +Palette:ThrustPalette[s]

### Content/Weapons/Melee/PreHardmode/Spears/Spear/
**SpearGlobalItem.cs** uses: HeldAim, ReworkToggle, SpearThrustProjectile, SpearTuning, ThrustPlayer
  class SpearGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**SpearThrustProjectile.cs** uses: HeldSpearProjectile, SpearTuning, ThrustChain, ThrustPalette
  class SpearThrustProjectile : HeldSpearProjectile
    #ItemType:int[ov] #Chain:ThrustChain[ov] #Reach:float[ov] #Palette:ThrustPalette[ov] #SpearScale:float[ov] #GripFraction:float[ov] #HitWidth:float[ov] #TrailLifeTicks:int[ov] #TrailRails:int[ov] #TrailOpacity:float[ov] #PixelSize:float[ov]
**SpearTuning.cs** uses: ThrustChain, ThrustPalette, ThrustTimeline
  static class SpearTuning
    +Thrusts:int[s] +WindupTicks:int[s] +ThrustTicks:int[s] +HoldTicks:int[s] +RecoverTicks:int[s] +PullBack:float[s] +EasePower:float[s] +GapTicks:int[s] +SpreadDeg:float[s] +CooldownTicks:int[s] +DamageMultiplier:float[s] +Chain:ThrustChain[s] +Reach:float[s] +SpearScale:float[s] +GripFraction:float[s] +HitWidth:float[s] +TrailLifeTicks:int[s] +TrailRails:int[s] +TrailOpacity:float[s] +PixelSize:float[s] +Palette:ThrustPalette[s]

### Content/Weapons/Melee/PreHardmode/Spears/StormSpear/
**StormSpearFx.cs** uses: ArcBolt, ArcBoltStyle, StormSpearTuning, ThrustPalette
  static class StormSpearFx
    +DashStart(Vector2,Vector2)[s] +BodyTrail(Vector2,Vector2,Vector2)[s] +Zap(Vector2,Vector2,bool)[s]
**StormSpearGlobalItem.cs** uses: HeldAim, ReworkToggle, StormSpearThrustProjectile, StormSpearTuning, ThrustPlayer
  class StormSpearGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**StormSpearThrustProjectile.cs** uses: Afterimage, HeldSpearProjectile, PlayerDash, StormSpearFx, StormSpearTuning, ThrustChain, ThrustPalette
  class StormSpearThrustProjectile : HeldSpearProjectile
    #ItemType:int[ov] #Chain:ThrustChain[ov] #Reach:float[ov] #Palette:ThrustPalette[ov] #SpearScale:float[ov] #GripFraction:float[ov] #HitWidth:float[ov] #TrailLifeTicks:int[ov] #TrailRails:int[ov] #TrailOpacity:float[ov] #PixelSize:float[ov] #ThrustPitch(int)[ov] #OnStrikeStart(int)[ov] #OnTipStep(Vector2,Vector2,float)[ov] #OnTipHit(NPC,HitInfo,int)[ov]
**StormSpearTuning.cs** uses: DashSettings, ThrustChain, ThrustPalette, ThrustTimeline
  static class StormSpearTuning
    +DashSpeed:float[s] +DashTicks:int[s] +GrazeCos:float[s] +ImmuneTicks:int[s] +ImmuneTailTicks:int[s] +DamageMultiplier:float[s] +ElectrifiedTicks:int[s] +WindupTicks:int[s] +HoldTicks:int[s] +RecoverTicks:int[s] +PullBack:float[s] +EasePower:float[s] +CooldownTicks:int[s] +Chain:ThrustChain[s] +Dash:DashSettings[s] +Reach:float[s] +SpearScale:float[s] +GripFraction:float[s] +HitWidth:float[s] +TrailLifeTicks:int[s] +TrailRails:int[s] +TrailOpacity:float[s] +PixelSize:float[s] +BoltLifeTicks:int[s] +BoltWidth:float[s] +BoltJag:float[s] +BoltCore:Color[s] +BoltGlow:Color[s] +Palette:ThrustPalette[s]

### Content/Weapons/Melee/PreHardmode/Spears/Swordfish/
**SwordfishFx.cs**
  static class SwordfishFx
    +RageBurst(Vector2)[s] +RageTip(Vector2,Vector2)[s]
**SwordfishGlobalItem.cs** uses: HeldAim, LiquidState, ReworkToggle, SwordfishThrustProjectile, SwordfishTuning, ThrustPlayer
  class SwordfishGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**SwordfishThrustProjectile.cs** uses: HeldSpearProjectile, LiquidState, Mode, SwordfishFx, SwordfishTuning, ThrustChain, ThrustPalette
  class SwordfishThrustProjectile : HeldSpearProjectile
    #ItemType:int[ov] #Chain:ThrustChain[ov] #Reach:float[ov] #Palette:ThrustPalette[ov] #SpearScale:float[ov] #GripFraction:float[ov] #HitWidth:float[ov] #HitStartFraction:float[ov] #HitLengthFraction:float[ov] #DebugHitbox:bool[ov] #TrailLifeTicks:int[ov] #TrailRails:int[ov] #TrailOpacity:float[ov] #PixelSize:float[ov] #ShouldContinue(int)[ov] #ThrustPitch(int)[ov] #OnThrustStart(int)[ov] #OnTipStep(Vector2,Vector2,float)[ov]
**SwordfishTuning.cs** uses: ThrustChain, ThrustPalette, ThrustTimeline
  static class SwordfishTuning
    +Thrusts:int[s] +WindupTicks:int[s] +ThrustTicks:int[s] +HoldTicks:int[s] +RecoverTicks:int[s] +PullBack:float[s] +EasePower:float[s] +GapTicks:int[s] +SpreadDeg:float[s] +CooldownTicks:int[s] +DamageMultiplier:float[s] +Chain:ThrustChain[s] +RageWindupTicks:int[s] +RageThrustTicks:int[s] +RageHoldTicks:int[s] +RageRecoverTicks:int[s] +RagePullBack:float[s] +RageSpreadDeg:float[s] +RageCooldownTicks:int[s] +RageDamageMultiplier:float[s] +RageChain:ThrustChain[s] +Reach:float[s] +SpearScale:float[s] +GripFraction:float[s] +HitWidth:float[s] +HitStartFraction:float[s] +HitLengthFraction:float[s] +DebugHitbox:bool[s] +TrailLifeTicks:int[s] +TrailRails:int[s] +TrailOpacity:float[s] +PixelSize:float[s] +Palette:ThrustPalette[s] +RagePalette:ThrustPalette[s]

### Content/Weapons/Melee/PreHardmode/Spears/Trident/
**TridentFx.cs** uses: BounceMath, CameraShake, ThrustPalette, TileSound, TridentTuning
  static class TridentFx
    +DashStart(Vector2,Vector2,bool)[s] +DashBody(Vector2,Vector2,bool)[s] +Bounce(Vector2,Vector2,bool)[s]
**TridentGlobalItem.cs** uses: HeldAim, LiquidState, ReworkToggle, ThrustPlayer, TridentThrustProjectile, TridentTuning
  class TridentGlobalItem : GlobalItem
    +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov] +Shoot(Item,Player,EntitySource_ItemUse_WithAmmo,Vector2,Vector2,int,int,float)[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**TridentPlayer.cs** uses: LiquidState, ReworkToggle, TridentTuning
  class TridentPlayer : ModPlayer
    +PostUpdateEquips()[ov]
**TridentThrustProjectile.cs** uses: Afterimage, BounceMath, HeldSpearProjectile, IBehindHandDrawer, Mode, PlayerDash, SpearPose, ThrustChain, ThrustPalette, TridentFx, TridentTuning
  class TridentThrustProjectile : HeldSpearProjectile, IBehindHandDrawer
    #ItemType:int[ov] #Chain:ThrustChain[ov] #Reach:float[ov] #Palette:ThrustPalette[ov] #SpearScale:float[ov] #GripFraction:float[ov] #HitWidth:float[ov] #TrailLifeTicks:int[ov] #TrailRails:int[ov] #TrailOpacity:float[ov] #PixelSize:float[ov] #TrailTaper:float[ov] #TrailSideWidth:float[ov] #DrawSpearSprite(Color,float)[ov] +AddBehindHandDrawData(ref PlayerDrawSet) #ThrustPitch(int)[ov] #OnStrikeStart(int)[ov] #OnTipStep(Vector2,Vector2,float)[ov] #OnTipHit(NPC,HitInfo,int)[ov]
**TridentTuning.cs** uses: DashSettings, ThrustChain, ThrustPalette, ThrustTimeline
  static class TridentTuning
    +DashSpeed:float[s] +DashTicks:int[s] +LiquidDashMultiplier:float[s] +LiquidDashTicks:int[s] +BounceSpeed:float[s] +HitStopTicks:int[s] +BounceTicks:int[s] +BounceDrag:float[s] +GrazeCos:float[s] +BounceShake:float[s] +DamageMultiplier:float[s] +WindupTicks:int[s] +HoldTicks:int[s] +RecoverTicks:int[s] +PullBack:float[s] +EasePower:float[s] +CooldownTicks:int[s] +Chain:ThrustChain[s] +LiquidChain:ThrustChain[s] +Dash:DashSettings[s] +LiquidDash:DashSettings[s] +BuffRefreshTicks:int[s] +Reach:float[s] +SpearScale:float[s] +GripFraction:float[s] +HitWidth:float[s] +TrailLifeTicks:int[s] +TrailRails:int[s] +TrailOpacity:float[s] +PixelSize:float[s] +TrailTaper:float[s] +TrailSideWidth:float[s] +Palette:ThrustPalette[s]

### Content/Weapons/Melee/PreHardmode/Yoyos/
**AroundTheWorldTrick.cs** uses: YoyoContact, YoyoProjectile, YoyoTrick, YoyoTuning
  interface IAroundTheWorldTuning
    +AroundSpins:int +AroundReachMargin:float +AroundStartRadiusPx:float +AroundFlingTicks:int +AroundStartSpeed:float +AroundTopSpeed:float +AroundAccelTicks:int +AroundEndSpeed:float +AroundCatchRadiusPx:float +AroundArmBaseDeg:float +AroundArmUpDeg:float +AroundArmDownDeg:float +AroundSpriteSpin:float +AroundThroughBlocks:bool +AroundWhooshPerTurn:int
  class AroundTheWorldDefaults : IAroundTheWorldTuning
  class AroundTheWorldTrick : YoyoTrick
    #A:IAroundTheWorldTuning #angle:float #radius:float #omega:float #speed01:float #finished:bool #stopped:bool +Name:string[ov] +MaxHits:int[ov] +RetractsOnRelease:bool[ov] +WrapsString:bool[ov] +Angle:float +Radius:float +Speed01:float #Spins:int[v] #FullRadius() +Begin(YoyoProjectile,bool)[ov] +Tick(YoyoProjectile)[ov] +PathPoint(YoyoProjectile,float) +ArmPose(YoyoProjectile,out float)[ov] +RopeTaut(YoyoProjectile)[ov] +SpinStep(YoyoProjectile)[ov]
**ForwardPassTrick.cs** uses: EllipsePath, YoyoContact, YoyoProjectile, YoyoTrick, YoyoTuning
  interface IForwardPassTuning
    +ForwardPassTicks:int +ForwardPassWidthRatio:float +ForwardPassReachMargin:float +ForwardPassEase:float +ForwardPassThroughPlatforms:bool +ForwardPassBlockedReturnHurts:bool
  class ForwardPassDefaults : IForwardPassTuning
  class ForwardPassTrick : YoyoTrick
    #P:IForwardPassTuning #ellipse:EllipsePath #axis:Vector2 #bulge:Vector2 #halfReach:float #stopped:bool #comingBack:bool #blockedComingBack:bool +Name:string[ov] +MaxHits:int[ov] +RetractsOnRelease:bool[ov] +Begin(YoyoProjectile,bool)[ov] #PrepareEllipse(YoyoProjectile) #EllipseOffset(float,float) +Tick(YoyoProjectile)[ov] +RopeTaut(YoyoProjectile)[ov] +HurtsWhileReturning(YoyoProjectile)[ov] +SpinStep(YoyoProjectile)[ov]
**ILoopTuning.cs**
  interface ILoopTuning
    +LassoMinReachPx:float +LassoTouchPaddingPx:float +LoopCatchTicks:int +LoopConstrictTicks:int +LoopWalkSpeedPx:float +LoopGapPx:float +LoopMinHandDistancePx:float +LoopRadiusPadPx:float +LoopMinRadiusPx:float +LoopMaxRadiusPx:float +LoopCloseRadiusPx:float +LoopSpinSpeed:float +LoopStringStepPx:float +LoopArcSamples:int +SnareMaxSizePx:float +ShredIntervalTicks:int +ShredDamageFraction:float +ShredShake:float
**LoopYoyoFx.cs** uses: YoyoFx
  class LoopYoyoFx : YoyoFx
    +LoopCatch(Vector2)[v] +LoopShred(Vector2,float)[v] +LoopClose(Vector2)[v]
**LoopYoyoProjectile.cs** uses: LoopYoyoFx, YoyoProjectile
  abstract class LoopYoyoProjectile : YoyoProjectile
    +LoopTarget:int +LoopStart:Vector2 +LoopStartVel:Vector2 +LoopClosed:bool +LoopPoint:Vector2 +LoopMode:int +LoopTarget2:int +LoopPhase:int +LoopTurn:int +PendingStart:bool +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +ClearLoop() +StartLoop(int,Vector2,Vector2,int,int,int) +TakePendingStart() +CloseLoop(Vector2) +SetPhase(int) +SetSecond(int,int) +BreakLoop() +AI()[ov]
**ManOnTrapezeTrick.cs** uses: ForwardPassTrick, ILoopTuning, LoopYoyoFx, LoopYoyoProjectile, NpcHold, SegmentHit, Snarable, YoyoLoop, YoyoProjectile, YoyoShake, YoyoState, YoyoTuning
  class ManOnTrapezeTrick : ForwardPassTrick
    +Name:string[ov] +Begin(YoyoProjectile,bool)[ov] +Tick(YoyoProjectile)[ov] #ValidNpc(int)[s] #BeginLoop(YoyoProjectile,LoopYoyoProjectile,int,Vector2)[v] #OnLoopStart(YoyoProjectile)[v] #OnLoopEnd(YoyoProjectile,NPC,Vector2,bool)[v] +StringPath(YoyoProjectile,List<Vector2>)[ov] +SpinStep(YoyoProjectile)[ov] +RopeTaut(YoyoProjectile)[ov]
**PopTheClutchTrick.cs** uses: ForwardPassTrick, YoyoContact, YoyoProjectile, YoyoTuning
  interface IPopTheClutchTuning
    +PopWindupTicks:int +PopDangleBackPx:float +PopDangleDownPx:float +PopDangleSwayPx:float +PopDangleDropTicks:int +PopWindupArmDeg:float +PopWindupSpinStart:float +PopWindupSpinMax:float +PopWindupSpinCurve:float +PopPasses:int +PopPassTicks:int +PopThrowBlendTicks:int +PopRecallStartSpeed:float +PopRecallAccel:float +PopRecallMaxSpeed:float +PopRecallArrivePx:float +PopResetHitsPerPass:bool +PopHoldToWindup:bool
  class PopTheClutchDefaults : IPopTheClutchTuning
  class PopTheClutchTrick : ForwardPassTrick
    #Pop:IPopTheClutchTuning #phase:PopPhase #passIndex:int #phaseStart:int #aimed:bool #windup01:float #recallSpeed:float #launchOffset:Vector2 #dangleSide:float +Name:string[ov] +MaxHits:int[ov] +RetractsOnRelease:bool[ov] +ReleaseGraceTicks:int[ov] +FollowsCursorSide:bool[ov] +HurtsWhileOut:bool[ov] +Windup01:float +PassIndex:int +Winding:bool +Begin(YoyoProjectile,bool)[ov] +Tick(YoyoProjectile)[ov] +ArmPose(YoyoProjectile,out float)[ov] +RopeTaut(YoyoProjectile)[ov] +SpinStep(YoyoProjectile)[ov]
    enum PopPhase
      {Windup, Pass, Recall}
**SleeperHoldTrick.cs** uses: YoyoProjectile, YoyoTrick, YoyoTuning
  interface ISleeperTuning
    +SleeperDropPx:float +SleeperDropTicks:int +SleeperSwayPx:float +SleeperChargeTicks:int +SleeperStartSpin:float +SleeperMaxSpin:float +SleeperSpinCurve:float +SleeperArmDeg:float
  class SleeperDefaults : ISleeperTuning
  class SleeperHoldTrick : YoyoTrick
    #S:ISleeperTuning #charge01:float #ready:bool #startedCharged:bool +Name:string[ov] +MaxHits:int[ov] +RetractsOnRelease:bool[ov] +FollowsCursorSide:bool[ov] +HurtsWhileOut:bool[ov] +Charge01:float +Ready:bool +Begin(YoyoProjectile,bool)[ov] +Tick(YoyoProjectile)[ov] +OnRetract(YoyoProjectile)[ov] +ArmPose(YoyoProjectile,out float)[ov] +RopeTaut(YoyoProjectile)[ov] +SpinStep(YoyoProjectile)[ov]
**WalkTheDogTrick.cs** uses: YoyoContact, YoyoProjectile, YoyoTrick, YoyoTuning
  interface IWalkTheDogTuning
    +WalkHitsPerThrow:int +WalkThrowDownSpeed:float +WalkThrowForwardSpeed:float +WalkSwitchDeadzonePx:float +WalkGravity:float +WalkMaxFall:float +WalkSpeed:float +WalkAccel:float +WalkAirAccel:float +WalkLandBounce:float +WalkBounceMinImpact:float +WalkHopSpeed:float +WalkHopCooldownTicks:int +WalkHitRecoil:float +WalkHitHop:float
  class WalkTheDogDefaults : IWalkTheDogTuning
  class WalkTheDogTrick : YoyoTrick
    #P:IWalkTheDogTuning #grounded:bool #hopCooldown:int +Name:string[ov] +MaxHits:int[ov] +FollowsCursorSide:bool[ov] +CursorSideDeadzonePx:float[ov] +Begin(YoyoProjectile,bool)[ov] +Tick(YoyoProjectile)[ov] +OnHit(YoyoProjectile,NPC)[ov]
**YoyoChargeOutline.cs** uses: PixelOutline
  interface IChargeOutlineTuning
    +OutlineWidth:float +OutlinePulseTicks:int +OutlineMin:float +OutlineMax:float +OutlineEase:float +GlowScale:float +GlowAlpha:float +OutlineColor:Color +OutlineCoreColor:Color
  class YoyoChargeOutline
    +Shown:float +Tick(bool,IChargeOutlineTuning) +Draw(Texture2D,Vector2,float,IChargeOutlineTuning)
**YoyoFx.cs**
  class YoyoFx
    #ChipDust:int[v] #Chip(Vector2,Vector2,float) +Throw(Vector2,int)[v] +Land(Vector2,float,int)[v] +Impact(Vector2,Vector2,float)[v] +Hit(Vector2,int)[v] +Charging(Vector2,float)[v] +ChargeReady(Vector2)[v] +SpinWhoosh(Vector2,float)[v] +SpinTrail(Vector2,Vector2,float)[v] +Retract(Vector2)[v] +ClutchPop(Vector2,Vector2)[v] +ClutchSwing(Vector2,int)[v] +Catch(Vector2)[v]
**YoyoGlobalItem.cs** uses: ReworkToggle
  abstract class YoyoGlobalItem : GlobalItem
    #YoyoItemType:int[ab] +AppliesToEntity(Item,bool)[ov] +CanUseItem(Item,Player)[ov]
**YoyoJuice.cs** uses: AfterimageTrail, CameraShake, DetachedTrails, YoyoTuning
  class YoyoAfterimages
    +Tick(Texture2D,bool,Vector2,float,float) +Draw() +Release()
  static class YoyoShake
    +Hit(Vector2,float)[s]
**YoyoLoop.cs**
  static class YoyoLoop
    +Bezier(Vector2,Vector2,Vector2,Vector2,float)[s] +Smooth(float)[s] +AddLine(List<Vector2>,Vector2,Vector2,float)[s] +AddNoose(List<Vector2>,Vector2,Vector2,float,float,int)[s] +AddWrapped(List<Vector2>,Vector2,float,int,float,int)[s]
**YoyoPlayer.cs** uses: ReworkToggle, YoyoRegistry
  class YoyoPlayer : ModPlayer
    +Find(int,int)[s] +PostUpdate()[ov]
**YoyoProjectile.cs** uses: HeldAim, HeldSwordPose, VerletRope, YoyoAfterimages, YoyoFx, YoyoRegistry, YoyoRopeWrap, YoyoShake, YoyoTrick, YoyoTuning
  enum YoyoState
    {Idle, Out, Return}
  struct YoyoContact
    +Grounded:bool +BlockedX:bool +Ceiling:bool +Impact:float +Blocked:bool +Normal:Vector2
  abstract class YoyoProjectile : ModProjectile
    +YoyoItemType:int[ab] #CreateTuning()[ab] #CreateFx()[ab] #CreateTrick(YoyoTuning)[ab] #CreateRightTrick(YoyoTuning)[v] #StringColors(out Color,out Color,out Color)[v] +Tuning:YoyoTuning +Fx:YoyoFx +Owner:Player +IsOwner:bool +GravDir:int +Tilt:float +Vel:Vector2 +Aim:Vector2 +Side:int +UsingRight:bool +Charged:bool +OutTicks:int +Hits:int +State:YoyoState +SpinAngle:float +Hand:Vector2 +HandFollowed:Vector2 +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +AI()[ov] +BeginReturn() +Step(float,float) +Move(Vector2,bool) +CanDamage()[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PostAI()[ov] +OnKill(int)[ov] #GetTexture()[v] +PreDraw(ref Color)[ov]
**YoyoRegistry.cs**
  class YoyoRegistry : ModSystem
    +Register(int,int)[s] +ProjectileFor(int)[s] +Load()[ov] +Unload()[ov]
**YoyoRopeWrap.cs**
  class YoyoRopeWrap
    +Pivots:IReadOnlyList<Vector2> +Active:bool +Clear() +Update(Vector2,Vector2,int,float)
**YoyoTrick.cs** uses: YoyoProjectile, YoyoTuning
  abstract class YoyoTrick
    #T:YoyoTuning +Name:string[ab] +MaxHits:int[ab] +FollowsCursorSide:bool[v] +CursorSideDeadzonePx:float[v] +RetractsOnRelease:bool[v] +ReleaseGraceTicks:int[v] +HurtsWhileOut:bool[v] +WrapsString:bool[v] +RopeTaut(YoyoProjectile)[v] +ArmPose(YoyoProjectile,out float)[v] +StringPath(YoyoProjectile,List<Vector2>)[v] +HurtsWhileReturning(YoyoProjectile)[v] +Begin(YoyoProjectile,bool)[ab] +Tick(YoyoProjectile)[ab] +OnHit(YoyoProjectile,NPC)[v] +OnRetract(YoyoProjectile)[v] +SpinStep(YoyoProjectile)[v]
**YoyoTuning.cs** uses: IRopeLook
  class YoyoTuning : IRopeLook
    +TexturePath:string[v] +RopeLengthPx:float[v] +RopeLength() +RopePoints:int[v] +RopeSlackFactor:float[v] +RopeExtraSlack:float[v] +RopeGravity:float[v] +RopeTightenSpeed:float[v] +RopeMinLength:float[v] +RopeDamping:float[v] +RopeIterations:int[v] +RopeCollides:bool[v] +RopeSubdivisions:int[v] +RopeStripePieces:int[v] +RopeWidth:float[v] +RopeOutlineWidth:float[v] +RopeColor:Color[v] +RopeAltColor:Color[v] +RopeOutlineColor:Color[v] +HitboxSize:int[v] +HitCooldownTicks:int[v] +ArmFollow:float[v] +SyncEveryTicks:int[v] +UseSlopes:bool[v] +CollisionStepPx:float[v] +SweepHits:bool[v] +RopeWraps:bool[v] +RopeWrapMaxPivots:int[v] +RopeWrapClearancePx:float[v] +RopeWrapSnapSpeed:float[v] +IdleRestTicks:int[v] +IdleDropTicks:int[v] +IdleSpinTicks:int[v] +IdleRaiseTicks:int[v] +IdleDropPx:float[v] +IdleSwayPx:float[v] +IdleSpinRestSpeed:float[v] +IdleSpinSpeed:float[v] +IdleArmRestDeg:float[v] +IdleArmDropDeg:float[v] +ThrowArmStartDeg:float[v] +ThrowArmBlendTicks:int[v] +CatchArmDeg:float[v] +CatchArmBlendDistance:float[v] +ReleaseGraceTicks:int[v] +RethrowDelayTicks:int[v] +ReturnStartSpeed:float[v] +ReturnAccel:float[v] +ReturnMaxSpeed:float[v] +CatchDistance:float[v] +ReturnSpinSpeed:float[v] +SpinPerPixel:float[v] +HitShake:float[v] +Afterimages:bool[v] +AfterimageTicks:int[v] +AfterimageMinScale:float[v] +AfterimageMinSpeed:float[v] +AfterimageColor:Color[v]

### Content/Weapons/Melee/PreHardmode/Yoyos/Amazon/
**AmazonBarbedCoilProjectile.cs** uses: AmazonFx, AmazonTuning, VineCoil, VineCoilStyle
  class AmazonBarbedCoilProjectile : ModProjectile
    +Texture:string[ov] +CanHitNPC(NPC)[ov] +AI()[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**AmazonBarbedVineProjectile.cs** uses: AmazonFx, AmazonSnareNPC, AmazonTuning, VineDraw, YoyoShake
  class AmazonBarbedVineProjectile : ModProjectile
    +Texture:string[ov] +Age:int +Digging:bool +ShouldUpdatePosition()[ov] +Plant(Projectile,Vector2,int,AmazonTuning)[s] +AI()[ov] +PreDraw(ref Color)[ov]
**AmazonFx.cs** uses: YoyoFx
  class AmazonFx : YoyoFx
    #ChipDust:int[ov] +Throw(Vector2,int)[ov] +Barb(Vector2,int)[v] +Release(Vector2)[v] +LatchTick(Vector2)[v] +LatchHit(Vector2)[v] +VinePop(Vector2,Vector2)[v] +VineDig(Vector2,Vector2)[v] +Snare(Vector2,int,int)[v] +SnareTick(Vector2,int,int)[v] +Unwind(Vector2,int,int)[v]
**AmazonGlobalItem.cs** uses: YoyoGlobalItem
  class AmazonGlobalItem : YoyoGlobalItem
    #YoyoItemType:int[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**AmazonProjectile.cs** uses: AmazonBarbedCoilProjectile, AmazonFx, AmazonTrick, AmazonTuning, AmazonWalkTheDogTrick, PixelLine, YoyoFx, YoyoProjectile, YoyoShake, YoyoTrick, YoyoTuning
  class AmazonProjectile : YoyoProjectile
    +Texture:string[ov] +YoyoItemType:int[ov] +Barbs:int #CreateTuning()[ov] #CreateFx()[ov] #CreateTrick(YoyoTuning)[ov] #CreateRightTrick(YoyoTuning)[ov] +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +Barb(NPC) +AI()[ov] #GetTexture()[ov] +PostDraw(Color)[ov]
**AmazonSnareNPC.cs** uses: AmazonTuning
  class AmazonSnareNPC : GlobalNPC
    +InstancePerEntity:bool[ov] +HoldTick:long +HolderKey:long +ResnareTicks:int +Held:bool +PendingTick:long +PendingKey:long +Pending:bool +Claim(long) +Pend(long) +EndPend(long) +PreAI(NPC)[ov] +PostAI(NPC)[ov]
**AmazonTrick.cs** uses: AmazonProjectile, AmazonTuning, ForwardPassTrick, YoyoProjectile, YoyoTuning
  class AmazonTrick : ForwardPassTrick
    +OnHit(YoyoProjectile,NPC)[ov]
**AmazonTuning.cs** uses: IForwardPassTuning, IWalkTheDogTuning, YoyoTuning
  class AmazonTuning : YoyoTuning, IForwardPassTuning, IWalkTheDogTuning
    +TexturePath:string[ov] +Barbed1TexturePath:string +Barbed2TexturePath:string +RopeLengthPx:float[ov] +RopePoints:int[ov] +RopeSlackFactor:float[ov] +RopeExtraSlack:float[ov] +RopeGravity:float[ov] +RopeTightenSpeed:float[ov] +RopeMinLength:float[ov] +RopeDamping:float[ov] +RopeIterations:int[ov] +RopeCollides:bool[ov] +RopeSubdivisions:int[ov] +RopeWidth:float[ov] +RopeOutlineWidth:float[ov] +RopeColor:Color[ov] +RopeAltColor:Color[ov] +RopeOutlineColor:Color[ov] +HitboxSize:int[ov] +HitCooldownTicks:int[ov] +ArmFollow:float[ov] +SyncEveryTicks:int[ov] +UseSlopes:bool[ov] +CollisionStepPx:float[ov] +SweepHits:bool[ov] +RopeWraps:bool[ov] +RopeWrapMaxPivots:int[ov] +RopeWrapClearancePx:float[ov] +RopeWrapSnapSpeed:float[ov] +IdleRestTicks:int[ov] +IdleDropTicks:int[ov] +IdleSpinTicks:int[ov] +IdleRaiseTicks:int[ov] +IdleDropPx:float[ov] +IdleSwayPx:float[ov] +IdleSpinRestSpeed:float[ov] +IdleSpinSpeed:float[ov] +IdleArmRestDeg:float[ov] +IdleArmDropDeg:float[ov] +ThrowArmStartDeg:float[ov] +ThrowArmBlendTicks:int[ov] +CatchArmDeg:float[ov] +CatchArmBlendDistance:float[ov] +ReleaseGraceTicks:int[ov] +RethrowDelayTicks:int[ov] +ReturnStartSpeed:float[ov] +ReturnAccel:float[ov] +ReturnMaxSpeed:float[ov] +CatchDistance:float[ov] +ReturnSpinSpeed:float[ov] +SpinPerPixel:float[ov] +HitShake:float[ov] +Afterimages:bool[ov] +AfterimageTicks:int[ov] +AfterimageMinScale:float[ov] +AfterimageMinSpeed:float[ov] +AfterimageColor:Color[ov] +ForwardPassTicks:int +ForwardPassWidthRatio:float +ForwardPassReachMargin:float +ForwardPassEase:float +ForwardPassThroughPlatforms:bool +ForwardPassBlockedReturnHurts:bool +BarbHitsToRelease:int +MaxCountedHitsPerSwing:int +ReleaseShake:float +LatchVineCount:int +LatchSectionPx:float +EnemyCapPx:float +MinEnemyRoomPx:float +LatchLifeTicks:int +LatchFadeTicks:int +LatchPrickTicks:int +LatchDamageFactor:float +LatchPoisonTicks:int +CoilGrowTicks:int +SpineGrowTicks:int +CoilRadiusScale:float +CoilRadiusPad:float +CoilDrift:float +MaxLoops:float +CoilSamples:int +SmoothChainName:string +SpineChainName:string +SmoothScale:float +SpineScale:float +HeadScale:float +HeadForwardPx:float +ChainEndTrimPx:float +WalkHitsPerThrow:int +WalkThrowDownSpeed:float +WalkThrowForwardSpeed:float +WalkSwitchDeadzonePx:float +WalkGravity:float +WalkMaxFall:float +WalkSpeed:float +WalkAccel:float +WalkAirAccel:float +WalkLandBounce:float +WalkBounceMinImpact:float +WalkHopSpeed:float +WalkHopCooldownTicks:int +WalkHitRecoil:float +WalkHitHop:float +VineIntervalTicks:int +VineMinSpacingPx:float +MaxVines:int +VineLifeTicks:int +VineLengthPx:float +VineHitWidthPx:float +VineRootSinkPx:float +VineGrowTicks:int +DigTicks:int +VineSwayPx:float +VineSwaySpeed:float +VinePoints:int +VineBaseScale:float +VineTipScale:float +VineHeadScale:float +SnareTicks:int +ResnareCooldownTicks:int +WrapTicks:int +LoopRadiusScale:float +LoopRadiusPad:float +LoopTurns:float +LoopSpiral:float +StemArcPx:float +LoopPoints:int +LoopWigglePx:float +LoopWiggleSpeed:float +SnareReachPx:float +PendingMaxTicks:int +SnareStopsAI:bool +SnareDustTicks:int +SnareShake:float
**AmazonWalkTheDogTrick.cs** uses: AmazonBarbedVineProjectile, AmazonTuning, WalkTheDogTrick, YoyoProjectile, YoyoTuning
  class AmazonWalkTheDogTrick : WalkTheDogTrick
    +Begin(YoyoProjectile,bool)[ov] +Tick(YoyoProjectile)[ov]

### Content/Weapons/Melee/PreHardmode/Yoyos/Artery/
**ArteryFx.cs** uses: CameraShake, LoopYoyoFx
  class ArteryFx : LoopYoyoFx
    #ChipDust:int[ov] +ExplosionRadius:float +ExplosionShake:float +LoopShred(Vector2,float)[ov] #Explode(Vector2)[v] +Throw(Vector2,int)[ov] +LoopCatch(Vector2)[ov] +LoopClose(Vector2)[ov]
**ArteryGlobalItem.cs** uses: YoyoGlobalItem
  class ArteryGlobalItem : YoyoGlobalItem
    #YoyoItemType:int[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**ArteryProjectile.cs** uses: ArteryFx, ArteryTrick, ArteryTuning, LoopYoyoProjectile, YoyoFx, YoyoTrick, YoyoTuning
  class ArteryProjectile : LoopYoyoProjectile
    +Texture:string[ov] +YoyoItemType:int[ov] #CreateTuning()[ov] #CreateFx()[ov] #CreateTrick(YoyoTuning)[ov]
**ArteryTrick.cs** uses: AreaEffect, ArteryFx, ArteryTuning, ManOnTrapezeTrick, YoyoProjectile, YoyoTuning
  class ArteryTrick : ManOnTrapezeTrick
    #OnLoopStart(YoyoProjectile)[ov] #OnLoopEnd(YoyoProjectile,NPC,Vector2,bool)[ov]
**ArteryTuning.cs** uses: IForwardPassTuning, ILoopTuning, YoyoTuning
  class ArteryTuning : YoyoTuning, IForwardPassTuning, ILoopTuning
    +TexturePath:string[ov] +RopeLengthPx:float[ov] +RopePoints:int[ov] +RopeSlackFactor:float[ov] +RopeExtraSlack:float[ov] +RopeGravity:float[ov] +RopeTightenSpeed:float[ov] +RopeMinLength:float[ov] +RopeDamping:float[ov] +RopeIterations:int[ov] +RopeCollides:bool[ov] +RopeSubdivisions:int[ov] +RopeWidth:float[ov] +RopeOutlineWidth:float[ov] +RopeColor:Color[ov] +RopeAltColor:Color[ov] +RopeOutlineColor:Color[ov] +HitboxSize:int[ov] +HitCooldownTicks:int[ov] +ArmFollow:float[ov] +SyncEveryTicks:int[ov] +UseSlopes:bool[ov] +CollisionStepPx:float[ov] +SweepHits:bool[ov] +RopeWraps:bool[ov] +RopeWrapMaxPivots:int[ov] +RopeWrapClearancePx:float[ov] +RopeWrapSnapSpeed:float[ov] +IdleRestTicks:int[ov] +IdleDropTicks:int[ov] +IdleSpinTicks:int[ov] +IdleRaiseTicks:int[ov] +IdleDropPx:float[ov] +IdleSwayPx:float[ov] +IdleSpinRestSpeed:float[ov] +IdleSpinSpeed:float[ov] +IdleArmRestDeg:float[ov] +IdleArmDropDeg:float[ov] +ThrowArmStartDeg:float[ov] +ThrowArmBlendTicks:int[ov] +CatchArmDeg:float[ov] +CatchArmBlendDistance:float[ov] +ReleaseGraceTicks:int[ov] +RethrowDelayTicks:int[ov] +ReturnStartSpeed:float[ov] +ReturnAccel:float[ov] +ReturnMaxSpeed:float[ov] +CatchDistance:float[ov] +ReturnSpinSpeed:float[ov] +SpinPerPixel:float[ov] +HitShake:float[ov] +Afterimages:bool[ov] +AfterimageTicks:int[ov] +AfterimageMinScale:float[ov] +AfterimageMinSpeed:float[ov] +AfterimageColor:Color[ov] +ForwardPassTicks:int +ForwardPassWidthRatio:float +ForwardPassReachMargin:float +ForwardPassEase:float +ForwardPassThroughPlatforms:bool +ForwardPassBlockedReturnHurts:bool +LassoMinReachPx:float +LassoTouchPaddingPx:float +LoopCatchTicks:int +LoopConstrictTicks:int +LoopWalkSpeedPx:float +LoopGapPx:float +LoopMinHandDistancePx:float +LoopRadiusPadPx:float +LoopMinRadiusPx:float +LoopMaxRadiusPx:float +LoopCloseRadiusPx:float +LoopSpinSpeed:float +LoopStringStepPx:float +LoopArcSamples:int +SnareMaxSizePx:float +ShredIntervalTicks:int +ShredDamageFraction:float +ShredShake:float +ExplosionRadiusPx:float +ExplosionDamageFraction:float +ExplosionKnockback:float +ExplosionShake:float +BleedingTicks:int

### Content/Weapons/Melee/PreHardmode/Yoyos/Cascade/
**CascadeBlastProjectile.cs** uses: CameraShake, CascadeTuning
  class CascadeBlastProjectile : ModProjectile
    +Texture:string[ov] +AI()[ov] +CanHitNPC(NPC)[ov] +Colliding(Rectangle,Rectangle)[ov] +ModifyHitNPC(NPC,ref HitModifiers)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +PreDraw(ref Color)[ov]
**CascadeFx.cs** uses: YoyoFx
  class CascadeFx : YoyoFx
    #ChipDust:int[ov] #ChipsPerHit:int[v] +Hit(Vector2,int)[ov] +Throw(Vector2,int)[ov] +Charging(Vector2,float)[ov] +ChargeReady(Vector2)[ov] +ChargedEmber(Vector2)
**CascadeGlobalItem.cs** uses: YoyoGlobalItem
  class CascadeGlobalItem : YoyoGlobalItem
    #YoyoItemType:int[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**CascadeProjectile.cs** uses: CascadeFx, CascadeTrick, CascadeTuning, SleeperHoldTrick, YoyoChargeOutline, YoyoFx, YoyoProjectile, YoyoState, YoyoTrick, YoyoTuning
  class CascadeProjectile : YoyoProjectile
    +Texture:string[ov] +YoyoItemType:int[ov] #CreateTuning()[ov] #CreateFx()[ov] #CreateTrick(YoyoTuning)[ov] #CreateRightTrick(YoyoTuning)[ov] +PostAI()[ov] #StringColors(out Color,out Color,out Color)[ov] +PreDraw(ref Color)[ov]
**CascadeTrick.cs** uses: CascadeBlastProjectile, CascadeTuning, PopPhase, PopTheClutchTrick, YoyoProjectile, YoyoTuning
  class CascadeTrick : PopTheClutchTrick
    +ChargedPop:bool +Begin(YoyoProjectile,bool)[ov] +OnHit(YoyoProjectile,NPC)[ov] +OnRetract(YoyoProjectile)[ov]
**CascadeTuning.cs** uses: IChargeOutlineTuning, IForwardPassTuning, IPopTheClutchTuning, ISleeperTuning, YoyoTuning
  class CascadeTuning : YoyoTuning, IPopTheClutchTuning, IForwardPassTuning, ISleeperTuning, IChargeOutlineTuning
    +TexturePath:string[ov] +RopeLengthPx:float[ov] +RopePoints:int[ov] +RopeSlackFactor:float[ov] +RopeExtraSlack:float[ov] +RopeGravity:float[ov] +RopeTightenSpeed:float[ov] +RopeMinLength:float[ov] +RopeDamping:float[ov] +RopeIterations:int[ov] +RopeCollides:bool[ov] +RopeSubdivisions:int[ov] +RopeWidth:float[ov] +RopeOutlineWidth:float[ov] +RopeColor:Color[ov] +RopeAltColor:Color[ov] +RopeOutlineColor:Color[ov] +HitboxSize:int[ov] +HitCooldownTicks:int[ov] +ArmFollow:float[ov] +SyncEveryTicks:int[ov] +UseSlopes:bool[ov] +CollisionStepPx:float[ov] +SweepHits:bool[ov] +RopeWraps:bool[ov] +RopeWrapMaxPivots:int[ov] +RopeWrapClearancePx:float[ov] +RopeWrapSnapSpeed:float[ov] +IdleRestTicks:int[ov] +IdleDropTicks:int[ov] +IdleSpinTicks:int[ov] +IdleRaiseTicks:int[ov] +IdleDropPx:float[ov] +IdleSwayPx:float[ov] +IdleSpinRestSpeed:float[ov] +IdleSpinSpeed:float[ov] +IdleArmRestDeg:float[ov] +IdleArmDropDeg:float[ov] +ThrowArmStartDeg:float[ov] +ThrowArmBlendTicks:int[ov] +CatchArmDeg:float[ov] +CatchArmBlendDistance:float[ov] +ReleaseGraceTicks:int[ov] +RethrowDelayTicks:int[ov] +ReturnStartSpeed:float[ov] +ReturnAccel:float[ov] +ReturnMaxSpeed:float[ov] +CatchDistance:float[ov] +ReturnSpinSpeed:float[ov] +SpinPerPixel:float[ov] +HitShake:float[ov] +Afterimages:bool[ov] +AfterimageTicks:int[ov] +AfterimageMinScale:float[ov] +AfterimageMinSpeed:float[ov] +AfterimageColor:Color[ov] +PopWindupTicks:int +PopDangleBackPx:float +PopDangleDownPx:float +PopDangleSwayPx:float +PopDangleDropTicks:int +PopWindupArmDeg:float +PopWindupSpinStart:float +PopWindupSpinMax:float +PopWindupSpinCurve:float +PopPasses:int +PopPassTicks:int +PopThrowBlendTicks:int +PopRecallStartSpeed:float +PopRecallAccel:float +PopRecallMaxSpeed:float +PopRecallArrivePx:float +PopResetHitsPerPass:bool +PopHoldToWindup:bool +ForwardPassTicks:int +ForwardPassWidthRatio:float +ForwardPassReachMargin:float +ForwardPassEase:float +ForwardPassThroughPlatforms:bool +ForwardPassBlockedReturnHurts:bool +SleeperDropPx:float +SleeperDropTicks:int +SleeperSwayPx:float +SleeperChargeTicks:int +SleeperStartSpin:float +SleeperMaxSpin:float +SleeperSpinCurve:float +SleeperArmDeg:float +OutlineWidth:float +OutlinePulseTicks:int +OutlineMin:float +OutlineMax:float +OutlineEase:float +GlowScale:float +GlowAlpha:float +OutlineColor:Color +OutlineCoreColor:Color +ChargedRopeColor:Color +ChargedRopeAltColor:Color +ChargedRopeOutlineColor:Color +FireRopeFlickerSpeed:float +EmberChanceWaiting:float +EmberChanceFlying:float +LightRed:float +LightGreen:float +LightBlue:float +PopOnFireTicks:int +BlastDamageFraction:float +BlastKnockbackScale:float +BlastRadiusPx:float +BlastTicks:int +BlastOnFireTicks:int +BlastShake:float +BlastSparks:int +BlastSmoke:int

### Content/Weapons/Melee/PreHardmode/Yoyos/Code1/
**Code1Fx.cs** uses: YoyoFx
  class Code1Fx : YoyoFx
    #ChipDust:int[ov] +Throw(Vector2,int)[ov]
**Code1GlobalItem.cs** uses: YoyoGlobalItem
  class Code1GlobalItem : YoyoGlobalItem
    #YoyoItemType:int[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**Code1Projectile.cs** uses: Code1Fx, Code1Trick, Code1Tuning, YoyoFx, YoyoProjectile, YoyoTrick, YoyoTuning
  class Code1Projectile : YoyoProjectile
    +Texture:string[ov] +YoyoItemType:int[ov] #CreateTuning()[ov] #CreateFx()[ov] #CreateTrick(YoyoTuning)[ov]
**Code1Trick.cs** uses: ForwardPassTrick, YoyoTuning
  class Code1Trick : ForwardPassTrick
**Code1Tuning.cs** uses: IForwardPassTuning, YoyoTuning
  class Code1Tuning : YoyoTuning, IForwardPassTuning
    +TexturePath:string[ov] +RopeLengthPx:float[ov] +RopePoints:int[ov] +RopeSlackFactor:float[ov] +RopeExtraSlack:float[ov] +RopeGravity:float[ov] +RopeTightenSpeed:float[ov] +RopeMinLength:float[ov] +RopeDamping:float[ov] +RopeIterations:int[ov] +RopeCollides:bool[ov] +RopeSubdivisions:int[ov] +RopeWidth:float[ov] +RopeOutlineWidth:float[ov] +RopeColor:Color[ov] +RopeAltColor:Color[ov] +RopeOutlineColor:Color[ov] +HitboxSize:int[ov] +HitCooldownTicks:int[ov] +ArmFollow:float[ov] +SyncEveryTicks:int[ov] +UseSlopes:bool[ov] +CollisionStepPx:float[ov] +SweepHits:bool[ov] +RopeWraps:bool[ov] +RopeWrapMaxPivots:int[ov] +RopeWrapClearancePx:float[ov] +RopeWrapSnapSpeed:float[ov] +IdleRestTicks:int[ov] +IdleDropTicks:int[ov] +IdleSpinTicks:int[ov] +IdleRaiseTicks:int[ov] +IdleDropPx:float[ov] +IdleSwayPx:float[ov] +IdleSpinRestSpeed:float[ov] +IdleSpinSpeed:float[ov] +IdleArmRestDeg:float[ov] +IdleArmDropDeg:float[ov] +ThrowArmStartDeg:float[ov] +ThrowArmBlendTicks:int[ov] +CatchArmDeg:float[ov] +CatchArmBlendDistance:float[ov] +ReleaseGraceTicks:int[ov] +RethrowDelayTicks:int[ov] +ReturnStartSpeed:float[ov] +ReturnAccel:float[ov] +ReturnMaxSpeed:float[ov] +CatchDistance:float[ov] +ReturnSpinSpeed:float[ov] +SpinPerPixel:float[ov] +HitShake:float[ov] +Afterimages:bool[ov] +AfterimageTicks:int[ov] +AfterimageMinScale:float[ov] +AfterimageMinSpeed:float[ov] +AfterimageColor:Color[ov] +ForwardPassTicks:int +ForwardPassWidthRatio:float +ForwardPassReachMargin:float +ForwardPassEase:float +ForwardPassThroughPlatforms:bool +ForwardPassBlockedReturnHurts:bool

### Content/Weapons/Melee/PreHardmode/Yoyos/HiveFive/
**HiveFiveFx.cs** uses: YoyoFx
  class HiveFiveFx : YoyoFx
    #ChipDust:int[ov] +SpinWhoosh(Vector2,float)[ov] +Charging(Vector2,float)[ov] +ChargeReady(Vector2)[ov] +ChargedDrip(Vector2) +BeeBurst(Vector2) +SpinTrail(Vector2,Vector2,float)[ov]
**HiveFiveGlobalItem.cs** uses: YoyoGlobalItem
  class HiveFiveGlobalItem : YoyoGlobalItem
    #YoyoItemType:int[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**HiveFiveProjectile.cs** uses: DetachedTrails, HiveFiveFx, HiveFiveTrailStyle, HiveFiveTrick, HiveFiveTuning, PixelTrail, SleeperHoldTrick, YoyoChargeOutline, YoyoFx, YoyoProjectile, YoyoState, YoyoTrick, YoyoTuning
  class HiveFiveProjectile : YoyoProjectile
    +Texture:string[ov] +YoyoItemType:int[ov] #CreateTuning()[ov] #CreateFx()[ov] #CreateTrick(YoyoTuning)[ov] #CreateRightTrick(YoyoTuning)[ov] +PostAI()[ov] #StringColors(out Color,out Color,out Color)[ov] +PreDraw(ref Color)[ov] +OnKill(int)[ov]
**HiveFiveTrailStyle.cs** uses: HiveFiveTuning, PixelTrail, PixelTrailStyle
  class HiveFiveTrailStyle : PixelTrailStyle
    +Grid:float[ov] +LifeTicks:int[ov] +Layers:int[ov] +Jitter:float[ov] +GetWidth(int,float)[ov] +GetColor(int,float)[ov] +Update(PixelTrail)[ov]
**HiveFiveTrick.cs** uses: AroundTheWorldTrick, HiveFiveFx, HiveFiveTuning, YoyoProjectile, YoyoTuning
  class HiveFiveTrick : AroundTheWorldTrick
    #Spins:int[ov] +TrailActive:bool +Begin(YoyoProjectile,bool)[ov] +Tick(YoyoProjectile)[ov] +OnHit(YoyoProjectile,NPC)[ov] +OnRetract(YoyoProjectile)[ov]
**HiveFiveTuning.cs** uses: IAroundTheWorldTuning, IChargeOutlineTuning, ISleeperTuning, YoyoTuning
  class HiveFiveTuning : YoyoTuning, IAroundTheWorldTuning, ISleeperTuning, IChargeOutlineTuning
    +TexturePath:string[ov] +RopeLengthPx:float[ov] +RopePoints:int[ov] +RopeSlackFactor:float[ov] +RopeExtraSlack:float[ov] +RopeGravity:float[ov] +RopeTightenSpeed:float[ov] +RopeMinLength:float[ov] +RopeDamping:float[ov] +RopeIterations:int[ov] +RopeCollides:bool[ov] +RopeSubdivisions:int[ov] +RopeWidth:float[ov] +RopeOutlineWidth:float[ov] +RopeColor:Color[ov] +RopeAltColor:Color[ov] +RopeOutlineColor:Color[ov] +HitboxSize:int[ov] +HitCooldownTicks:int[ov] +ArmFollow:float[ov] +SyncEveryTicks:int[ov] +UseSlopes:bool[ov] +CollisionStepPx:float[ov] +SweepHits:bool[ov] +RopeWraps:bool[ov] +RopeWrapMaxPivots:int[ov] +RopeWrapClearancePx:float[ov] +RopeWrapSnapSpeed:float[ov] +IdleRestTicks:int[ov] +IdleDropTicks:int[ov] +IdleSpinTicks:int[ov] +IdleRaiseTicks:int[ov] +IdleDropPx:float[ov] +IdleSwayPx:float[ov] +IdleSpinRestSpeed:float[ov] +IdleSpinSpeed:float[ov] +IdleArmRestDeg:float[ov] +IdleArmDropDeg:float[ov] +ThrowArmStartDeg:float[ov] +ThrowArmBlendTicks:int[ov] +CatchArmDeg:float[ov] +CatchArmBlendDistance:float[ov] +ReleaseGraceTicks:int[ov] +RethrowDelayTicks:int[ov] +ReturnStartSpeed:float[ov] +ReturnAccel:float[ov] +ReturnMaxSpeed:float[ov] +CatchDistance:float[ov] +ReturnSpinSpeed:float[ov] +SpinPerPixel:float[ov] +HitShake:float[ov] +Afterimages:bool[ov] +AfterimageTicks:int[ov] +AfterimageMinScale:float[ov] +AfterimageMinSpeed:float[ov] +AfterimageColor:Color[ov] +AroundSpins:int +AroundReachMargin:float +AroundStartRadiusPx:float +AroundFlingTicks:int +AroundStartSpeed:float +AroundTopSpeed:float +AroundAccelTicks:int +AroundEndSpeed:float +AroundCatchRadiusPx:float +AroundArmBaseDeg:float +AroundArmUpDeg:float +AroundArmDownDeg:float +AroundSpriteSpin:float +AroundThroughBlocks:bool +AroundWhooshPerTurn:int +ChargedSpins:int +SleeperDropPx:float +SleeperDropTicks:int +SleeperSwayPx:float +SleeperChargeTicks:int +SleeperStartSpin:float +SleeperMaxSpin:float +SleeperSpinCurve:float +SleeperArmDeg:float +HoneyTrailGrid:float +HoneyTrailLifeTicks:int +HoneyTrailWidth:float +HoneyTrailSamplesPerTick:int +HoneyTrailJitter:float +HoneyTrailDripChance:float +HoneyTrailOuterColor:Color +HoneyTrailCoreColor:Color +BeeIntervalTicks:int +BeeMaxPerSpin:int +BeeSpeed:float +BeeDamageFraction:float +GiantBeeChance:float +GiantBeeDamageFraction:float +HoneyPerHitTicks:int +HoneyBuffMaxTicks:int +OutlineWidth:float +OutlinePulseTicks:int +OutlineMin:float +OutlineMax:float +OutlineEase:float +GlowScale:float +GlowAlpha:float +OutlineColor:Color +OutlineCoreColor:Color +ChargedRopeColor:Color +ChargedRopeAltColor:Color +ChargedRopeOutlineColor:Color

### Content/Weapons/Melee/PreHardmode/Yoyos/Malaise/
**MalaiseFx.cs** uses: CameraShake, LoopYoyoFx
  class MalaiseFx : LoopYoyoFx
    #ChipDust:int[ov] +Throw(Vector2,int)[ov] +LoopCatch(Vector2)[ov] +LoopShred(Vector2,float)[ov] +LoopClose(Vector2)[ov] +RockTriangle(Vector2,Vector2,Vector2) +RockSwingEnd(Vector2,float) +RockSwingTrail(Vector2,Vector2,float) +RockRelease(Vector2,Vector2,bool)
**MalaiseGlobalItem.cs** uses: YoyoGlobalItem
  class MalaiseGlobalItem : YoyoGlobalItem
    #YoyoItemType:int[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**MalaiseProjectile.cs** uses: LoopYoyoProjectile, MalaiseFx, MalaiseTrick, MalaiseTuning, YoyoFx, YoyoTrick, YoyoTuning
  class MalaiseProjectile : LoopYoyoProjectile
    +Texture:string[ov] +YoyoItemType:int[ov] #CreateTuning()[ov] #CreateFx()[ov] #CreateTrick(YoyoTuning)[ov]
**MalaiseRockTrick.cs** uses: LoopYoyoFx, LoopYoyoProjectile, MalaiseFx, MalaiseTuning, ManOnTrapezeTrick, NpcHold, SegmentHit, Snarable, YoyoLoop, YoyoProjectile, YoyoTuning
  class MalaiseRockTrick : ManOnTrapezeTrick
    +Name:string[ov] +Begin(YoyoProjectile,bool)[ov] +Tick(YoyoProjectile)[ov] #BeginLoop(YoyoProjectile,LoopYoyoProjectile,int,Vector2)[ov] +OnRetract(YoyoProjectile)[ov] #Confuse(NPC) +StringPath(YoyoProjectile,List<Vector2>)[ov] +SpinStep(YoyoProjectile)[ov] +RopeTaut(YoyoProjectile)[ov]
**MalaiseTrick.cs** uses: MalaiseRockTrick, MalaiseTuning, YoyoProjectile, YoyoTuning
  class MalaiseTrick : MalaiseRockTrick
    #OnLoopEnd(YoyoProjectile,NPC,Vector2,bool)[ov]
**MalaiseTuning.cs** uses: IForwardPassTuning, ILoopTuning, YoyoTuning
  class MalaiseTuning : YoyoTuning, IForwardPassTuning, ILoopTuning
    +TexturePath:string[ov] +RopeLengthPx:float[ov] +RopePoints:int[ov] +RopeSlackFactor:float[ov] +RopeExtraSlack:float[ov] +RopeGravity:float[ov] +RopeTightenSpeed:float[ov] +RopeMinLength:float[ov] +RopeDamping:float[ov] +RopeIterations:int[ov] +RopeCollides:bool[ov] +RopeSubdivisions:int[ov] +RopeWidth:float[ov] +RopeOutlineWidth:float[ov] +RopeColor:Color[ov] +RopeAltColor:Color[ov] +RopeOutlineColor:Color[ov] +HitboxSize:int[ov] +HitCooldownTicks:int[ov] +ArmFollow:float[ov] +SyncEveryTicks:int[ov] +UseSlopes:bool[ov] +CollisionStepPx:float[ov] +SweepHits:bool[ov] +RopeWraps:bool[ov] +RopeWrapMaxPivots:int[ov] +RopeWrapClearancePx:float[ov] +RopeWrapSnapSpeed:float[ov] +IdleRestTicks:int[ov] +IdleDropTicks:int[ov] +IdleSpinTicks:int[ov] +IdleRaiseTicks:int[ov] +IdleDropPx:float[ov] +IdleSwayPx:float[ov] +IdleSpinRestSpeed:float[ov] +IdleSpinSpeed:float[ov] +IdleArmRestDeg:float[ov] +IdleArmDropDeg:float[ov] +ThrowArmStartDeg:float[ov] +ThrowArmBlendTicks:int[ov] +CatchArmDeg:float[ov] +CatchArmBlendDistance:float[ov] +ReleaseGraceTicks:int[ov] +RethrowDelayTicks:int[ov] +ReturnStartSpeed:float[ov] +ReturnAccel:float[ov] +ReturnMaxSpeed:float[ov] +CatchDistance:float[ov] +ReturnSpinSpeed:float[ov] +SpinPerPixel:float[ov] +HitShake:float[ov] +Afterimages:bool[ov] +AfterimageTicks:int[ov] +AfterimageMinScale:float[ov] +AfterimageMinSpeed:float[ov] +AfterimageColor:Color[ov] +ForwardPassTicks:int +ForwardPassWidthRatio:float +ForwardPassReachMargin:float +ForwardPassEase:float +ForwardPassThroughPlatforms:bool +ForwardPassBlockedReturnHurts:bool +LassoMinReachPx:float +LassoTouchPaddingPx:float +LoopCatchTicks:int +LoopConstrictTicks:int +LoopWalkSpeedPx:float +LoopGapPx:float +LoopMinHandDistancePx:float +LoopRadiusPadPx:float +LoopMinRadiusPx:float +LoopMaxRadiusPx:float +LoopCloseRadiusPx:float +LoopSpinSpeed:float +LoopStringStepPx:float +LoopArcSamples:int +SnareMaxSizePx:float +ShredIntervalTicks:int +ShredDamageFraction:float +ShredShake:float +ConfusedTicks:int +SeekRadiusPx:float +SeekMinRadiusFraction:float +SeekReachMarginPx:float +SeekTicks:int +SeekStartSpeedPx:float +SeekSpeedPx:float +SeekAccelPx:float +SeekTurnRate:float +SeekTouchPadPx:float +WrapRadiusScale:float +WrapRadiusMinPx:float +WrapRadiusMaxPx:float +WrapGrowTicks:int +HookTicks:int +HookArriveScale:float +PendulumStartTicks:int +PendulumEndTicks:int +PendulumSpeedUpTicks:int +PendulumRampInTicks:int +PendulumSwing:float +PendulumMinTicks:int +MaxHoldTicks:int +BreakStretch:float +RockSpinSpeed:float +FaceDeadzonePx:float +FliesThroughBlocks:bool +HoldEnemies:bool

### Content/Weapons/Melee/PreHardmode/Yoyos/Rally/
**RallyFx.cs** uses: YoyoFx
  class RallyFx : YoyoFx
    #ChipDust:int[ov] +Throw(Vector2,int)[ov] +Crack(Vector2,int)[v] +Break(Vector2)[v] +ShardTrail(Vector2,Vector2)[v] +ShardBounce(Vector2,float)[v] +ShardHit(Vector2)[v] +ShardBreak(Vector2)[v]
**RallyGlobalItem.cs** uses: YoyoGlobalItem
  class RallyGlobalItem : YoyoGlobalItem
    #YoyoItemType:int[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**RallyProjectile.cs** uses: PixelLine, RallyFx, RallyShellShardProjectile, RallyTrick, RallyTuning, YoyoFx, YoyoProjectile, YoyoShake, YoyoTrick, YoyoTuning
  class RallyProjectile : YoyoProjectile
    +Texture:string[ov] +YoyoItemType:int[ov] +Cracks:int #CreateTuning()[ov] #CreateFx()[ov] #CreateTrick(YoyoTuning)[ov] +SendExtraAI(BinaryWriter)[ov] +ReceiveExtraAI(BinaryReader)[ov] +Crack() +AI()[ov] #GetTexture()[ov] +PostDraw(Color)[ov]
**RallyShellShardProjectile.cs** uses: RallyFx, RallyTuning, RemoteHitTracker
  class RallyShellShardProjectile : ModProjectile
    +Texture:string[ov] +Load()[ov] +Unload()[ov] +AI()[ov] +OnTileCollide(Vector2)[ov] +OnHitNPC(NPC,HitInfo,int)[ov] +OnKill(int)[ov] +PreDraw(ref Color)[ov]
**RallyTrick.cs** uses: ForwardPassTrick, RallyProjectile, RallyTuning, YoyoProjectile, YoyoTuning
  class RallyTrick : ForwardPassTrick
    +OnHit(YoyoProjectile,NPC)[ov]
**RallyTuning.cs** uses: IForwardPassTuning, YoyoTuning
  class RallyTuning : YoyoTuning, IForwardPassTuning
    +TexturePath:string[ov] +Crack1TexturePath:string +Crack2TexturePath:string +ShardTexturePath:string +RopeLengthPx:float[ov] +RopePoints:int[ov] +RopeSlackFactor:float[ov] +RopeExtraSlack:float[ov] +RopeGravity:float[ov] +RopeTightenSpeed:float[ov] +RopeMinLength:float[ov] +RopeDamping:float[ov] +RopeIterations:int[ov] +RopeCollides:bool[ov] +RopeSubdivisions:int[ov] +RopeWidth:float[ov] +RopeOutlineWidth:float[ov] +RopeColor:Color[ov] +RopeAltColor:Color[ov] +RopeOutlineColor:Color[ov] +HitboxSize:int[ov] +HitCooldownTicks:int[ov] +ArmFollow:float[ov] +SyncEveryTicks:int[ov] +UseSlopes:bool[ov] +CollisionStepPx:float[ov] +SweepHits:bool[ov] +RopeWraps:bool[ov] +RopeWrapMaxPivots:int[ov] +RopeWrapClearancePx:float[ov] +RopeWrapSnapSpeed:float[ov] +IdleRestTicks:int[ov] +IdleDropTicks:int[ov] +IdleSpinTicks:int[ov] +IdleRaiseTicks:int[ov] +IdleDropPx:float[ov] +IdleSwayPx:float[ov] +IdleSpinRestSpeed:float[ov] +IdleSpinSpeed:float[ov] +IdleArmRestDeg:float[ov] +IdleArmDropDeg:float[ov] +ThrowArmStartDeg:float[ov] +ThrowArmBlendTicks:int[ov] +CatchArmDeg:float[ov] +CatchArmBlendDistance:float[ov] +ReleaseGraceTicks:int[ov] +RethrowDelayTicks:int[ov] +ReturnStartSpeed:float[ov] +ReturnAccel:float[ov] +ReturnMaxSpeed:float[ov] +CatchDistance:float[ov] +ReturnSpinSpeed:float[ov] +SpinPerPixel:float[ov] +HitShake:float[ov] +Afterimages:bool[ov] +AfterimageTicks:int[ov] +AfterimageMinScale:float[ov] +AfterimageMinSpeed:float[ov] +AfterimageColor:Color[ov] +ForwardPassTicks:int +ForwardPassWidthRatio:float +ForwardPassReachMargin:float +ForwardPassEase:float +ForwardPassThroughPlatforms:bool +ForwardPassBlockedReturnHurts:bool +CrackHitsToBreak:int +MaxCountedHitsPerSwing:int +BreakShake:float +ShellShardCount:int +ShardDamageFactor:float +ShardMaxHits:int +ShardLaunchSpeedMin:float +ShardLaunchSpeedMax:float +ShardLaunchUp:float +ShardInheritVelocity:float +ShardGravity:float +ShardMaxFallSpeed:float +ShardAirDrag:float +ShardBounceDamp:float +ShardRestSpeed:float +ShardGroundFriction:float +ShardSpin:float +ShardLifeTicks:int +ShardFadeTicks:int +ShardSize:int

### Content/Weapons/Melee/PreHardmode/Yoyos/Valor/
**ValorAroundTheWorldTrick.cs** uses: AroundTheWorldTrick, YoyoTuning
  class ValorAroundTheWorldTrick : AroundTheWorldTrick
**ValorFx.cs** uses: YoyoFx
  class ValorFx : YoyoFx
    #ChipDust:int[ov] #ChipsPerHit:int[v] +Hit(Vector2,int)[ov] +Throw(Vector2,int)[ov] +Charging(Vector2,float)[ov]
**ValorGlobalItem.cs** uses: YoyoGlobalItem
  class ValorGlobalItem : YoyoGlobalItem
    #YoyoItemType:int[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**ValorProjectile.cs** uses: ValorAroundTheWorldTrick, ValorFx, ValorTrick, ValorTuning, YoyoFx, YoyoProjectile, YoyoTrick, YoyoTuning
  class ValorProjectile : YoyoProjectile
    +Texture:string[ov] +YoyoItemType:int[ov] #CreateTuning()[ov] #CreateFx()[ov] #CreateTrick(YoyoTuning)[ov] #CreateRightTrick(YoyoTuning)[ov]
**ValorTrick.cs** uses: PopTheClutchTrick, YoyoTuning
  class ValorTrick : PopTheClutchTrick
**ValorTuning.cs** uses: IAroundTheWorldTuning, IForwardPassTuning, IPopTheClutchTuning, YoyoTuning
  class ValorTuning : YoyoTuning, IPopTheClutchTuning, IForwardPassTuning, IAroundTheWorldTuning
    +TexturePath:string[ov] +RopeLengthPx:float[ov] +RopePoints:int[ov] +RopeSlackFactor:float[ov] +RopeExtraSlack:float[ov] +RopeGravity:float[ov] +RopeTightenSpeed:float[ov] +RopeMinLength:float[ov] +RopeDamping:float[ov] +RopeIterations:int[ov] +RopeCollides:bool[ov] +RopeSubdivisions:int[ov] +RopeWidth:float[ov] +RopeOutlineWidth:float[ov] +RopeColor:Color[ov] +RopeAltColor:Color[ov] +RopeOutlineColor:Color[ov] +HitboxSize:int[ov] +HitCooldownTicks:int[ov] +ArmFollow:float[ov] +SyncEveryTicks:int[ov] +UseSlopes:bool[ov] +CollisionStepPx:float[ov] +SweepHits:bool[ov] +RopeWraps:bool[ov] +RopeWrapMaxPivots:int[ov] +RopeWrapClearancePx:float[ov] +RopeWrapSnapSpeed:float[ov] +IdleRestTicks:int[ov] +IdleDropTicks:int[ov] +IdleSpinTicks:int[ov] +IdleRaiseTicks:int[ov] +IdleDropPx:float[ov] +IdleSwayPx:float[ov] +IdleSpinRestSpeed:float[ov] +IdleSpinSpeed:float[ov] +IdleArmRestDeg:float[ov] +IdleArmDropDeg:float[ov] +ThrowArmStartDeg:float[ov] +ThrowArmBlendTicks:int[ov] +CatchArmDeg:float[ov] +CatchArmBlendDistance:float[ov] +ReleaseGraceTicks:int[ov] +RethrowDelayTicks:int[ov] +ReturnStartSpeed:float[ov] +ReturnAccel:float[ov] +ReturnMaxSpeed:float[ov] +CatchDistance:float[ov] +ReturnSpinSpeed:float[ov] +SpinPerPixel:float[ov] +HitShake:float[ov] +Afterimages:bool[ov] +AfterimageTicks:int[ov] +AfterimageMinScale:float[ov] +AfterimageMinSpeed:float[ov] +AfterimageColor:Color[ov] +PopWindupTicks:int +PopDangleBackPx:float +PopDangleDownPx:float +PopDangleSwayPx:float +PopDangleDropTicks:int +PopWindupArmDeg:float +PopWindupSpinStart:float +PopWindupSpinMax:float +PopWindupSpinCurve:float +PopPasses:int +PopPassTicks:int +PopThrowBlendTicks:int +PopRecallStartSpeed:float +PopRecallAccel:float +PopRecallMaxSpeed:float +PopRecallArrivePx:float +PopResetHitsPerPass:bool +PopHoldToWindup:bool +ForwardPassTicks:int +ForwardPassWidthRatio:float +ForwardPassReachMargin:float +ForwardPassEase:float +ForwardPassThroughPlatforms:bool +ForwardPassBlockedReturnHurts:bool +AroundSpins:int +AroundReachMargin:float +AroundStartRadiusPx:float +AroundFlingTicks:int +AroundStartSpeed:float +AroundTopSpeed:float +AroundAccelTicks:int +AroundEndSpeed:float +AroundCatchRadiusPx:float +AroundArmBaseDeg:float +AroundArmUpDeg:float +AroundArmDownDeg:float +AroundSpriteSpin:float +AroundThroughBlocks:bool +AroundWhooshPerTurn:int

### Content/Weapons/Melee/PreHardmode/Yoyos/WoodenYoyo/
**WoodenYoyoFx.cs** uses: YoyoFx
  class WoodenYoyoFx : YoyoFx
    #ChipDust:int[ov]
**WoodenYoyoGlobalItem.cs** uses: YoyoGlobalItem
  class WoodenYoyoGlobalItem : YoyoGlobalItem
    #YoyoItemType:int[ov] +ModifyTooltips(Item,List<TooltipLine>)[ov]
**WoodenYoyoProjectile.cs** uses: WoodenYoyoFx, WoodenYoyoTrick, WoodenYoyoTuning, YoyoFx, YoyoProjectile, YoyoTrick, YoyoTuning
  class WoodenYoyoProjectile : YoyoProjectile
    +Texture:string[ov] +YoyoItemType:int[ov] #CreateTuning()[ov] #CreateFx()[ov] #CreateTrick(YoyoTuning)[ov]
**WoodenYoyoTrick.cs** uses: WalkTheDogTrick, YoyoTuning
  class WoodenYoyoTrick : WalkTheDogTrick
**WoodenYoyoTuning.cs** uses: IWalkTheDogTuning, YoyoTuning
  class WoodenYoyoTuning : YoyoTuning, IWalkTheDogTuning
    +TexturePath:string[ov] +RopeLengthPx:float[ov] +RopePoints:int[ov] +RopeSlackFactor:float[ov] +RopeExtraSlack:float[ov] +RopeGravity:float[ov] +RopeTightenSpeed:float[ov] +RopeMinLength:float[ov] +RopeDamping:float[ov] +RopeIterations:int[ov] +RopeCollides:bool[ov] +RopeSubdivisions:int[ov] +RopeWidth:float[ov] +RopeOutlineWidth:float[ov] +RopeColor:Color[ov] +RopeAltColor:Color[ov] +RopeOutlineColor:Color[ov] +HitboxSize:int[ov] +HitCooldownTicks:int[ov] +ArmFollow:float[ov] +SyncEveryTicks:int[ov] +UseSlopes:bool[ov] +CollisionStepPx:float[ov] +SweepHits:bool[ov] +RopeWraps:bool[ov] +RopeWrapMaxPivots:int[ov] +RopeWrapClearancePx:float[ov] +RopeWrapSnapSpeed:float[ov] +IdleRestTicks:int[ov] +IdleDropTicks:int[ov] +IdleSpinTicks:int[ov] +IdleRaiseTicks:int[ov] +IdleDropPx:float[ov] +IdleSwayPx:float[ov] +IdleSpinRestSpeed:float[ov] +IdleSpinSpeed:float[ov] +IdleArmRestDeg:float[ov] +IdleArmDropDeg:float[ov] +ThrowArmStartDeg:float[ov] +ThrowArmBlendTicks:int[ov] +CatchArmDeg:float[ov] +CatchArmBlendDistance:float[ov] +ReleaseGraceTicks:int[ov] +RethrowDelayTicks:int[ov] +ReturnStartSpeed:float[ov] +ReturnAccel:float[ov] +ReturnMaxSpeed:float[ov] +CatchDistance:float[ov] +ReturnSpinSpeed:float[ov] +SpinPerPixel:float[ov] +HitShake:float[ov] +Afterimages:bool[ov] +AfterimageTicks:int[ov] +AfterimageMinScale:float[ov] +AfterimageMinSpeed:float[ov] +AfterimageColor:Color[ov] +WalkHitsPerThrow:int +WalkThrowDownSpeed:float +WalkThrowForwardSpeed:float +WalkSwitchDeadzonePx:float +WalkGravity:float +WalkMaxFall:float +WalkSpeed:float +WalkAccel:float +WalkAirAccel:float +WalkLandBounce:float +WalkBounceMinImpact:float +WalkHopSpeed:float +WalkHopCooldownTicks:int +WalkHitRecoil:float +WalkHitHop:float

## Non-code files (png omitted; sprites follow <Name>_On/_Off/_On_FirstLiquid naming)
- (root)/: .gitattributes, .gitignore, LICENSE; IsmailsWeaponReworks.csproj; README.md; build.txt, description.txt, description_workshop.txt
- Assets/Sounds/: BloodSpill.wav, BlowingAir.wav, BubblingWater.wav, ElectricEel.wav, Stab.wav, WrenchReel.wav
- Assets/Sounds/BoneSword/: BoneBreak1.wav, BoneBreak2.wav, BonePickup1.wav, BonePickup2.wav, BonePickup3.wav, SwordRegrow1.wav, SwordRegrow2.wav
- Assets/Sounds/Candy/: CandyBreak1.wav, CandyBreak2.wav, CandyBreak3.wav, CandyExplode.wav, CandyPickup.wav
- Assets/Sounds/Cough/: FemaleCough1.wav, FemaleCough2.wav, MaleCough1.wav, MaleCough2.wav
- Assets/Sounds/FabricTear/: FabricTear1.wav, FabricTear2.wav, FabricTear3.wav, FabricTear4.wav, FabricTear5.wav
- Assets/Sounds/Inhale/: FemaleInhale1.wav, FemaleInhale2.wav, MaleInhale1.wav, MaleInhale2.wav
- Assets/Sounds/MetalBonk/: MetalBonk1.wav, MetalBonk2.wav
- Assets/Sounds/MetalHit/: MetalHit1.wav, MetalHit2.wav, MetalHit3.wav
- Assets/Sounds/MetalSword/: MetalSword1.wav, MetalSword2.wav, MetalSword3.wav
- Assets/Sounds/Ratchet/: RatchetCharge1.wav, RatchetCharge2.wav, RatchetCharge3.wav, RatchetCharge4.wav, RatchetCharge5.wav, RatchetClick.wav
- Assets/Sounds/RulerBreak/: RulerBreak1.wav, RulerBreak2.wav, RulerBreak3.wav, RulerBreak4.wav, RulerBreak5.wav, RulerBreak6.wav
- Assets/Sounds/RulerGrow/: RulerGrow1.wav, RulerGrow2.wav, RulerGrow3.wav, RulerGrow4.wav, RulerGrow5.wav
- Assets/Sounds/Scissors/: ScissorSwingHit1.wav, ScissorSwingHit2.wav, ScissorSwingHit3.wav, ScissorsSnap1.wav, ScissorsSnap2.wav, ScissorsSnap3.wav
- Assets/Sounds/Slap/: Slap1.wav, Slap2.wav
- Assets/Sounds/Umbrella/: UmbrellaClose.wav, UmbrellaOpen.wav
- Assets/Sounds/WoodSplit/: WoodSplit1.wav, WoodSplit2.wav, WoodSplit3.wav, WoodSplit4.wav
- Effects/: DarkFlameOrb.fx, PixelGlow.fx; PixelShared.fxh; DarkFlameOrb.xnb, PixelGlow.xnb
- Localization/: en-US_Mods.IsmailsWeaponReworks.hjson
- Properties/: launchSettings.json
- docs/: ROADMAP.md
- tools/: bisect_shader.ps1, check_shader.ps1, check_shader_dx9.ps1, compile_shader.ps1, flatten_shader.ps1, patch_engine.ps1
