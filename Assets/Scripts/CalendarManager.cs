

using System;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;


public class CalendarManager : MonoBehaviour
{
    [Header("Hexagon parameters")]
    public float sideSize = 1.0f;
    public float gapeSize = 0.1f;

    [Header("TextPrefab")]
    public GameObject textPrefab;

    TileHexa tileHexa = null;

    [Header("Material")]
    public UnityEngine.Color faceColor = new UnityEngine.Color(0f, 128f / 255f, 128f / 255f, 1f);

    private GameObject[] hexagons = new GameObject[9*9];

    private GameObject[] shapes = new GameObject[11];

    private float elapsedTime = 0f;
    int currentPhase = 0;


    void AddText(
        GameObject rootObject,
        string textIn,
        UnityEngine.Color rgbIn)
    {
        // Load prefab

        if (textPrefab == null)
        {
            Debug.LogError("TextPrefab not found in Resources folder!");
            return;
        }

        // Clone and set parent
        GameObject textObject = GameObject.Instantiate(textPrefab, rootObject.transform);

        textObject.name = "Text_" + textIn;

        // Local position and rotation
        textObject.transform.localPosition = new Vector3(0f, 0f, 0f);
        textObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f); ;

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

    

    string GetHexagonName(int x, int y)
    {
        string[] stringDays = new string[] { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
        string[] stringMothes = new string[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
        if (tileHexa.pairsWeekDayList.Count == 7)
        {
            for(int i = 0; i < tileHexa.pairsWeekDayList.Count; i++)
            {
                if (tileHexa.pairsWeekDayList[i].Value1 == x && tileHexa.pairsWeekDayList[i].Value2 == y)
                {
                    return stringDays[i];
                }
            }
        }
        if (tileHexa.pairsMonthList.Count == 12)
        {
            for(int i = 0; i < tileHexa.pairsMonthList.Count; i++)
            {
                if (tileHexa.pairsMonthList[i].Value1 == x && tileHexa.pairsMonthList[i].Value2 == y)
                {
                    return stringMothes[i];
                }
            }
        }
        if (tileHexa.pairsDayList.Count == 31)
        {
            for (int i = 0; i < tileHexa.pairsDayList.Count; i++)
            {
                if (tileHexa.pairsDayList[i].Value1 == x && tileHexa.pairsDayList[i].Value2 == y)
                {
                    return $"{i + 1}";
                }
            }

        }

        //return $"{x + 1}_{y + 1}";
        return "";
    }

    Material CreateMaterial(UnityEngine.Color color)
    {
        Material mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        if (mat.shader == null)
            mat.shader = Shader.Find("Unlit/Color");
        mat.color = color;
        return mat;
    }

    Vector3 GetPosition(int x, int y, float zOffset=0f)
    {
        float offsetX = (y % 2 == 0) ? 0f : Mathf.Sqrt(3f) * sideSize / 2f;
        Vector3 position = new Vector3(
            offsetX + Mathf.Sqrt(3f) * sideSize * x,
            3f / 2f * sideSize * y,
            zOffset);
        return position;
    }

    void CreateCalendar() // test
    {
        tileHexa = GetComponent<TileHexa>();
        if (tileHexa==null)
        {
            Debug.LogError("TileHexa component not found!");
        }
        tileHexa.InitTable(11, 30, 1);

        Material mat = CreateMaterial(faceColor);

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

                //float offsetX = (y % 2 == 0) ? 0f : Mathf.Sqrt(3f) * sideSize / 2f;

                //Vector3 position = new Vector3(
                //    posOrigo.x + offsetX + Mathf.Sqrt(3f) * sideSize * x,
                //    posOrigo.y + 3f/ 2f * sideSize * y,
                //    0f );
                Vector3 position = GetPosition(x, y);

                hexagons[y * 9 + x] = CreateHexagon(
                                                $"Hexagon_{x+1}_{y+1}",
                                                position,
                                                mat
                                                );

                string textIn = GetHexagonName(x, y);

                AddText(hexagons[y * 9 + x], textIn, UnityEngine.Color.black);

            }
        }
        tileHexa.DumpTable();
    }


    void CreateHexagonGrid() // test
    {
        Material mat = CreateMaterial(faceColor);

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

    GameObject GenerateShape(int indexShape, UnityEngine.Color shapeColor)
    {
        GameObject gameObject = new GameObject($"Shape_{indexShape + 1}");
        // Implementation for generating a shape
        gameObject.transform.SetParent(transform, false);

        Vector3 positionLocal = new Vector3(0f, 0f, 0f);

        gameObject.transform.position = new Vector3(0f, 0f, 0.1f);

        Material mat = CreateMaterial(shapeColor);
        GameObject hexa0 = CreateHexagon($"ShapeHexagon_{indexShape + 1}_1", positionLocal, mat);
        hexa0.transform.SetParent(gameObject.transform, false);
        hexa0.transform.localPosition = positionLocal;
        for (int i = 0; i < tileHexa.listOfShapes[indexShape].Count; i++)
        {
            int dir = tileHexa.listOfShapes[indexShape][i];
            switch(dir - 1)
            {
                case 0:
                    positionLocal += new Vector3(Mathf.Sqrt(3f) * sideSize, 0f,  0f);
                    break;
                case 1:
                    positionLocal += new Vector3(Mathf.Sqrt(3f) / 2f * sideSize, 3f * sideSize / 2f, 0f);
                    break;
                case 2:
                    positionLocal += new Vector3(-Mathf.Sqrt(3f) / 2f * sideSize, 3f * sideSize / 2f, 0f);
                    break;
                case 3:
                    positionLocal += new Vector3(-Mathf.Sqrt(3f) * sideSize, 0f, 0f);
                    break;
                case 4:
                    positionLocal += new Vector3(-Mathf.Sqrt(3f) / 2f * sideSize, -3f * sideSize / 2f, 0f);
                    break;
                case 5:
                    positionLocal += new Vector3(Mathf.Sqrt(3f) / 2f * sideSize, -3f * sideSize / 2f, 0f);
                    break;
            }
            GameObject hexaN = CreateHexagon($"ShapeHexagon_{indexShape + 1}_{i + 1}", positionLocal, mat);
            hexaN.transform.SetParent(gameObject.transform, false);
            hexaN.transform.localPosition = positionLocal;

        }

        return gameObject;
    }

    void GenerateShapes()
    {
        UnityEngine.Color[] shapeColor = new UnityEngine.Color[11];
        shapeColor[0] = new UnityEngine.Color(1f, 0f, 0f, 1f); // Red
        shapeColor[1] = new UnityEngine.Color(0f, 1f, 0f, 1f); // Green
        shapeColor[2] = new UnityEngine.Color(0f, 0f, 1f, 1f); // Blue
        shapeColor[3] = new UnityEngine.Color(1f, 1f, 0f, 1f); // Yellow
        shapeColor[4] = new UnityEngine.Color(1f, 0f, 1f, 1f); // Magenta
        shapeColor[5] = new UnityEngine.Color(0f, 1f, 1f, 1f); // Cyan
        shapeColor[6] = new UnityEngine.Color(0.5f, 1f, 0.5f, 1f); // Gray
        shapeColor[7] = new UnityEngine.Color(1f, 0.5f, 0f, 1f); // Orange
        shapeColor[8] = new UnityEngine.Color(0.5f, 0f, 0.5f, 1f); // Purple
        shapeColor[9] = new UnityEngine.Color(0.5f, 0.5f, 0f, 1f); // Olive
        shapeColor[10] = new UnityEngine.Color(1f, 0.5f, 0.5f, 1f); // Dark Gray

        for (int i = 0; i < tileHexa.listOfShapes.Count; i++)
        {
            shapes[i] = GenerateShape(i, shapeColor[i]);
        }
    }


    void Start()
    {
        CreateCalendar();
        // - After 0 seconds, prints "Starting 0.0"
        // - After 2 seconds, prints "WaitAndPrint 2.0"
        // - After 2 seconds, prints "Done 2.0"
        print("Starting " + Time.time);

        // Start function WaitAndPrint as a coroutine. And wait until it is completed.
        // the same as yield return WaitAndPrint(2.0f);
        //yield return StartCoroutine(routine: WaitAndPrint(2.0f));
        print("Done " + Time.time);
        GenerateShapes();
    }

    void StartAnimate(int shapeIndex,int xPos, int yPos, int dir)
    {
        Vector3 position = GetPosition(xPos, yPos, 0.1f);
        float angle = 60f * dir;
        StartCoroutine(AnimateShape(shapes[shapeIndex], position, angle, 2f));

    }

    void Update()
    {
        float currentTime = Time.realtimeSinceStartup;
        if (elapsedTime == 0f)
        {
            elapsedTime = currentTime;
            // Call your function here
        }

/*        
 *       if (currentTime - elapsedTime >= 2f)
        {
            elapsedTime = currentTime;
            // Call your function here
            if (shapes[0] != null && currentPhase == 0)
            {
                StartAnimate(0, 8, 4, 2);
                StartAnimate(1, 4, 0, 1);
                StartAnimate(2, 7, 4, 2);
                StartAnimate(3, 0, 5, 1);
                StartAnimate(4, 1, 5, 1);
                StartAnimate(5, 4, 3, 1);
                StartAnimate(6, 1, 3, 2);
                StartAnimate(7, 2, 6, 1);
                StartAnimate(8, 5, 3, 2);
                StartAnimate(9, 3, 2, 2);
                StartAnimate(10, 5, 0, 1);
            }
      
        // Example: Animate the first shape to a new position and rotation
*/
    }

    System.Collections.IEnumerator TriggerSolvedObjectIE(SolvedObject solvedObject)
    {
        while( currentPhase % 2 != 0)
        {
            yield return new WaitForSeconds(0.1f);
        }
        foreach (SolvedItem item in solvedObject.solvedItemList)
        {
            Debug.Log($"TriggerSolvedObjectIE{item}");

            currentPhase = 0;
            foreach (ShapePosition shape in item.shapePositionList)
            {
                StartAnimate(shape.index - 1, shape.position.first, shape.position.second, shape.orientation);
            }
            while (currentPhase % 2 != 0)
            {
                yield return new WaitForSeconds(0.1f);
            }
            Debug.Log($"TriggerSolvedObjectIE t:{Time.time}/ cp:{currentPhase}");
            yield return new WaitForSeconds(3f);
            Debug.Log($"TriggerSolvedObjectIE t:{Time.time}/ cp:{currentPhase}");
        }

    }

    public void TriggerCalendar(SolvedObject solvedObject)
    {
        // Call your function here
        //GenerateShapes();
        if (solvedObject != null)
        {
            Debug.Log($"TriggerCalendar called with month: {solvedObject.solvedHeader.month}, dayMonth: {solvedObject.solvedHeader.dayMonth}, dayWeek: {solvedObject.solvedHeader.dayWeek}, items: {solvedObject.solvedItemList.Count}");
            StartCoroutine(TriggerSolvedObjectIE(solvedObject));
        }
    }



    private System.Collections.IEnumerator AnimateShape(
        GameObject shape1,
        Vector3 targetLocalPosition,
        float targetAngleZ,
        float duration)
    {
        if (shape1 == null || duration <= 0f)
            yield break;

        Transform tr = shape1.transform;

        // Save initial transform
        Vector3 startPosition = tr.localPosition;
        Quaternion startRotation = tr.localRotation;

        // Target rotation around local Y axis
        Quaternion targetRotation =
            Quaternion.Euler(0f, 0f, targetAngleZ);

        float elapsed = 0f;

        currentPhase += 1;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            // Smooth interpolation
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            tr.localPosition = Vector3.Lerp(
                startPosition,
                targetLocalPosition,
                smoothT
            );

            tr.localRotation = Quaternion.Slerp(
                startRotation,
                targetRotation,
                smoothT
            );

            yield return null;
        }

        // Ensure exact final values
        tr.localPosition = targetLocalPosition;
        tr.localRotation = targetRotation;
        if(currentPhase % 2 == 1)
        {
            currentPhase++;
        }
    }
}
