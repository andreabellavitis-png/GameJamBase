using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// The lights of the rooms.
// The first light goes on after 10 seconds, the next after 9, then 8, 7... so the lights get more and more frequent.
// Each time the light of a random room flickers for one second, then stays on for one second.
// Santa loses if he is in that room when the light is on and he is not a Christmas tree.
// With Space Santa becomes a Christmas tree: he cannot move until the light goes off.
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

    // The shortest time Santa stays a tree after pressing Space.
    public float treeSeconds = 1f;

    // The number of the room of each cell. -1 = outside the house.
    int[,] roomOfCell;
    List<Light> lights = new List<Light>();

    // The room with the light flickering or on. -1 = all the lights are off.
    int activeRoom = -1;

    float treeTime;

    IEnumerator Start()
    {
        yield return null; // one frame, so the grid and Santa are ready

        FindRooms();
        Debug.Log("Rooms with a light: " + lights.Count);

        float wait = firstWait;
        float nextLightTime = Time.time + wait;

        while (lights.Count > 0)
        {
            // Wait for the moment of the next light.
            while (Time.time < nextLightTime)
            {
                yield return null;
            }

            // The light goes on now: the count for the next one starts here, one second shorter.
            wait = Mathf.Max(wait - 1f, minWait);
            nextLightTime = Time.time + wait;

            activeRoom = Random.Range(0, lights.Count);
            Light roomLight = lights[activeRoom];
            Debug.Log("The light of room " + activeRoom + " flickers!");

            // Flicker: the light goes on and off very fast. It is the warning.
            for (float time = 0f; time < flickerSeconds; time += Time.deltaTime)
            {
                roomLight.enabled = (int)(time * 12f) % 2 == 0;
                yield return null;
            }

            // On: Santa must not be seen.
            roomLight.enabled = true;
            for (float time = 0f; time < onSeconds; time += Time.deltaTime)
            {
                if (roomOfCell[santa.cellX, santa.cellY] == activeRoom && !santa.isTree)
                {
                    Debug.Log("Santa was seen in the light: you lose!");
                    if (timer != null) timer.EndTimer();
                    yield break;
                }
                yield return null;
            }

            roomLight.enabled = false;
            activeRoom = -1;
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f || (timer != null && !timer.IsRunning))
        {
            return;
        }

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            santa.SetTree(true);
            treeTime = treeSeconds;
        }

        // Santa goes back to normal when the time is over and all the lights are off.
        treeTime -= Time.deltaTime;
        if (santa.isTree && treeTime <= 0f && activeRoom == -1)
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
