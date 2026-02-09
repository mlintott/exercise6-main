================================================================================
  MAZE GENERATOR - DETAILED TUTORIAL
  (For students new to Unity)
================================================================================

Tested with Unity 2022.3 LTS (e.g. 2022.3.62f3). Menu paths may differ slightly
in other versions.

This tutorial walks you through setting up the maze generator from scratch.
Follow the steps in order. Each section tells you what to do and what you should see.


--------------------------------------------------------------------------------
PART 1: OPEN THE PROJECT AND SCENE
--------------------------------------------------------------------------------

1.1  Open Unity and open this project (the folder that contains the Assets and
     ProjectSettings folders).

1.2  In the Project window (usually at the bottom), go to:
     Assets > Scenes

1.3  Double-click the scene "Maze Generator" to open it.
     You should see the Scene view and possibly a Main Camera in the Hierarchy.

1.4  If you already ran the setup before, you might see Grid, MazeController,
     and Canvas in the Hierarchy. If not, that's fine—we'll create them next.


--------------------------------------------------------------------------------
PART 2: RUN THE MAZE SETUP MENU
--------------------------------------------------------------------------------

2.1  At the top of the Unity editor, click the menu:  Maze

2.2  Click:  Setup Maze Scene

2.3  Unity will create several objects. In the Hierarchy you should now see:
     - Grid
       - Tilemap   (this is where the maze will be drawn)
    - MazeController
      - DFS Generator
      - Prim Generator
      - CA Generator
     - Canvas
       - Regenerate Button
     - EventSystem   (may already have been there)

2.4  The MazeController object might be selected (highlighted). If you click it,
     in the Inspector you'll see:
     - Tilemap Maze Renderer (empty for now)
    - Generator 1, Generator 2, and Generator 3 (should already be filled with the generators)
     - Width, Height (e.g. 31, 31)
     - Seed, Use Random Seed
    - Algorithm Index (0, 1, or 2)

     Don't change anything yet. We still need to assign the tiles so the maze
     can actually draw.


--------------------------------------------------------------------------------
PART 3: CREATE TWO TILES (WALL AND FLOOR)
--------------------------------------------------------------------------------

The maze is drawn by placing "tiles" on a grid. We need two tile assets:
one for walls and one for walkable floor. Each tile uses a small image (sprite).

3.1  Create a folder for tiles (optional but tidy):
     - In the Project window, Right-click inside Assets (or inside a folder like Assets/Tiles)
     - Choose Create > Folder
     - Name it "Tiles" (or any name you like)

3.2  Create the Wall tile:
     - Right-click in the Project window (in your Tiles folder or in Assets)
     - Choose: Create > 2D > Tiles
     - In the Tiles submenu, pick the plain "Tile" (not Rule Tile, not Animated Tile).
       If you only see Rule Tile / Animated Tile etc., scroll up in that submenu—"Tile"
       is usually at the top.
     - Name it "WallTile" (click the name once to rename if needed)

3.3  Create the Floor tile:
     - Right-click again in the same place
     - Choose: Create > 2D > Tiles > Tile (same plain "Tile" as above)
     - Name it "FloorTile"

3.4  Create the Goal tile (for the win cell—different texture so the player can see the target):
     - Right-click again in the same place
     - Choose: Create > 2D > Tiles > Tile
     - Name it "GoalTile"
     - Assign a Sprite (e.g. a different color or icon so it stands out from Floor).

3.5  Each tile needs a Sprite (the image that gets drawn). You have two options:

     OPTION A - You have your own art:
     - Import your wall and floor images into the project (e.g. drag into Assets).
     - Click WallTile. In the Inspector, find "Sprite". Drag your wall image/sprite into that field.
     - Click FloorTile. Set its Sprite to your floor image/sprite.

     OPTION B - Use a simple colored square (no art yet):
     - Unity doesn't give you a built-in colored square by default. Easiest is to use any small sprite you have (e.g. from a 2D package or a test image).
     - Or create a tiny texture: Right-click in Project > Create > 2D > Sprites > Square (if your Unity version has it), or use any default sprite from a 2D asset.
     - Assign that same sprite to both tiles for now; you can change colors in the Tile's Inspector (Sprite field + Color tint) so Wall is dark and Floor is light.

     Once WallTile, FloorTile, and GoalTile have Sprites assigned, they are ready to use.


--------------------------------------------------------------------------------
PART 4: ASSIGN THE TILES TO THE MAZE RENDERER
--------------------------------------------------------------------------------

4.1  In the Hierarchy, click on "Tilemap" (it's under Grid).
     The Inspector will show the Tilemap component and the "Tilemap Maze Renderer" component.

4.2  In the Tilemap Maze Renderer section you should see four fields:
     - Tilemap (should already be set to this Tilemap)
     - Wall Tile   (empty)
     - Floor Tile  (empty)
     - Goal Tile   (empty)

4.3  From the Project window, drag "WallTile" into the "Wall Tile" slot.

4.4  From the Project window, drag "FloorTile" into the "Floor Tile" slot.

4.5  From the Project window, drag "GoalTile" into the "Goal Tile" slot (used for the win cell).

4.6  You're done with tile assignment. Save the scene (Ctrl+S or File > Save).


--------------------------------------------------------------------------------
PART 4B: SET UP PLAYER AND WIN UI (OPTIONAL)
--------------------------------------------------------------------------------

To have a character that walks the maze and a "You Win" screen when reaching the goal:

4B.1  Make sure you have already run Maze > Setup Maze Scene and assigned the three tiles
      (Wall, Floor, Goal) on the Tilemap's Tilemap Maze Renderer.

4B.2  Click the menu:  Maze > Setup Player and Win UI

4B.3  Unity will create:
      - Player   A GameObject with PlayerController. It starts at the maze start (bottom-left).
      - Win Panel   Under Canvas: a panel with "You Win" text and a "Play Again" button (hidden until you reach the goal).

4B.4  If the Player is not visible in the Game view, select the Player in the Hierarchy, then in the
      Inspector assign a Sprite to its Sprite Renderer (e.g. use the same sprite as a tile, or any small image).
      The player is drawn in yellow by default; you can change the color there too.


--------------------------------------------------------------------------------
PART 5: RUN THE GAME AND REGENERATE
--------------------------------------------------------------------------------

5.1  Press the Play button at the top of the editor (or Ctrl+P).

5.2  The game view will show the maze. A new maze is generated automatically when
     the scene starts (because MazeController runs Regenerate() in Start()).

5.3  You should see a "Regenerate" button on screen (usually at the bottom center).
     Click it. The maze should redraw with a new layout (new random seed).

5.4  If you set up the Player (Part 4B): use WASD or Arrow keys to move one cell at a time.
     The goal cell (different texture) is in the opposite corner. When you reach it, "You Win"
     appears with a "Play Again" button; click it (or Regenerate) to get a new maze and reset the player.

5.5  Press Play again to stop the game.


--------------------------------------------------------------------------------
PART 6: CHANGE SETTINGS AND ALGORITHM
--------------------------------------------------------------------------------

6.1  Select "MazeController" in the Hierarchy.

6.2  In the Inspector you can change:
     - Width / Height   Larger values = bigger maze (e.g. 41 x 41). DFS works best with odd numbers.
     - Seed             A number that controls the random layout. Same seed = same maze.
     - Use Random Seed   If checked, each Regenerate uses a new random seed. If unchecked, it uses the Seed value above.
    - Algorithm Index  0 = Depth-First Search (long corridors, perfect maze). 1 = Prim's Algorithm (more branching, perfect maze).
                        2 = Cellular Automata (smoothing; cave-like corridors).
     - Animate          When checked, the maze is drawn step-by-step so you can watch the algorithm run.
     - Step Delay       When Animate is on, seconds to wait after each step (lower = faster).

6.3  Try this: set Algorithm Index to 1, press Play, then click Regenerate a few times.
     You should see a different maze style (Prim's has more branching). Set it back to 0 for DFS style.

6.3b Try this: set Algorithm Index to 2 and click Regenerate. You'll get a more organic cave-like maze.

6.4  To visualize how the maze is built: turn on "Animate" and set "Step Delay" to about 0.05.
     Press Play and click Regenerate. You will see the DFS carving corridors one at a time, or the
     Prim algorithm showing the maze growing from the start cell.


--------------------------------------------------------------------------------
PART 7: WHAT EACH PIECE DOES (FOR LEARNING)
--------------------------------------------------------------------------------

- Grid + Tilemap
  Unity's 2D tile system. The Tilemap is the "canvas" we draw the maze on.

- Tilemap Maze Renderer (script)
  Takes the maze data (a grid of Wall/Floor/Goal) and paints the right tile in each cell.
  So: same data format for every algorithm, one place that draws it. The goal cell is set by MazeController after generation.

- MazeController (script)
  The "boss": it holds the generators and the renderer. When you call Regenerate(),
  it picks the current algorithm (Generator 1, 2, or 3), generates a grid, and tells the
  renderer to draw it.

- DFS Generator / Prim Generator / CA Generator (scripts)
  Three different algorithms that all implement IGenerator. Each returns a GridData
  (width, height, and an array of Wall/Floor). The controller doesn't care which one
  it uses—same interface, same renderer.


--------------------------------------------------------------------------------
TROUBLESHOOTING
--------------------------------------------------------------------------------

- "I don't see Maze in the menu"
  Make sure the script Assets/Editor/MazeSetupEditor.cs is in the project and that
  there are no compile errors (check the Console window). Fix any errors and the
  menu should appear.

- "The maze doesn't show when I press Play"
  Check that you assigned both Wall Tile and Floor Tile on the Tilemap's Tilemap
  Maze Renderer. If either is missing, nothing will draw. Also make sure the
  Tilemap object is active (checkbox next to its name in the Hierarchy).

- "The button doesn't do anything"
  Make sure you ran Maze > Setup Maze Scene (so the button was created and wired).
  If you added your own button, in the Button's On Click () list add: MazeController,
  then choose MazeController > Regenerate ().

- "I get a null reference error"
  Usually means a reference is missing. On MazeController, ensure Tilemap Maze
  Renderer is set, and Generator 1, Generator 2, and Generator 3 are set. On Tilemap's Tilemap
  Maze Renderer, ensure Wall Tile, Floor Tile, and Goal Tile are set. If you use
  the Player, ensure MazeController and Win UI are assigned on the Player's PlayerController.

- "Player is invisible" or "I don't see the character"
  Select the Player in the Hierarchy and assign a Sprite to its Sprite Renderer component.

================================================================================
  End of tutorial
================================================================================
