return {
    descriptions = {
		Joker = {
			j_perkeo={
                name="Perkeo",
                text={
                    "Creates a {C:dark_edition}Negative{} copy of",
                    "a random {C:attention}consumable{}",
                    "card in your possession",
                    "at the end of the {C:attention}shop",
                },
                unlock={
                    "{E:1,s:1.3}?????",
                },
            },
			
			j_smiley = {
                name = "Verity",
                text = {
                    "Played {C:attention}face{} cards",
                    "give {C:mult}+#1#{} Mult",
                    "when scored",
                }
            },
			
			j_chaos={
                name="Chaos the Clown",
                text={
                    "{C:attention}One{} free {C:green}Reroll",
                    "per shop",
                },
            },
		},
		
        Edition = {
            e_fn_Nitro = {
                name = "Nitro",
                text = {
                    "{C:attention}+2{} hand size",
                    "Idea: Boi Rowan",
                },
            },

            e_fn_Nitro_playing_card = {
                name = "Nitro",
                text = {
                    "{C:attention}+2{} hand size when {C:attention}played{}",
                    "{C:attention}Resets{} at end of round{}",
                    "Idea: Boi Rowan",
                },
            },

            e_fn_Shockwaved = {
                name = "Shockwaved",
                text = {
                    "{C:green}#1# in 3{} chance to retrigger adjacent {C:attention}Jokers{}",
                    "Idea: Boi Rowan",
                },
            },

            e_fn_Shockwaved_playing_card = {
                name = "Shockwaved",
                text = {
                    "Retriggers adjacent played cards once",
                    "Idea: Boi Rowan",
                },
            },

            e_fn_Mythic = {
                name = "Mythic",
                text = {
                    "{X:mult,C:white}X4{} to {C:attention}ALL{} values on this card",
                    "{C:attention}-1{} Joker Slot",
                    "Idea: BoiRowan",
                },
            },

            e_fn_Mythic_consumable = {
                name = "Mythic",
                text = {
                    "{X:mult,C:white}X4{} to {C:attention}ALL{} values on this card",
                    "{C:attention}-1{} Consumable Slot",
                    "Idea: BoiRowan",
                },
            },

            e_fn_Mythic_playing_card = {
                name = "Mythic",
                text = {
                    "{X:mult,C:white}X4{} to {C:attention}ALL{} values on this card",
                    "{C:attention}-1{} Handsize",
                    "Idea: BoiRowan",
                },
            },

            e_fn_Overshielded = {
                name = "Overshielded",
                text = {
                    "Cannot be {C:mult}debuffed{}",
                    "Prevent {C:attention}adjacent{} Jokers from being {C:mult}debuffed{}",
                    "Idea: BoiRowan",
                },
            },

            e_fn_Overshielded_consumable = {
                name = "Overshielded",
                text = {
                    "Cannot be {C:mult}debuffed{}",
                    "Prevent {C:attention}adjacent{} Consumables from being {C:mult}debuffed{}",
                    "Idea: BoiRowan",
                },
            },

            e_fn_Overshielded_playing_card = {
                name = "Overshielded",
                text = {
                    "Cannot be {C:mult}debuffed{}",
                    "Prevent {C:attention}adjacent{} Cards from being {C:mult}debuffed{}",
                    "Idea: BoiRowan",
                },
            },

            e_fn_Cell = {
                name = "Cel Shaded",
                text = {
                    "{C:attention}+1{} to {C:attention}ALL{} values on this card",
                },
            },

            e_fn_Shard = {
                name = "Crystal Shard",
                text = {
                    "???",
                },
            },
        },

        Other = {
            fn_Luck_Aura = {
                name = "Luck Aura",
                text = {
                    "All {C:green}probabilities{}","are {C:green}guaranteed{}",
                }
            },

            fn_Fire_Aura = {
                name = "Fire Aura",
                text = {
                    "{X:spectral,C:white}^2{} Chips",
                }
            },

            fn_Based_Aura = {
                name = "Based Aura",
                text = {
                    "This and {C:attention}Adjacent{} cards", "permanently gain", "{C:chips}+5{} Chips and {C:mult}+1{} Mult",
                }
            },
			
			fn_Brainrot = {
                name = "Brainrot",
                text = {
                    "This card is considered a {C:attention}Brainrot{}",
                }
            },
			
			fn_April = {
                name = "April Fools",
                text = {
                    "This content is limited time for April Fools",
                }
            },
			
			fn_Fortnitemares = {
                name = "Fortnitemares",
                text = {
                    "This content is limited time for Fortnitemares",
                }
            },
			
			fn_Frostnite = {
                name = "Frostnite",
                text = {
                    "This content is limited time for Frostnite",
                }
            },
			
			fn_Frozen = {
				name = "Frozen",
				text = {
					"This card {C:mult}cannot{}",
					"be selected",
				}
			},
			
			fn_ShopFrozen = {
				name = "Frozen",
				text = {
					"This offer {C:mult}cannot{} be {C:green}rerolled{}",
					"it will appear in the {C:attention}next{} {C:green}Shop",
					"if it is not {C:attention}purchased{}",
				}
			},
			
			fn_sweaty_sticker = {
				name = "Sweaty Stake",
				text = {
					"Used this Joker",
					"to win on {C:attention}Sweaty",
					"{C:attention}Stake{} difficulty",
				}
			},
        }
    },

    misc = {
        dictionary = {
            --b_cash_out = "Crash Out", --stupid thing to make cash out crash out not implementing this lol

            fn_LTMBooster1 = "LTM Pack",
            fn_LTMBooster2 = "MEGA LTM Pack",
            fn_AugmentBooster = "Augment Pack",
            fn_AugmentBooster2 = "MEGA Augment Pack",
            fn_ui_auras = "Auras",
        },

        quips = {
            fn_example_quip = { "Victory Royale!" },
            fn_example_quip2 = { "You placed 99th" },
            fn_example_quip3 = { "*Does Take The L*" },

            fn_eric_quip_1 = { "LETS GOOOO" },
            fn_eric_quip_2 = { "How did bro lose with me :skull:" },

            fn_emily_quip_1 = { "ZINGO!!!!!" },

            fn_kxtty_quip_1 = { "Guess I negatived your win too?" },
            fn_kxtty_quip_2 = { "You're still a winner! Just not at this game." },
            fn_kxtty_quip_3 = { "Negative and negative SHOULD equal positive." },
			
			fn_blank_quip_1 = { "Should have sold more jokers" },
			
			fn_morgana_quip_1 = { "It's almost scary how good I am!" },
			fn_morgana_quip_2 = { "It's almost scary how bad you are!" },
			
			fn_ice_quip_1 = { "Tell me it didn't happen...", "Tell me it didn't snow..." },
			
			fn_birds_quip_1 = { "Looks like your aim is worse than your poker face!" },
			fn_birds_quip_2 = { "You really let a pig get the Victory Royale?"},
			fn_birds_quip_3 = { "That's a 0-star performance right there!"},
			
			
        },

        labels = {
            fn_Nitro = "Nitro",
            fn_Shockwaved = "Shockwaved",
            fn_Mythic = "Mythic",
            fn_Overshielded = "Overshielded",
            fn_Cell = "Cel Shaded",
            fn_Shard = "Crystal Shard",
            fn_Luck_Aura = "Luck Aura",
            fn_Fire_Aura = "Fire Aura",
            fn_Based_Aura = "Based Aura",
        }
    }
}
