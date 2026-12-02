using System.IO;
using UnityEngine;
using TMPro;

public class GameControl : MonoBehaviour
{
    public GameObject targetRoot;
    public GameObject StatusText;

    public SolvedUnion solvedUnion = null;
    public int solvedUnionIndex = -1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void ShowStatus(SolvedObject solvedObject, int cnt)
    {
        string[] stringDays = new string[] { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
        string[] stringMothes = new string[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
        string strStatus = " " + stringMothes[solvedObject.solvedHeader.month - 1] +
                           " " + solvedObject.solvedHeader.dayMonth +
                           " " + stringDays[solvedObject.solvedHeader.dayWeek - 1] +
                           " ";

        if (StatusText != null)
            StatusText.GetComponent<TMP_Text>().text = strStatus;
    }

    public void OnClickLoad()
    {
        Debug.Log("Load button clicked!");
        string filePath = Path.Combine(Application.persistentDataPath,
                                       "SolvedUnion.json");

        solvedUnion = SolvedJsonImporter.Load(filePath);
        if (solvedUnion != null)
        {
            solvedUnionIndex = 0;
            foreach (SolvedObject obj in solvedUnion.solvedObjectList)
            {
                Debug.Log("Month: " + obj.solvedHeader.month);

                foreach (SolvedItem item in obj.solvedItemList)
                {
                    Debug.Log("Solve index: " + item.solveIndex);

                    foreach (ShapePosition shape in item.shapePositionList)
                    {
                        Debug.Log(
                            $"Shape: {shape.index}, " +
                            $"Position: ({shape.position.first}," +
                            $"{shape.position.second}), " +
                            $"Orientation: {shape.orientation}"
                        );
                    }
                }
            }
            if (solvedUnion.solvedObjectList.Count > 0)
            {
                Debug.Log("First object month: " + solvedUnion.solvedObjectList[0].solvedHeader.month);
                CalendarManager calendarManager = targetRoot.GetComponent<CalendarManager>();
                if (calendarManager != null)
                {
                    calendarManager.TriggerCalendar(solvedUnion.solvedObjectList[0]);
                }
                ShowStatus(solvedUnion.solvedObjectList[0], solvedUnion.solvedObjectList.Count);
            }
        }
    }
    public void OnClickNext()
    {
        if (solvedUnion != null && solvedUnionIndex < solvedUnion.solvedObjectList.Count - 1)
        {
            solvedUnionIndex++;
            CalendarManager calendarManager = targetRoot.GetComponent<CalendarManager>();
            if (calendarManager != null)
            {
                calendarManager.TriggerCalendar(solvedUnion.solvedObjectList[solvedUnionIndex]);
            }
            ShowStatus(solvedUnion.solvedObjectList[solvedUnionIndex], solvedUnion.solvedObjectList.Count);
        }
    }
    public void OnClickPrev()
    {
        if (solvedUnion != null && solvedUnionIndex > 0)
        {
            solvedUnionIndex--;
            CalendarManager calendarManager = targetRoot.GetComponent<CalendarManager>();
            if (calendarManager != null)
            {
                calendarManager.TriggerCalendar(solvedUnion.solvedObjectList[solvedUnionIndex]);
            }
            ShowStatus(solvedUnion.solvedObjectList[solvedUnionIndex], solvedUnion.solvedObjectList.Count);
        }
    }
}

