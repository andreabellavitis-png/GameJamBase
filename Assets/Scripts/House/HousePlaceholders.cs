using UnityEngine;

public class HousePlaceholders : MonoBehaviour
{
    public HouseGrid grid;

    // A normal 3D material (shader "Universal Render Pipeline/Lit").
    // Each cube gets a copy of it with its own colour.
    public Material cubeMaterial;

    // The real materials, with a texture. If one is empty, the coloured cubes are used instead.
    public Material wallMaterial;
    public Material floorMaterial;
    [SerializeField] private Sprite milkAndCookiesSprite;
    [SerializeField] private Sprite chimneySprite;
    private RectInt chimneyArea;

    [System.Serializable]
    private class Prop
    {
        public string nome;
        public Sprite sprite;
        public int x, y;
        [Min(1)] public int width = 1, height = 1;
        public bool rotate90;
    }

    [SerializeField] private Prop[] props = new Prop[0];
    private bool[,] furnished;

    // How many cells one copy of the floor texture covers: along the planks (X) and across them (Z).
    // The texture has 8 planks. A bigger number makes the planks longer (X) or wider (Z).
    // The length is much bigger than the width: with short planks the floor looks like a brick wall.
    public float floorTextureCellsX = 12f;
    public float floorTextureCellsZ = 4f;

    public float wallHeight = 0.6f;
    public float wallThickness = 0.1f;

    // The line on the floor under a door: just above the floor, so it does not flicker with it.
    public float doorLineHeight = 0.02f;

    // One copy of the wall material, shared by all the walls.
    Material wallCopy;

    void Start()
    {
        furnished = new bool[grid.width, grid.height];
        CreateChimney();
        foreach (Prop prop in props)
            CreateProp(prop);

        if (wallMaterial != null)
        {
            // A wall is one cell wide but less than one cell tall: show only a part of the texture
            // in height, so the bricks are not squashed.
            wallCopy = new Material(wallMaterial);
            wallCopy.mainTextureScale = new Vector2(1f, wallHeight / grid.cellSize);
        }

        for (int y = 0; y < grid.height; y++)
        {
            for (int x = 0; x < grid.width; x++)
            {
                BuildCell(x, y);
                BuildWalls(x, y);
            }
        }
    }

    // L'apertura del camino coincide con lo spawn di Santa.
    void CreateChimney()
    {
        Vector2Int spawn = grid.FindCell('C');
        if (chimneySprite == null || spawn.x < 0) return;

        chimneyArea = new RectInt(spawn.x - 1, spawn.y - 1, 3, 4);
        foreach (Vector2Int p in chimneyArea.allPositionsWithin)
        {
            if (!grid.IsInside(p.x, p.y)) continue;
            char cell = grid.GetCell(p.x, p.y);
            if (cell == 'M' || cell == 'C') furnished[p.x, p.y] = true;
        }

        DrawSprite(new Prop
        {
            nome = "Caminetto", sprite = chimneySprite,
            x = chimneyArea.x, y = chimneyArea.y,
            width = chimneyArea.width, height = chimneyArea.height
        });
    }

    // Un solo sprite per il rettangolo di caselle occupate.
    void CreateProp(Prop prop)
    {
        if (prop.sprite == null || prop.width < 1 || prop.height < 1) return;

        for (int x = prop.x; x < prop.x + prop.width; x++)
        for (int y = prop.y; y < prop.y + prop.height; y++)
        {
            if (x < 0 || y < 0 || x >= grid.width || y >= grid.height) return;
            char cell = grid.GetCell(x, y);
            if (furnished[x, y] || !"MHTP".Contains(cell)) return;
        }

        for (int x = prop.x; x < prop.x + prop.width; x++)
        for (int y = prop.y; y < prop.y + prop.height; y++)
            furnished[x, y] = true;

        DrawSprite(prop);
    }

    // True if all the cells of the prop are a carpet: it stays flat on the floor.
    bool IsCarpet(Prop prop)
    {
        for (int x = prop.x; x < prop.x + prop.width; x++)
        for (int y = prop.y; y < prop.y + prop.height; y++)
        {
            if (!grid.IsInside(x, y) || grid.GetCell(x, y) != 'T') return false;
        }
        return true;
    }

    void DrawSprite(Prop prop)
    {
        if (IsCarpet(prop))
        {
            DrawFlatSprite(prop);
        }
        else
        {
            DrawStandingSprite(prop);
        }
    }

    // The picture stands on the floor and looks at the camera, like Santa.
    // It is not lifted above the walls: a wall or a 3D model in front of it covers it.
    void DrawStandingSprite(Prop prop)
    {
        Vector3 first = grid.CellToWorld(prop.x, prop.y);
        Vector3 last = grid.CellToWorld(prop.x + prop.width - 1, prop.y + prop.height - 1);

        // The feet: the middle of the south edge of the cells, the one near the camera.
        Transform item = new GameObject(prop.nome).transform;
        item.SetParent(transform);
        item.position = new Vector3((first.x + last.x) / 2f, 0.02f, first.z - grid.cellSize / 2f);
        item.gameObject.AddComponent<SpriteBillboard>();

        // As wide as its cells. The height follows the drawing, so it is not squashed.
        Bounds bounds = prop.sprite.bounds;
        float wide = prop.rotate90 ? bounds.size.y : bounds.size.x;
        float tall = prop.rotate90 ? bounds.size.x : bounds.size.y;
        float scale = prop.width * grid.cellSize / wide;

        // The picture is a child, moved up so its bottom edge is on the feet.
        Transform child = new GameObject("Picture").transform;
        child.SetParent(item, false);
        child.localRotation = Quaternion.Euler(0f, 0f, prop.rotate90 ? 90f : 0f);
        child.localScale = new Vector3(scale, scale, 1f);
        child.localPosition = Vector3.up * (tall * scale / 2f) - child.localRotation * (bounds.center * scale);

        SpriteRenderer picture = child.gameObject.AddComponent<SpriteRenderer>();
        picture.sprite = prop.sprite;
        picture.sortingOrder = -1; // behind Santa and the elves
    }

    // The picture lies on the floor and covers exactly its cells.
    void DrawFlatSprite(Prop prop)
    {
        Transform item = new GameObject(prop.nome).transform;
        item.SetParent(transform);
        Vector3 first = grid.CellToWorld(prop.x, prop.y);
        Vector3 last = grid.CellToWorld(prop.x + prop.width - 1, prop.y + prop.height - 1);
        item.position = (first + last) / 2f + Vector3.up * 0.04f;
        item.rotation = Quaternion.Euler(90f, 0f, prop.rotate90 ? 90f : 0f);

        Vector2 size = prop.sprite.rect.size / prop.sprite.pixelsPerUnit;
        float w = prop.rotate90 ? prop.height : prop.width;
        float h = prop.rotate90 ? prop.width : prop.height;
        item.localScale = new Vector3(w / size.x, h / size.y, 1f) * grid.cellSize;
        SpriteRenderer picture = item.gameObject.AddComponent<SpriteRenderer>();
        picture.sprite = prop.sprite;
        picture.sortingOrder = -1;
    }

    void BuildCell(int x, int y)
    {
        char cell = grid.GetCell(x, y);

        if (cell == 'X')
        {
            return; // outside the house: nothing to build
        }

        if (floorMaterial != null)
        {
            CreateFloor(x, y);
        }
        else
        {
            // No floor material: a coloured tile, with a small gap so the grid lines are visible.
            CreateCube("Floor", x, y, 0.95f, 0.1f, -0.05f, new Color(0.75f, 0.65f, 0.5f));
        }

        if (furnished[x, y]) return;

        if (cell == 'M')
        {
            CreateCube("Marker", x, y, 0.8f, 0.6f, 0.3f, new Color(0.45f, 0.28f, 0.15f)); // furniture: brown
        }
        else if (cell == 'H')
        {
            CreateCube("Marker", x, y, 0.8f, 0.6f, 0.3f, new Color(0.95f, 0.85f, 0.2f));  // hiding place: yellow
        }
        else if (cell == 'T')
        {
            CreateCube("Marker", x, y, 0.9f, 0.05f, 0.03f, new Color(0.6f, 0.2f, 0.7f));  // carpet: purple
        }
        else if (cell == 'S')
        {
            CreateCube("Marker", x, y, 0.4f, 0.3f, 0.15f, new Color(0.4f, 0.3f, 0.25f));  // cigarettes: dark brown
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
            GameObject item = new GameObject("Marker " + x + "," + y);
            item.transform.SetParent(transform);
            item.transform.position = grid.CellToWorld(x, y) + Vector3.up * 0.35f;
            item.transform.localScale = Vector3.one * (0.8f * grid.cellSize);
            item.AddComponent<SpriteRenderer>().sprite = milkAndCookiesSprite;
            item.AddComponent<SpriteBillboard>();
        }
    }

    // Builds the walls around one cell.
    void BuildWalls(int x, int y)
    {
        // Two cells next to each other share one edge. To build each wall only once,
        // every cell builds its right and its top wall...
        BuildWall(x, y, 1, 0);
        BuildWall(x, y, 0, 1);

        // ...and only the cells on the border build the left and the bottom wall.
        if (x == 0)
        {
            BuildWall(x, y, -1, 0);
        }
        if (y == 0)
        {
            BuildWall(x, y, 0, -1);
        }
    }

    // Builds a thin wall on one edge of a cell, if the map has a wall there.
    // The step says which edge: (1, 0) right, (-1, 0) left, (0, 1) up, (0, -1) down.
    void BuildWall(int x, int y, int stepX, int stepY)
    {
        // A door is a line on the floor, thin like a wall and with the same colour, but flat:
        // it only shows where the door is. Santa walks over it.
        bool isDoor = grid.HasDoor(x, y, stepX, stepY);

        if (!isDoor && !grid.HasWall(x, y, stepX, stepY))
        {
            return;
        }

        if (chimneyArea.Contains(new Vector2Int(x, y)) &&
            chimneyArea.Contains(new Vector2Int(x + stepX, y + stepY))) return;

        float tall = isDoor ? doorLineHeight : wallHeight;
        GameObject wall = CreateCube(isDoor ? "Door" : "Wall", x, y, 1f, tall, tall / 2f, new Color(0.55f, 0.55f, 0.6f));

        // Move the cube from the centre of the cell to the edge: half a cell in the direction of the step.
        wall.transform.position += new Vector3(stepX, 0f, stepY) * (grid.cellSize / 2f);

        // Make it thin. A wall on the left or right edge is thin along X, the others along Z.
        Vector3 size = wall.transform.localScale;
        if (stepX != 0)
        {
            size.x = wallThickness;
        }
        else
        {
            size.z = wallThickness;
        }
        wall.transform.localScale = size;

        if (wallCopy != null)
        {
            wall.GetComponent<Renderer>().sharedMaterial = wallCopy;
        }
    }

    // Creates the floor of one cell: a flat square with the floor texture.
    void CreateFloor(int x, int y)
    {
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Quad);
        floor.name = "Floor " + x + "," + y;
        floor.transform.SetParent(transform);
        floor.transform.position = grid.CellToWorld(x, y);

        // A quad stands up like a wall: turn it so it lies on the ground and looks up.
        floor.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        floor.transform.localScale = new Vector3(grid.cellSize, grid.cellSize, 1f);

        // Each cell shows a different part of the texture, so the drawing continues
        // from one cell to the next instead of repeating in every cell.
        Renderer floorRenderer = floor.GetComponent<Renderer>();
        floorRenderer.material = floorMaterial;
        floorRenderer.material.mainTextureScale = new Vector2(1f / floorTextureCellsX, 1f / floorTextureCellsZ);
        floorRenderer.material.mainTextureOffset = new Vector2(x / floorTextureCellsX, y / floorTextureCellsZ);

        Destroy(floor.GetComponent<Collider>());
    }

    // Creates one cube on a cell and returns it.
    //   cubeName  = "Floor", "Marker" or "Wall": Santa removes the marker of an elf when he finds it
    //   side      = how wide it is, compared to the cell (1 = the whole cell)
    //   tall      = how tall it is
    //   centreY   = height of the centre of the cube above the floor
    GameObject CreateCube(string cubeName, int x, int y, float side, float tall, float centreY, Color color)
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

        return cube;
    }
}
