PROTOTYPE 1

Sept 18 - Sept 22

My original Idea was to create a version of pong where the paddles were locked on the x axis, but the rotation was unlocked which would let the player "spin" the paddle and see how the ball would interact with that.

I tried to make the game using the downloaded prefabs, without copying the scene, but that became too hard for me to keep up with so I restarted the whole project.

 Sept 22

When I turned off the z rotation constraint, the ball would just plow through the paddle, so I increased the mass of the paddle, which made it feel sluggish, but at least the ball can bounce off of it. 

To fix the sluggish feeling, I turned up the linear damping to 100 and increased the paddle speed to 500.

Some ideas I have now 

- let the player spin with a and d keys
- penalize the last player who touched the ball if the ball reaches a certain low speed.


Used this video to help with rotation. https://youtu.be/2NOX7xZIw-Q

used that video to help get the ball at a certain speed that increases as well.

the problem of the ball being too vertical still remains.

I really cant fix it on my own so im going to try to lean into it?

maybe the ceiling and floor can have some sort of force that launches the ball towards the other direction or something idk.

Sept 23

After sleeping on it, I think the idea of adding areas that can lauch the ball to the floor and ceiling is a good idea. Hopefully I can figure out how to code that.

Using unity's guides and the vscode suggestions (idk if thats allowed lol) I made a boost pad-like object that launches the ball to the direction of the side of the pad it hits. this adds a balance of randomness but also skill, and I like it better than my original idea.

whats next is to clean up the game and either take away the cpu and add another player or remove the rotation on the paddles so its more balanced.

Spet 27

all the basic game mechanics are fixed and the core game runs smoothly. whats next is to give the game a makeover and make it look better. I can do this by finding a theme or add to the interface.

Sept 29

added some simple arrows to help the player.

overall im happy with how the prototype turned out, I tried not to make it too overwhelmed with new mechanics because I have a history of adding too many things and making the game unplayable. 
I like how my game now has a much steeper skill curve while still being very playable!

**Prototype 2**

oct 5:

I started by brainstorming which games I like that I could take inspiration from.
I am having a hard time coming up with combinations.
I think I need to think simpler.

oct 8 

I was looking through my embarrassingly giant game library trying to think of games that would mesh well with the provided templates and one game really stood out to me. Superhot. I was thinking of using the time mechanics and putting it inside flappy bird.

oct 10

after looking at the code for flappy bird, i couldnt figure out a reasonable way to do the superhot time slow, so I came up with a different game instead. my new idea is to get inspiration from the fromsoft games like sekiro and add it to brick breaker. my initial idea is to add a parry timer countdown when a button is presses and if the ball hits the paddle within that timer then the ball gets parried, and if not then the player takes damage.

oct 11

I made the basic parry system, but it was very hard to make work with a healthbar. I was able to figure it out after watching this tutorial: https://youtu.be/BLfNP4Sc_iA
with the damage system now working, I feel like I have an actual game. The problem now is Whats next? how can I make the game feel more like sekiro?. I think I can start by either making a "boss" health bar that just displays the number of bricks left, or I can make something happen when the player dies, because now it just restarts.

I know I also want to add visual cues so that the player knows if they parried

oct 12

today I added a lot. to start I added visual cues for the player so they know if they parried or take damage. then I added a health system for the level that is very similar to sekiro... basically when the player parries a bunch, a bar fills up and if they fill up the bar enough they defeat the level. if the player gets hit or takes damage, the parry bar loses points. there is two ways to beat the game like in sekiro, break all the blocks or parry your way to victory.

now that I have a game that I can say takes inspiraton from sekiro, I wonder what I can do to further make the game like sekiro or just more fun in general.

I still need to add everything to the second level and make everything look nicer. I also maybe want to add words as another visual cue when players parry or get hit.

oct 15

after thinking of some more ideas to make the game more sekiro-like, I came up with a couple of ideas.
first, a big part of sekiro is the ressurection that happens when you die. I feel like i could make ths pretty easily ... also there is unparryable attacks which i can try to implement, but the the game you can dodge and you cant exactly do that in brick breaker, so I was thinking of adding another key that you have to press at random times to dodge.

oct 19
I ended up opting for the resurrection path and found a way to revive the player at half health when dead. The game felt unresponsive so I added some text to show the player when you resurrect. I used this as help:
https://discussions.unity.com/t/gradually-changing-canvas-alpha/690667

I wanted to do the same thing to add a death screen however I had a hard time figuring out how to not immediately restart the game upon death. I figured it out by adding a timer and importantly stopping the ball from appearing so the game doesn't continue after death. 

I also added all my modifications to the second level.

I think I am finished for now, but If I had more time there are still modifications I would make. 

As of right now I feel like the game still lacks long-term playability... the game just stops after both levels are done, this makes the game not very replayable.

in the future I think It would be fun to add more levels and make them more unique to make the game feel more like you are fighting a boss rather than progressing levels.

oct 20

I ended up doing a bit more cause I felt the game was still lacking just a bit more of the sekiro theme so i changed the paddle sprite into a katana I drew. something i didnt think of was if the colour changing aspect would still work once I changed the sprite... by some miracle it did and it looks super cool. Now I am really done I think!


**Prototype 3**

The Idea for this one came from another class where I had made a speaker model in blender.

that along with the noise my keyboard makes inspired me to make a soundscape of my desk. what i mean by this is I noticed the only sound in my room is my keyboard which is loud not because its a loud keyboard, but rather because the rest of my setup is very quiet.

I thought it would be cool to record the sounds that my actual mouse and keyboard make to make it feel more personal.

I found it interesting that since my mouse is silent, the only thing that realy makes noise is my keyboard, so I made that the center of attention. 

the desk feels a bit empty still and I want to add different footsteps

oct 30

I followed this tutorial: https://youtu.be/r1dgRE0GM9A to help me implement different footstep sounds depending on the material the player is on. I did this because the game felt a bit empty still because of the lack of objects. making the mousepad a different sound was a way of trying to make the game feel more full while still keeping the aesthetics not cluttered.

earlier i said I wanted to make the keyboard the center of attention so I adjusted the volumes of everything to make that item stick out more and I fixed a problem I was having where the sounds were too low... turns out my speakers were just too loud while i was making the game.

the game still feels a bit short as theres not much to explore, but its a good early prototype for a game where you explore the passive sounds that are usually ignored.

Prototyping 4 (extension of 3)

Nov 9 

my original idea for the first enhancement was to turn the speakers off/on when the players interacted with the keyboard. This idea feels like its lacking substance so my new idea is to allow the player to turn the individual speakers off/on, that way the players can experiment with the direction on where the sound is coming from, making the game feel more playful. along with this, I could add some sort of volume control to make the experience even more immersive.

the base of my interaction comes from this video: https://youtu.be/K06lVKiY-sY


nov 14

after adding the volume control, I gained a clearer vision of where I could take this game next. The only substance the game has other than walking around is playing with the sounds coming from the speakers which makes me want to improve that experience. i did this by adding a pitch control, letting the players use the speakers out of sync so they can find interesting patterns.

I think what is lacking in the game is some sort of indication for the players on what they can do. I was thinking of changing the buttons on the keyboard to a separate midi controller, and connecting cables to the speakers, giving the players a path to follow.

other than this, I think the overall environments needs a glow up, especially the skybox. Right now the environment doesnt fit any sort of narrative and is more confusing than anything.

Nov 16

after finishing the user interaction, I started on making the game look nicer.
I changed the skybox and updated the assets to give the game a more polished feel. this also helped give the game more direction because the more important items that I would want the user to interact with look nicer than the others. I think adding text was the biggest upgrade because it tells the players directly what to do so there is no confusion. the only thing that is left is to add 

**GAME JAM**

My original Idea was to make a first-person food kiosk game where the restaurant is a pentagon-shaped ring where the player is stuck constantly going around it and will do various jobs (take orders, prep, wrap, hand off) at stations as they pass.

Nov 21

my movement script interfered with the first-person controller. When I turned the controller off to fix that, I lost mouse look too which matters because the game needs both forced movement and the ability to look around for my vision.

Nov 23

I kept my own movement script and made a separate mouse look script

next i want to create the 5 tasks the players have to complete. im deciding what the players input should be. im leaning towards mouse click input over keyboard input because if its going to be a timed game its easier for the players to click the mouse that they are already using, plus it will be less confusing as you never need to interact with the keyboard.
https://discussions.unity.com/t/move-player-towards-gameobject/903813

Nov 28

after creating the first bagel station, one thong has become very obvious; I bit off way more than I can chew. I spent many hours trying to make one station, and as of right now all the player can do is hold a bagel in their hands. I need to find a way to make the game easier to build while keeping the difficulty. Now that the player can hold an object, I want them to be able to put it in an oven. I dont know how that would require skill???? for now i just want to make the oven work, then I can figure out how to make it harder.

my solution is to at a toast level, which the player has to click the right amount of times in the oven to toast the bagel properly. this adds some precision considering the player is always moving. as the game gets faster, this mechanic will get harder becasue the player will have to be precise in a shorter amount of time.

thinking ahead:

so far the game mechs have no punishment. an idea to fix this is to make the final station a delivery station, where the player can either deliver the bagel, done correctly, (maybe for some kind of point system?) or they can throw it out and start over. throwing out the bagel could be the punishment, leading to some sort of negative score. I wont think too far ahead right now, ill get to it when i get to it.

Nov 30

as i was trying to make the toppings station, I couldn't figure out how to make the player add the toppings in a certain order.
https://www.reddit.com/r/Unity2D/comments/zlmb2m/how_do_i_check_the_sequenceorder_of_buttons/
I failed a bunch of times and decided to make it simpler. now the player just has to put the correct toppings on, no matter the order. I think this makes this station quite a bit less fun because It removes a level of precision that would make the players have to be more focused as the game speeds up.
the next step is making the wrapping station. although its not too innovative, itll be essentially the same as  the oven station. the difference will be the number of times you have to press it. I intend for the wrapping station to be a much Higher number so that the player has to spam their input, rather than entering a precise number, making the same mech feel different.

the base mechanics of the game are done. im tired. the next couple of days will be focused on tweaking the game to make it more enjoyable, as well as adding some ui/player instructions.
https://youtu.be/zc8ac_qUXQY

Dec 1 

A lot of work was done today. I Ironed out a lot of things but most importantly I made a start and end screen for the game. this is important because the start screen has information on how to play the game. the end screen also displays the score, giving the players a target to work towards. Right now the games biggest problem is that its absolutely hideous and theres no sounds at all, which makes it feel less rewarding.

Dec 4

I ended up making the visuals slightly better, and added some music to make the whole experience more enjoyable. As a final reflection on the game, i'd like to reflect on what went good. my favourite happy accident is the gameplay itself. my original idea was that you had to go to the stations in a specific order, but you would have to wait to reach it due to the movement being locked. I couldnt figure out how to do this so I pivoted by making it so you have to complete one station before you move on to the next. this way keeps the order, so I had to find another way to add some flare. I did this by focusing more on the design of the stations themselves. My favourite two are the oven and the wrapping station. one requires the player to spam click a certain number of times, while the other requires the player to spam click until a threshold is met. once the game speeds up, the players tend to mix these up, and I found that this was the main challenge of the game.

looking back at the class, I think somethng that I really need to take into consideration is that this is meant to be a prototype. While this game is far from a finished state, I found myself often putting pressure on myself to finish and polish it as much as i could rather than using it to "talk" with the materials and discover new things in the making process. I found that the cinversation with materials was often pushed in the back of my mind to make room for polishing useless detail. maybe thats just me, but thats what I experienced.