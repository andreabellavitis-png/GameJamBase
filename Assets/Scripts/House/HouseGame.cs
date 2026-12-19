// The state of the current game: what Santa has done so far.
// Everything is static, so any script can use it without a reference:
//
//   if (HouseGame.HasWin())
//   {
//       // the player won
//   }
public static class HouseGame
{
    public static int elvesTotal;
    public static int elvesFound;
    public static bool presentDelivered;

    // Call it when a level starts: it forgets the game before.
    public static void StartGame(int numberOfElves)
    {
        elvesTotal = numberOfElves;
        elvesFound = 0;
        presentDelivered = false;
    }

    // True if the player won: all the elves found and the present delivered.
    // It only reads the values, so it is safe to call it every frame.
    public static bool HasWin()
    {
        return elvesFound == elvesTotal && presentDelivered;
    }
}
