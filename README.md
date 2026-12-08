# Parcel Plane Piloteer

A short, physics-based paper-plane delivery prototype. Pick a plane, pull the slingshot, and try to land it in the delivery zone before you run out of chances.

## How to Open the Game

To play the game, follow this path order:

**P3 → Builds → MD (the game)**

## How to Play

1. **Start** – Click **Start** on the title screen.
2. **Choose a plane** – Pick one of the available prefab planes. Each plane has its own flight characteristics.
3. **Aim and launch** – Click and drag on the slingshot to aim and set power. Release to throw.
4. **Guide it** – While the plane is in the air, use the arrow keys or WASD for short pitch and bank corrections.
5. **Land it** – Get the plane into the delivery zone. A softer landing scores better. The distance to the zone is shown in the corner.
6. **Keep going or retry** –  
   - Success shows your score and lets you go back to select another plane (the zone also randomizes).  
   - Miss or crash and you lose a chance. When chances hit zero, the Game Over screen appears.

**On-screen controls**
- **Reselect** – Change your plane without starting over.
- **Back to Select** – After a successful delivery.
- **Try Again** / **Back to Start** – From the Game Over screen.

## Screenshots

**Title screen**  
The game opens on a simple title. Click Start to choose a plane and begin. Chances remaining are shown in the corner.

![Title screen](screenshots/title.png)

**In flight**  
After launch the plane follows a visible trajectory. Distance to the delivery zone and remaining chances update as you fly.

![In flight](screenshots/flight.png)

**Successful delivery**  
Landing in the zone brings up the score panel. From here you can go back to plane selection for another try.

![Delivery score](screenshots/delivery.png)

**Game Over**  
Run out of chances and the Game Over screen appears. Try Again resets the board and chances; Back to Start returns to the title screen.

![Game Over](screenshots/gameover.png)

## Reflection

Building Parcel Plane Piloteer was a lesson in how many small systems have to work together before a game feels playable from start to finish.

The flight model was the first real challenge. A default Rigidbody with Unity’s built-in drag did not feel like a paper plane. I had to write custom lift, drag, and stall behavior that responded to speed and angle of attack. The player simply picks from a set of prefab planes, each with its own flight feel, instead of adjusting sliders.

The bigger lesson was about game state. Early versions of the chance system treated the plane sitting still on the slingshot as a failed attempt, so the Game Over screen could appear before the player ever launched. Fixing it required distinguishing “has been launched” from “has settled.” The same kind of coordination showed up everywhere else: the start screen had to hide the plane selector until the player clicked Start, the camera had to return cleanly after a miss, the delivery zone needed to randomize without appearing behind the player, and the victory and Game Over panels had to know exactly what to reset. Each piece was simple on its own; making them cooperate took the most time.

Working through the project plan (Must / Should / Nice-to-have) and then publishing a WebGL build to GitHub Pages reinforced that a small, complete loop is more valuable than a long list of unfinished features. The current build has a title screen, plane selection, a working slingshot, mid-flight corrections, a scored delivery target, a limited number of chances, and clear win/lose screens. That is enough for someone else to understand and play the game, which was the real goal.

---

*Built in Unity with C#.*
