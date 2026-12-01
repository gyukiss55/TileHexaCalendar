
using UnityEngine;
using TMPro;



public class CalendarManager : MonoBehaviour
{
    [Header("Hexagon parameters")]
    public float sideSize = 1.0f;
    public float gapeSize = 0.1f;

    [Header("TextPrefab")]
    public GameObject textPrefab;

    TileHexa tileHexa = null;

    [Header("Material")]
    public Color faceColor = new Color(0f, 128f / 255f, 128f / 255f, 1f);

    private GameObject[] hexagons = new GameObject[9*9];

    void AddText(
        GameObject rootObject,
        string textIn,
        Color rgbIn)
    {
        // Load prefab

        if (textPrefab == null)
        {
            Debug.LogError("TextPrefab not found in Resources folder!");
            return;
        }

        // Clone and set parent
        GameObject textObject = Object.Instantiate(textPrefab, rootObject.transform);

        textObject.name = "Text_" + textIn;

        // Local position and rotation
        textObject.transform.localPosition = Vector3.zero;
        textObject.transform.localRotation = Quaternion.identity;

        // Set TextMeshPro properties
        TMP_Text tmp = textObject.GetComponent<TMP_Text>();

        if (tmp == null)
            tmp = textObject.GetComponentInChildren<TMP_Text>();

        if (tmp == null)
        {
            Debug.LogError("TextMeshPro component not found in TextPrefab!");
            return;
        }

        tmp.text = textIn;
        tmp.color = rgbIn;

    }
    void Start()
    {
        CreateCalendar();
    }

    void CreateCalendar() // test
    {
        tileHexa = GetComponent<TileHexa>();
        if (tileHexa==null)
        {
            Debug.LogError("TileHexa component not found!");
        }
        tileHexa.InitTable(11, 30, 1);

        Material mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));

        if (mat.shader == null)
            mat.shader = Shader.Find("Unlit/Color");

        mat.color = faceColor;

        Vector3 posOrigo = new Vector3(0f, 0f, 0f);

        for(int y = 0;y < 9; y++)
        {
            for (int x = 0;x < 9; x++)
            {
                int value = tileHexa.GetTable(x, y);
                Debug.Log($"Hexagon {x},{y}: {value}");
                if (value == 0xf)
                {
                    continue;
                }

                float offsetX = (y % 2 == 0) ? 0f : Mathf.Sqrt(3f) * sideSize / 2f;

                Vector3 position = new Vector3(
                    posOrigo.x + offsetX + Mathf.Sqrt(3f) * sideSize * x,
                    posOrigo.y + 3f/ 2f * sideSize * y,
                    0f );

                hexagons[y * 9 + x] = CreateHexagon(
                                                $"Hexagon_{x+1}_{y+1}",
                                                position,
                                                mat
                                                );

                AddText(hexagons[y * 9 + x], $"{x + 1}_{y + 1}", Color.black);

            }
        }
        tileHexa.DumpTable();
    }


    void CreateHexagonGrid() // test
    {
        Material mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));

        if (mat.shader == null)
            mat.shader = Shader.Find("Unlit/Color");

        mat.color = faceColor;

        // Create central hexagon
        GameObject center = CreateHexagon("Hexagon_0", Vector3.zero, mat);
        hexagons[0] = center;

        // Distance between centres of neighbouring hexagons
        float centerDistance = Mathf.Sqrt(3f) * sideSize;

        // Six neighbouring hexagons
        for (int i = 0; i < 6; i++)
        {
            float angle = i * 60f * Mathf.Deg2Rad + 30f * Mathf.Deg2Rad;

            Vector3 position = new Vector3(
                centerDistance * Mathf.Cos(angle),
                centerDistance * Mathf.Sin(angle),
                0f
            );

            hexagons[i + 1] = CreateHexagon(
                $"Hexagon_{i + 1}",
                position,
                mat
            );
        }
    }

    GameObject CreateHexagon(string objectName,
                             Vector3 position,
                             Material material)
    {
        GameObject hex = new GameObject(objectName);

        hex.transform.SetParent(transform, false);

        hex.transform.position = position;

        Mesh mesh = new Mesh();
        mesh.name = "HexagonMesh";

        Vector3[] vertices = new Vector3[7];

        // Centre vertex
        vertices[0] = Vector3.zero;

        // Six corner vertices
        for (int i = 0; i < 6; i++)
        {
            float angle = i * 60f * Mathf.Deg2Rad + 30f * Mathf.Deg2Rad;

            vertices[i + 1] = new Vector3(
                (sideSize - gapeSize) * Mathf.Cos(angle),
                (sideSize - gapeSize) * Mathf.Sin(angle),
                0f
            );
        }

        // Six triangles forming the face
        int[] triangles = new int[18];

        for (int i = 0; i < 6; i++)
        {
            int t = i * 3;

            triangles[t] = 0;
            triangles[t + 1] = i + 1;
            triangles[t + 2] = (i + 1) % 6 + 1;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        MeshFilter mf = hex.AddComponent<MeshFilter>();
        mf.mesh = mesh;

        MeshRenderer mr = hex.AddComponent<MeshRenderer>();
        mr.material = material;

        return hex;
    }
}
