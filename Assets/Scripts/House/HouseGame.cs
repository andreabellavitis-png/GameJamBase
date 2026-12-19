// The state of the current game: what Santa has done so far.
// Everything is static, so any script can use it without a reference:
//
//   if (HouseGame.HasWin())
//   {
//       // the player won
//   }

using Unity.VisualScripting;

public static class HouseGame
{
    public static int elvesTotal;
    public static int elvesFound;
    public static bool presentDelivered;
    public static int score;
    public static bool exitedThroughChimney;
    public static bool caughtByLight;

    // Call it when a level starts: it forgets the game before.
    public static void StartGame(int numberOfElves)
    {
        elvesTotal = numberOfElves;
        elvesFound = 0;
        presentDelivered = false;
        score = 0;
        exitedThroughChimney = false;
        caughtByLight = false;
    }

    public static void AddPoints(int points)
    {
        score += points;
    }

    // True if Santa found every elf. Only then he can put the present under the tree.
    public static bool AllElvesFound()
    {
        return elvesFound == elvesTotal;
    }

    // True if the player won: all the elves found and the present delivered.
    // Only then Santa can leave through the chimney.
    // It only reads the values, so it is safe to call it every frame.
    public static bool HasWin()
    {
        return AllElvesFound() && presentDelivered;
    }
}
