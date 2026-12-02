/// SolvedJsonImporter.cs


using UnityEngine;
using System.IO;

public static class SolvedJsonImporter
{
    public static SolvedUnion Load(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Debug.LogError("JSON file not found: " + filePath);
            return null;
        }

        try
        {
            string json = File.ReadAllText(filePath);

            SolvedUnion data =
                JsonUtility.FromJson<SolvedUnion>(json);

            if (data == null)
            {
                Debug.LogError("JSON deserialization failed.");
                return null;
            }

            if (data.solvedObjectList == null)
                data.solvedObjectList =
                    new System.Collections.Generic.List<SolvedObject>();

            Debug.Log("Loaded JSON: " + data.jsonFileID);
            Debug.Log("Solved objects: " +
                data.solvedObjectList.Count);

            return data;
        }
        catch (System.Exception ex)
        {
            Debug.LogError("JSON import error: " + ex.Message);
            return null;
        }
    }
}
