using UnityEngine;

// Builds a temporary house made of coloured cubes, one for each cell of the grid.
// It is only here until the real 3D models arrive: then remove this component.
public class HousePlaceholders : MonoBehaviour
{
    public HouseGrid grid;

    // A normal 3D material (shader "Universal Render Pipeline/Lit").
    // Each cube gets a copy of it with its own colour.
    public Material cubeMaterial;

    void Start()
    {
        for (int y = 0; y < grid.height; y++)
        {
            for (int x = 0; x < grid.width; x++)
            {
                BuildCell(x, y);
            }
        }
    }

    void BuildCell(int x, int y)
    {
        char cell = grid.GetCell(x, y);

        // Every cell has a floor tile, with a small gap so the grid lines are visible.
        CreateCube("Floor", x, y, 0.95f, 0.1f, -0.05f, new Color(0.75f, 0.65f, 0.5f));

        if (cell == '#')
        {
            CreateCube("Marker", x, y, 1f, 1f, 0.5f, new Color(0.55f, 0.55f, 0.6f));     // wall: grey
        }
        else if (cell == 'M')
        {
            CreateCube("Marker", x, y, 0.8f, 0.6f, 0.3f, new Color(0.45f, 0.28f, 0.15f)); // furniture: brown
        }
        else if (cell == 'C')
        {
            CreateCube("Marker", x, y, 0.9f, 0.05f, 0.03f, new Color(0.9f, 0.4f, 0.1f));  // chimney: orange
        }
        else if (cell == 'E')
        {
            CreateCube("Marker", x, y, 0.4f, 0.6f, 0.3f, new Color(0.2f, 0.7f, 0.2f));    // elf: green
        }
        else if (cell == 'P')
        {
            CreateCube("Marker", x, y, 0.9f, 0.05f, 0.03f, new Color(0.8f, 0.1f, 0.1f));  // present place: red
        }
        else if (cell == 'L')
        {
            CreateCube("Marker", x, y, 0.4f, 0.3f, 0.15f, Color.white);                   // milk and cookies: white
        }
    }

    // Creates one cube on a cell.
    //   cubeName  = "Floor" or "Marker": Santa removes the marker of an elf when he finds it
    //   side      = how wide it is, compared to the cell (1 = the whole cell)
    //   tall      = how tall it is
    //   centreY   = height of the centre of the cube above the floor
    void CreateCube(string cubeName, int x, int y, float side, float tall, float centreY, Color color)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = cubeName + " " + x + "," + y;
        cube.transform.SetParent(transform);
        cube.transform.position = grid.CellToWorld(x, y) + new Vector3(0f, centreY, 0f);
        cube.transform.localScale = new Vector3(side * grid.cellSize, tall, side * grid.cellSize);

        Renderer cubeRenderer = cube.GetComponent<Renderer>();
        cubeRenderer.material = cubeMaterial;
        cubeRenderer.material.color = color;

        // The grid decides where Santa can walk, so the cubes do not need colliders.
        Destroy(cube.GetComponent<Collider>());
    }
}
