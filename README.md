# GDIM 31 Final: 3D

## Devlogs

### Milestone 1

problem: the gameover screen always showing 00
when I first end a game, the game over panel said "00 common, 00 uncommon, 00 rare and  finalscore 00", this is wrong because I ate lots of furniture, so I figure out that it has no relationship between this 00 and my code, I choose to add \_commontext, \_uncommontext, \_rareText, \_finalScoretext\_ and give the score from my code to the ui, 

After calculate the total as common + uncommon \* 2 + rare \* 3 and write `"Final Score: " + total`. While I was in there I also noticed that two labels in the panel both said "uncommon", which is why the same line showed up twice, so I edited the first one back to "common". After that the numbers matched what I had actually picked up, which is also how I finally verified that the rarity enum is correct.
---

### Milestone 2

TODO.

## Playtesting Reports

### Milestone 1

#### Report 1

bug, when the ball first touch the wall or something bigger than it's size without collecting anything, the ball just gone

#### Report 2

I didn't see npc in the game, and also there is few space for player to collect objects.

### Milestone 2

#### Report 1

TODO.

#### Report 2

TODO.

## Open-Source Assets

* [Ground textures and skybox](https://assetstore.unity.com/packages/3d/environments/landscapes/mountain-stylized-fantasy-environment-307488)
* [Quirky animals and animations](https://assetstore.unity.com/packages/3d/characters/animals/quirky-series-free-animals-pack-178235)
* [Building and RPG objects](https://assetstore.unity.com/packages/3d/environments/landscapes/rpg-poly-pack-lite-148410)
* [Dust cloud texture](https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-stylized-smoke-effects-pack-226406)
* [Sound effects](https://assetstore.unity.com/packages/audio/sound-fx/rpg-essentials-sound-effects-free-227708)
* [Jazz music](https://freesound.org/people/Mrthenoronha/sounds/518918/)

