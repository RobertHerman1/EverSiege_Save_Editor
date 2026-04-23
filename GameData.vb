Namespace EverSiegeSaveEditor
    Public Module GameData
        ' Evil Factions (Main Bosses)
        Public ReadOnly EvilFactions As New Dictionary(Of String, String) From {
            {"Dreadwing (Dragon Zombie)", "/Game/Blueprint/Data/EvilFaction/PDA_EvilFaction_Zombi"},
            {"Kadath (Necromancer)", "/Game/Blueprint/Data/EvilFaction/PDA_EvilFaction_Necro"},
            {"Leskard (Vampire Lord)", "/Game/Blueprint/Data/EvilFaction/PDA_EvilFaction_Vampire"}
        }

        ' Creature Lairs (Enemy Factions)
        Public ReadOnly CreatureLairs As New Dictionary(Of String, String) From {
            {"Gluttors (Ogre Burrow)", "/Game/Blueprint/Data/Place/CreatureLair/PDA_OgreBurrow"},
            {"Fateweavers (Spider Nest)", "/Game/Blueprint/Data/Place/CreatureLair/PDA_SpiderNest"},
            {"Dark Elves (Dark Elves Lair)", "/Game/Blueprint/Data/Place/CreatureLair/PDA_DarkElvesLair"},
            {"Vinewraith (Vinewraith Lair)", "/Game/Blueprint/Data/Place/CreatureLair/PDA_VinewraithLair"}
        }

        ' Elements for Lairs
        Public ReadOnly Elements As New Dictionary(Of String, String) From {
            {"Bleed", "Damage.Elemental.Bleed"},
            {"Poison", "Damage.Elemental.Poison"},
            {"Frost", "Damage.Elemental.Frost"},
            {"Fire", "Damage.Elemental.Fire"},
            {"Acid", "Damage.Elemental.Acid"},
            {"Thunder", "Damage.Elemental.Thunder"}
        }

        ' Strategic Points (Boons)
        Public ReadOnly StrategicPoints As New Dictionary(Of String, String) From {
            {"Wandering Trader", "/Game/Blueprint/Place/StrategicPoint/BP_WanderingTrader"},
            {"Drasilian Camp (Ent)", "/Game/Blueprint/QuestGiver/Camp/BP_NeutralCamp_Ent"},
            {"Sacred Order", "/Game/Blueprint/Place/StrategicPoint/Barony/BP_SP_SacredOrder"},
            {"Dungeon Entrance", "/Game/Blueprint/Place/Dungeon/BP_DungeonEntrance"},
            {"Totem Entrance", "/Game/Blueprint/Place/Dungeon/BP_TotemEntrance"},
            {"Sawmill", "/Game/Blueprint/Place/StrategicPoint/Barony/BP_SP_Sawmill"},
            {"Iron Mine", "/Game/Blueprint/Place/StrategicPoint/Barony/BP_SP_IronMine"},
            {"Alchemist Hut", "/Game/Blueprint/Place/StrategicPoint/Barony/BP_AlchemistHut"},
            {"Wizard School", "/Game/Blueprint/Place/StrategicPoint/Barony/BP_SP_WizardSchool"},
            {"Beast Master Den", "/Game/Blueprint/Place/StrategicPoint/Barony/BP_SP_BeastMasterDen"},
            {"Black Market", "/Game/Blueprint/Place/StrategicPoint/Barony/BP_BlackMarket"},
            {"Monastery", "/Game/Blueprint/Place/StrategicPoint/Barony/BP_SP_Monastery"},
            {"Stone Quarry", "/Game/Blueprint/Place/StrategicPoint/Barony/BP_SP_StoneQuarry"},
            {"Windmill", "/Game/Blueprint/Place/StrategicPoint/Barony/BP_SP_Windmill"},
            {"Verandiel (Quest Giver)", "/Game/Blueprint/QuestGiver/BP_QuestGiver_Verandiel"},
            {"Treasure Hunter (Quest Giver)", "/Game/Blueprint/QuestGiver/BP_QuestGiver_TreasureHunter"}
        }

        ' Distortions (Ascensions)
        Public ReadOnly Distortions As New Dictionary(Of String, String) From {
            {"No Follow (Forsaken Followers)", "/Game/Blueprint/Data/Ascension/DA_Ascension_NoFollow"},
            {"Sacred Expense", "/Game/Blueprint/Data/Ascension/DA_Ascension_SacredExpense"},
            {"Night Terrors", "/Game/Blueprint/Data/Ascension/NightTerror/DA_Ascension_NightTerrors1"},
            {"Survival Of The Strongest", "/Game/Blueprint/Data/Ascension/SuvivalOfTheStrongest/DA_Ascension_SurvivalOfTheStrongest"},
            {"Costly Restoration", "/Game/Blueprint/Data/Ascension/DA_Ascension_CostlyRestoration"},
            {"Half Life Revival", "/Game/Blueprint/Data/Ascension/DA_Ascension_HalfLifeRevival"},
            {"Expedited Twilight", "/Game/Blueprint/Data/Ascension/DA_Ascension_ExpeditedTwilight1"},
            {"Market Collapse", "/Game/Blueprint/Data/Ascension/MarketCollapse/DA_Ascension_MarketCollapse1"},
            {"Locked In", "/Game/Blueprint/Data/Ascension/DA_Ascension_LockedIn"},
            {"Endurance Trials", "/Game/Blueprint/Data/Ascension/DA_Ascension_EnduranceTrials"},
            {"Delayed Return", "/Game/Blueprint/Data/Ascension/DA_Ascension_DelayedReturn"},
            {"Faster Foes", "/Game/Blueprint/Data/Ascension/DA_Ascension_FasterFoes"},
            {"Sapped Springs", "/Game/Blueprint/Data/Ascension/DA_Ascension_SappedSprings"},
            {"Nature's Retreat", "/Game/Blueprint/Data/Ascension/DA_Ascension_NaturesRetreat"},
            {"Challenging Alliance", "/Game/Blueprint/Data/Ascension/DA_Ascension_ChallengingAlliance"},
            {"Aphotic Fury", "/Game/Blueprint/Data/Ascension/AphoticFury/DA_Ascension_AphoticFury"},
            {"Cursed Skills", "/Game/Blueprint/Data/Ascension/DA_Ascension_CursedSkills"},
            {"Random Camps", "/Game/Blueprint/Data/Ascension/DA_Ascension_RandomCamps"},
            {"Impoverished Start", "/Game/Blueprint/Data/Ascension/DA_Ascension_ImpoverishedStart1"},
            {"Less XP", "/Game/Blueprint/Data/Ascension/DA_Ascension_LessXP"},
            {"Power Drain", "/Game/Blueprint/Data/Ascension/DA_Ascension_PowerDrain"},
            {"Costly Tax", "/Game/Blueprint/Data/Ascension/DA_Ascension_CostlyTax"},
            {"Enraged Evil Master", "/Game/Blueprint/Data/Ascension/DA_Ascension_EnragedEvilMaster"},
            {"Portals Downtime", "/Game/Blueprint/Data/Ascension/DA_Ascension_PortalsDowntime"}
        }

        ' All Hero/Wargear Evolution Tags (complete collection from save file)
        Public Function GetAllEvolutions() As List(Of String)
            Dim evolutions As New List(Of String)
            
            evolutions.Add("Evolution.Hero.ManorLord")
            evolutions.Add("Evolution.Hero.TranscendentalDeath")
            evolutions.Add("Evolution.Hero.AltarOfTheSun")
            evolutions.Add("Evolution.Hero.Hunter")
            evolutions.Add("Evolution.Hero.DivineSanctuary")
            evolutions.Add("Evolution.Hero.CrimsonRage")
            evolutions.Add("Evolution.Hero.Crusade")
            evolutions.Add("Evolution.Hero.HolySacrement")
            evolutions.Add("Evolution.Hero.GreatDestiny")
            evolutions.Add("Evolution.Hero.RebornImplosion")
            evolutions.Add("Evolution.Hero.AlchemistTraining")
            evolutions.Add("Evolution.Hero.ReligiousFervor")
            evolutions.Add("Evolution.Hero.ElementalNature")
            evolutions.Add("Evolution.Hero.LightInTheDarkness")
            evolutions.Add("Evolution.Hero.Sprinter")
            evolutions.Add("Evolution.Hero.AscendingMastery")
            evolutions.Add("Evolution.Hero.BountyHunter")
            evolutions.Add("Evolution.Hero.TakeYourBreath")
            evolutions.Add("Evolution.Hero.PurgingEvil")
            evolutions.Add("Evolution.Hero.VeilRunner")
            evolutions.Add("Evolution.Hero.ArcaneMastery")
            evolutions.Add("Evolution.Hero.Gatherer")
            evolutions.Add("Evolution.Hero.PowerOfTheSun")
            evolutions.Add("Evolution.Hero.FlyingBlade")
            evolutions.Add("Evolution.Hero.ArmorOfFaith")
            evolutions.Add("Evolution.Hero.MasterOfCorruption")
            evolutions.Add("Evolution.Hero.BlessedWeapon")
            evolutions.Add("Evolution.Hero.Prayers")
            evolutions.Add("Evolution.Hero.KeeperOfTheRealm")
            evolutions.Add("Evolution.Hero.LifeExtinctionSupernova")
            evolutions.Add("Evolution.Hero.SunPrayer")
            evolutions.Add("Evolution.Hero.MasterOfDevastation")
            evolutions.Add("Evolution.Hero.TrialOfTheBeast")
            evolutions.Add("Evolution.Hero.MasterOfTempest")
            evolutions.Add("Evolution.Hero.MartialBalance")
            evolutions.Add("Evolution.Hero.Dungeoneers")
            evolutions.Add("Evolution.Hero.Reshape")
            evolutions.Add("Evolution.Hero.WalkingShadow.ShadowPreparation")
            evolutions.Add("Evolution.Hero.WalkingShadow.FastShadow")
            evolutions.Add("Evolution.Hero.WalkingShadow.Execution")
            evolutions.Add("Skill.Defense.GreatAxe.Evolution.WarTempered")
            evolutions.Add("Skill.Defense.GreatAxe.Evolution")
            evolutions.Add("Skill.Base.GreatAxe.Evolution.WhirlwindOfThorns")
            evolutions.Add("Skill.Defense.GreatAxe.Evolution.BeastControl")
            evolutions.Add("Skill.Base.GreatAxe.Evolution.EdgingTempest")
            evolutions.Add("Skill.ChargedAttack.GreatAxe.Evolution.BattleSurge")
            evolutions.Add("Skill.ChargedAttack.GreatAxe.Evolution.ShockLanding")
            evolutions.Add("Skill.Base.GreatAxe.Evolution.WhirlwindVortex")
            evolutions.Add("Skill.ChargedAttack.GreatAxe.Evolution.RageOfWar")
            evolutions.Add("Skill.Base.Bow.Evolution.VenomousShards")
            evolutions.Add("Skill.Base.Bow.Evolution.DistantBarrage")
            evolutions.Add("Skill.ChargedAttack.Bow.Evolution.BroadsideShot")
            evolutions.Add("Skill.ChargedAttack.Bow.Evolution.LightArrow")
            evolutions.Add("Skill.ChargedAttack.Bow.Evolution.KnockbackBurst")
            evolutions.Add("Skill.Defense.Bow.Evolution.Ambush")
            evolutions.Add("Skill.Defense.Bow.Evolution.AcidicTrail")
            evolutions.Add("Skill.Defense.Bow.Evolution.TrickShot")
            evolutions.Add("Skill.Base.Bow.Evolution.GuardianVolley")
            evolutions.Add("Skill.Defense.Dagger.Evolution.VoidBlitz")
            evolutions.Add("Skill.ChargedAttack.Dagger.Evolution.DaggerStorm")
            evolutions.Add("Skill.ChargedAttack.Dagger.Evolution.DaggerBarrage")
            evolutions.Add("Skill.Defense.Dagger.Evolution.PlanarBreach")
            evolutions.Add("Skill.Defense.Dagger.Evolution.DeathTouch")
            evolutions.Add("Skill.ChargedAttack.SwordAndSiheld.Evolution.FrostFissure")
            evolutions.Add("Skill.ChargedAttack.SwordAndSiheld.Evolution.SplinterFracture")
            evolutions.Add("Skill.Defense.SwordAndShield.Evolution.ObsidianShield")
            evolutions.Add("Skill.Base.SwordAndShield.Evolution.ShieldOfVengeance")
            evolutions.Add("Skill.Base.SwordAndShield.Evolution.BloodyRebound")
            evolutions.Add("Skill.Defense.SwordAndShield.Evolution.FeatherlightPlate")
            evolutions.Add("Skill.Base.SwordAndShield.Evolution.ShieldOfFaith")
            evolutions.Add("Skill.Defense.SwordAndShield.Evolution.EffortlessRempart")
            evolutions.Add("Skill.ChargedAttack.SwordAndSiheld.Evolution.ConcussiveShock")
            evolutions.Add("Skill.Base.Spear.Evolution.LaceratingChains")
            evolutions.Add("Skill.ChargedAttack.Spear.Evolution.CalmWithinTheStorm")
            evolutions.Add("Skill.ChargedAttack.Spear.Evolution.TempestBlast")
            evolutions.Add("Skill.Base.Spear.Evolution.StunningBacklash")
            evolutions.Add("Skill.Base.Spear.Evolution.PiercingShockwave")
            evolutions.Add("Skill.Base.Hammer.Evolution.StormRings")
            evolutions.Add("Skill.Base.Hammer.Evolution.TectonicShock")
            evolutions.Add("Skill.ChargedAttack.Hammer.Evolution.Juggernaut")
            evolutions.Add("Skill.Defense.Hammer.Evolution.Unstoppable")
            evolutions.Add("Skill.Defense.Hammer.Evolution.EarthStomper")
            evolutions.Add("Skill.Defense.Hammer.Evolution.WarCharged")
            evolutions.Add("Skill.Base.Hammer.Evolution.Riftbreaker")
            evolutions.Add("Skill.ChargedAttack.Hammer.Evolution.BoneWrecker")
            evolutions.Add("Skill.ChargedAttack.Hammer.Evolution.Thunderstrike")
            evolutions.Add("Skill.CallOfTheAncient.Evolution.ForestsGift")
            evolutions.Add("Skill.CallToArms.Evolution.ClergyReinforcement")
            evolutions.Add("Skill.CallToArms.Evolution.RangeSupport")
            evolutions.Add("Skill.CallOfTheAncient.Evolution.AncientDefender")
            evolutions.Add("Skill.CallOfTheAncient.Evolution.ElderRoots")
            evolutions.Add("Skill.ShadowStrike.Evolution.BloodStrike")
            evolutions.Add("Skill.DivineLight.Evolution.LightBarrier")
            evolutions.Add("Skill.CallToArms.Evolution.OnlyTheBestOfTheBest")
            evolutions.Add("Passive.Hero.MassResurrection.ForTheScion")
            evolutions.Add("Skill.ShadowStrike.Evolution.ExtendedShadow")
            evolutions.Add("Skill.RushAttack.Evolution.BurningGround")
            evolutions.Add("Skill.RushAttack.Evolution.ShadowRush")
            evolutions.Add("Skill.LayingOnOfHands.Evolution.HolyPurge")
            evolutions.Add("Skill.PoisonousConcoction.Evolution.Viscosity")
            evolutions.Add("Skill.LayingOnOfHands.Evolution.HealingSalve")
            evolutions.Add("Skill.PoisonousConcoction.Evolution.AcidicBlast")
            evolutions.Add("Passive.Hero.MysticGardener.JustTasting")
            evolutions.Add("Passive.Hero.MysticGardener.HerboristMentalMap")
            evolutions.Add("Skill.AcidRain.Evolution.WindblowOfSulfur")
            evolutions.Add("Skill.FrostSentinel.Evolution.ShatteringBlast")
            evolutions.Add("Passive.Hero.NightBlade.Evolution.EternalCold")
            evolutions.Add("Skill.FrostSentinel.Evolution.GlacialMantle")
            evolutions.Add("Skill.PoisonousConcoction.Evolution.ExplosiveMixture")
            evolutions.Add("Skill.AcidRain.Evolution.CorrosiveDeluge")
            evolutions.Add("Skill.AcidRain.Evolution.AcidicCloud")
            evolutions.Add("Passive.Hero.MysticGardener.ElementalRecipe")
            evolutions.Add("Skill.LayingOnOfHands.Evolution.SacredRadiance")
            evolutions.Add("Skill.ShadowStrike.Evolution.ShadowstepRecall")
            evolutions.Add("Skill.RushAttack.Evolution.RammingCharge")
            evolutions.Add("Skill.BlazingLight.Evolution.Emberfield")
            evolutions.Add("Passive.Hero.NightBlade.Evolution.FrostShroud")
            evolutions.Add("Passive.Hero.SolarCharge.Evolution.EmberVeil")
            evolutions.Add("Passive.Hero.NightBlade.Evolution.FrostPowerstrike")
            evolutions.Add("Skill.BlazingLight.Evolution.OrbOfLight")
            evolutions.Add("Skill.Defense.Evolution.PhasedMuscles")
            evolutions.Add("Skill.Defense.Evolution.DetonationRecall")
            evolutions.Add("Skill.SpectralFog.Evolution.PoisonousFog")
            evolutions.Add("Skill.SpectralFog.Evolution.PersistantShroud")
            evolutions.Add("Skill.WordOfCommand.Evolution.StrengtheningBonds")
            evolutions.Add("Skill.MysticTransmutation.Evolution.WeaponTransmutation")
            evolutions.Add("Skill.SpectralFog.Evolution.RapidSmoke")
            evolutions.Add("Skill.NightmareVortex.Evolution.StormyVortex")
            evolutions.Add("Skill.NightmareVortex.Evolution.TemporalRift")
            evolutions.Add("Skill.MoonFrostComet.Evolution.Frostfield")
            evolutions.Add("Skill.FrostBlast.Evolution.GrowingSpikes")
            evolutions.Add("Skill.FrostBlast.Evolution.IceRing")
            evolutions.Add("Skill.MysticTransmutation.Evolution.SlowDigest")
            evolutions.Add("Skill.FrostBlast.Evolution.Counterwind")
            evolutions.Add("Skill.Defense.Evolution.PhasicGround")
            evolutions.Add("Skill.MoonFrostComet.Evolution.CelestialExpansion")
            evolutions.Add("Skill.LastStand.Evolution.StandYourGround")
            evolutions.Add("Skill.WordOfCommand.Evolution.DictateChains")
            evolutions.Add("Skill.WildrootSnare.Evolution.RootfieldExpansion")
            evolutions.Add("Skill.WildrootSnare.Evolution.Thornblades")
            evolutions.Add("Skill.LastStand.Evolution.Sanctuary")
            evolutions.Add("Skill.WordOfCommand.Evolution.ImmortalLink")
            evolutions.Add("Passive.Hero.SolarCharge.InnerLight")
            evolutions.Add("Skill.Blessing.Evolution.GodSpeed")
            evolutions.Add("Skill.LastStand.Evolution.WarCry")
            evolutions.Add("Passive.Hero.SolarCharge.LightBearer")
            evolutions.Add("Skill.Blessing.Evolution.GroupBlessing")
            
            Return evolutions
        End Function
    End Module
End Namespace
