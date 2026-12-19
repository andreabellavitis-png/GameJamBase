using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// The lights of the rooms.
// The first light goes on after 10 seconds, the next after 9, then 8, 7... so the lights get more and more frequent.
// Each time the light of a random room flickers for one second, then stays on for one second.
// After 30 seconds a second light follows each light, two seconds later, in another room.
// Santa loses if he is in that room when the light is on and he is not a Christmas tree.
// With Space Santa becomes a Christmas tree: he cannot move for 2 seconds, then he is Santa again.
//
// A room is a group of cells with no wall and no door (the sign : in the level file) between them.
// SantaMovement creates this component when the level starts.
public class RoomLights : MonoBehaviour
{
    public HouseGrid grid;
    public SantaMovement santa;
    public Timer.Timer timer;

    // Seconds before the first light. Then the seconds from one light going on to the next
    // are one less every time (9, 8, 7...), down to minWait.
    public float firstWait = 10f;
    public float minWait = 3f;

    public float flickerSeconds = 1f;
    public float onSeconds = 1f;

    // After this many seconds from the start of the level, every light is followed by a second one
    // in another room, secondLightDelay seconds later. It makes the level harder.
    public float secondLightAfter = 30f;
    public float secondLightDelay = 2f;

    // How long Santa stays a tree after pressing Space: never more than this.
    public float treeSeconds = 2f;

    // The number of the room of each cell. -1 = outside the house.
    int[,] roomOfCell;
    List<Light> lights = new List<Light>();

    // The rooms with the light flickering or on. Empty = all the lights are off.
    List<int> activeRooms = new List<int>();

    // True after Santa was seen: no more lights.
    bool santaSeen;

    float treeTime;

    IEnumerator Start()
    {
        yield return null; // one frame, so the grid and Santa are ready

        FindRooms();
        Debug.Log("Rooms with a light: " + lights.Count);

        float startTime = Time.time;
        float wait = firstWait;
        float nextLightTime = Time.time + wait;

        while (lights.Count > 0 && !santaSeen)
        {
            // Wait for the moment of the next light.
            while (Time.time < nextLightTime)
            {
                yield return null;
            }
            if (santaSeen)
            {
                yield break;
            }

            // The light goes on now: the count for the next one starts here, one second shorter.
            wait = Mathf.Max(wait - 1f, minWait);
            nextLightTime = Time.time + wait;

            StartCoroutine(LightRoom(0f));

            // Later in the level a second light follows the first one, in another room.
            if (Time.time - startTime >= secondLightAfter)
            {
                StartCoroutine(LightRoom(secondLightDelay));
            }
        }
    }

    // Waits for the delay, then the light of a random room flickers and stays on.
    IEnumerator LightRoom(float delay)
    {
        for (float time = 0f; time < delay; time += Time.deltaTime)
        {
            yield return null;
        }
        if (santaSeen || (timer != null && !timer.IsRunning))
        {
            yield break;
        }

        int room = PickRoom();
        if (room == -1)
        {
            yield break; // all the rooms already have the light on
        }
        activeRooms.Add(room);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayLight();
        Light roomLight = lights[room];
        Debug.Log("The light of room " + room + " flickers!");

        // Flicker: the light goes on and off very fast. It is the warning.
        for (float time = 0f; time < flickerSeconds; time += Time.deltaTime)
        {
            roomLight.enabled = (int)(time * 12f) % 2 == 0;
            yield return null;
        }

        // On: Santa must not be seen.
        roomLight.enabled = true;
        for (float time = 0f; time < onSeconds && !santaSeen; time += Time.deltaTime)
        {
            if ((timer == null || timer.IsRunning) && roomOfCell[santa.cellX, santa.cellY] == room && !santa.isTree)
            {
                Debug.Log("Santa was seen in the light: you lose!");
                santaSeen = true;
                HouseGame.caughtByLight = true;
                if (timer != null) timer.EndTimer();
                yield break; // the light stays on
            }
            yield return null;
        }

        roomLight.enabled = false;
        activeRooms.Remove(room);
    }

    // A random room with the light off. Returns -1 if there is none.
    int PickRoom()
    {
        List<int> free = new List<int>();
        for (int room = 0; room < lights.Count; room++)
        {
            if (!activeRooms.Contains(room))
            {
                free.Add(room);
            }
        }
        if (free.Count == 0)
        {
            return -1;
        }
        return free[Random.Range(0, free.Count)];
    }

    void Update()
    {
        if (Time.timeScale == 0f || (timer != null && !timer.IsRunning))
        {
            return;
        }

        // Space does nothing while Santa is already a tree: the time does not start again.
        if (!santa.isTree && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            santa.SetTree(true);
            treeTime = treeSeconds;
        }

        // Santa goes back to normal when the time is over, even if a light is still on.
        treeTime -= Time.deltaTime;
        if (santa.isTree && treeTime <= 0f)
        {
            santa.SetTree(false);
        }
    }

    // Gives a room number to every cell and creates one light in the middle of each room.
    void FindRooms()
    {
        roomOfCell = new int[grid.width, grid.height];
        for (int y = 0; y < grid.height; y++)
        {
            for (int x = 0; x < grid.width; x++)
            {
                roomOfCell[x, y] = -1;
            }
        }

        for (int y = 0; y < grid.height; y++)
        {
            for (int x = 0; x < grid.width; x++)
            {
                if (roomOfCell[x, y] != -1 || grid.GetCell(x, y) == 'X')
                {
                    continue;
                }

                // A new room: collect its cells, starting from this one.
                List<Vector2Int> cells = new List<Vector2Int>();
                AddCell(cells, x, y);

                Vector3 centre = Vector3.zero;
                foreach (Vector2Int cell in cells)
                {
                    centre += grid.CellToWorld(cell.x, cell.y) / cells.Count;
                }

                // The light of the room: off for now.
                Light roomLight = new GameObject("Light of room " + lights.Count).AddComponent<Light>();
                roomLight.transform.SetParent(transform);
                roomLight.transform.position = centre + Vector3.up * 2f;
                roomLight.type = LightType.Point;
                roomLight.color = Color.yellow;
                roomLight.intensity = 30f;
                roomLight.range = 8f;
                roomLight.enabled = false;
                lights.Add(roomLight);
            }
        }
    }

    // Adds the cell to the room, then does the same with the cells around it in the same room.
    void AddCell(List<Vector2Int> cells, int x, int y)
    {
        if (roomOfCell[x, y] != -1)
        {
            return;
        }
        roomOfCell[x, y] = lights.Count;
        cells.Add(new Vector2Int(x, y));

        if (grid.IsSameRoom(x, y, 1, 0)) AddCell(cells, x + 1, y);
        if (grid.IsSameRoom(x, y, -1, 0)) AddCell(cells, x - 1, y);
        if (grid.IsSameRoom(x, y, 0, 1)) AddCell(cells, x, y + 1);
        if (grid.IsSameRoom(x, y, 0, -1)) AddCell(cells, x, y - 1);
    }
}
