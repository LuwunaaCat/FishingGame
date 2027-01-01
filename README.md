# FishingGame
Repo for the fishing game ive been developing

Save files save to
C:\Users\\[user]\AppData\LocalLow\DefaultCompany\FishingGame\characters

# How fishing works
- Similar to Fortnite, you can fish in plain water, or at fishing spots for better fish/faster waiting time
- Fishing spots will be visible by ripples in the water, and you'll be able to see fish swimming in the water at that spot
- When you cast your line into the water, a fish will spawn shortly after and start swimming towards the bobber/hook
    - Fishing at a fishing spot will reduce the spawn time and swim time, and increase odds of rarer fish
- You'll have to time your pull sequence with when the fish touches the hook
    - There will be a nibble where the bobber will sink under the water (but the approach will be visible)
    - If the player does not start to reel in on time, the fish will escape and (steal the bait)
    - If the player reels in too early, the fish will also escape
- Depending on the rarity, you might also have to:
    - Time the reel
    - Mash to a certain threshold
    - Time the final pull
- The fish will be chosen upon it spawning (after the bobber has been cast, before the quicktime events)
    - There will be a general shadow sprite, which will scale based on the fish's size
    - Any garbage will have a sprite similar to a "medium sized" fish, though I may change it based on feedback later
- The fish will have a quality based on how well you perform in the quicktime events

# What you can do with fish
- Show them off to friends (like Animal Crossing)
- Make them toy houses and display them
- Sell them for cash

# Ideas for bait (boons):
- Larger catch window
- ✔️ Faster spawn time
- ✔️ Faster swim time
- ✔️ Gain money for each catch
- ✔️ Increased money for selling fish
- ✔️ Never catch garbage
- Longer fishing line range
- ✔️ Increased odds for rare fish
- Increased odds for uncaught fish
- Increased odds for each consecutive non-exclusive fish caught
- Better odds for fishing in the rain
- Chance to catch two fish at once
- Chance to not decrease fish in fishing spot
- ✔️ Greatly increased rare fish odds, but double the catch time
- Guaranteed chance to catch a Mythical fish at a gold fishing spot
Adventure specific:
- Extra slot(s)
- Extra round time
- Shorter quota
- Rarer fish are more common, but take longer to arrive
- Double sell value, but bag space is reduced

# Ideas for treats (consumables):
- [1/2] Longer fishing line
- Creates a gold fishing spot nearby
- Changes the weather to rainy
- Refills nearby fishing spots
- Larger pull window
- ✔️ Extra rare/exclusive weight
- Shows when/where the next golden fishing spot opens

# Ideas for achievements:
- Fish in every habitat
- Reach the mountain peak and fish there
- Fish at the same spot as a friend
- Fished a compendium page
    - One for each habitat, including trash, excluding mythical fish
- Catch all fish in a habitat at maximum quality
- Sell a fish for X amount of money
- Catch all trash
    - Grants "Never catch garbage" bait
- Get 3 max rating fish in a row
- Complete an Adventure
- Complete 10 Adventures
- Catch a fish at the very top of its size range
- Catch a fish at the very bottom of its size range
- Earn a total of 5,000 coins
- Earn a total of 10,000 coins
- Spend over 1,000 coins in one shopping trip
- Be the player to fish the last fish out of a fishing spot
- Complete an adventure without missing a catch
- Complete an adventure with only one boon
- Complete an adventure with no boons
- Complete the Compendium
    - Rewards a cosmetic item and gold bait

- Each achievement will give you either bait, or a possible character customization
    - Once bait is unlocked, it can be bought from stores

# Ideas for character customization:
- Base:
    - Fur color (Randomly assigned; White, gray, orange, tan, or black)
    - Opt light belly color
- From achievements:
    - Tail patterns
    - Arm patterns
    - Leg patterns
    - Face/ear patterns
    - Heterochromia
    - Accessories (jewelery)
- Finishing the compendium
    - Special face paint design

# Adventures
- Similar to Animal Crossing: New Leaf Kappa island minigames and Pokemon SwSh Dynamax Adventures
    - You need to catch a certain amount of fish before in a certain amount of time
    - You can chose which habitat you go to before the round starts
    - You need to pass a certain amount of rounds (4?) before moving on to the "final boss"
- Fish will be harder to catch, requiring more quicktime events than normal
- You'll be able to start the adventure with one boon you have already collected in multiplayer
- Each level you'll have the opportunity to either quit there and save your rewards, or like Deadlock Street Brawl/Gunfire Reborn Goblets, pick from one of 3 possible boons and continue onwards

# DONE:
- Player Movement
- Water
- Fishing
- Fish
- Compendium
- Shop/selling
- Save Data
- Bait (Boons)
- Update inventory and shop to show/sell Bait
- Pause Menu
- Treats (Consumables)
- FMOD Integration
# TO-DO:
- Flesh out map
- Finish treats
- Achievements
- Weather system
- Adventures
- Permanent Models
- Biome system (for music)
- Customizable skin
- Iridescent (shiny) fish
# FIXES/FINALS:
- Fix pause menu
- Update compendium w/ buttons that show more details
- Finish all fish names/descriptions/icons
- Finish all baits
- Finish all treats
- More music and sound effects
