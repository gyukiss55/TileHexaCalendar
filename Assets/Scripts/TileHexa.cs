using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

public class TileHexa : MonoBehaviour
{

    public class Pair<T>
    {
        public T Value1 { get; }
        public T Value2 { get; }

        public Pair(T value1, T value2)
        {
            Value1 = value1;
            Value2 = value2;
        }

        public override string ToString()
        {
            return $"({Value1}, {Value2})";
        }
    }

    int[,] table = new int[9, 9];

    List<int> shape1 = new List<int> { 1, 1, 1, 1 };
    List<int> shape2 = new List<int> { 3, 3, 2, 6 };
    List<int> shape3 = new List<int> { 3, 4, 3, 3 };
    List<int> shape4 = new List<int> { 1, 1, 1, 6 };
    List<int> shape5 = new List<int> { 6, 6, 2, 6, 6 };
    List<int> shape6 = new List<int> { 1, 1, 3, 4, 4 };
    List<int> shape7 = new List<int> { 1, 2, 4, 4 };
    List<int> shape8 = new List<int> { 1, 6, 6, 1 };
    List<int> shape9 = new List<int> { 6, 6, 1, 1 };
    List<int> shape10 = new List<int> { 2, 6, 6, 2 };
    List<int> shape11 = new List<int> { 1, 1, 3, 3, 5 };

    public List<List<int>> listOfShapes = new List<List<int>>();

    public List<Pair<int>> pairsInhibit = new List<Pair<int>>();

    public List<Pair<int>> pairsMonthList = new List<Pair<int>>();
    public List<Pair<int>> pairsWeekDayList = new List<Pair<int>>();
    public List<Pair<int>> pairsDayList = new List<Pair<int>>();


    public int month { get; set; }
    public int mday { get; set; }
    public int wday { get; set; }

    void InitTableBase()
    {
        pairsInhibit.Add(new Pair<int>(0, 0));
        pairsInhibit.Add(new Pair<int>(1, 0));
        pairsInhibit.Add(new Pair<int>(7, 0));
        pairsInhibit.Add(new Pair<int>(8, 0));
        pairsInhibit.Add(new Pair<int>(0, 1));
        pairsInhibit.Add(new Pair<int>(7, 1));
        pairsInhibit.Add(new Pair<int>(8, 1));
        pairsInhibit.Add(new Pair<int>(0, 2));
        pairsInhibit.Add(new Pair<int>(8, 2));
        pairsInhibit.Add(new Pair<int>(8, 3));
        pairsInhibit.Add(new Pair<int>(8, 5));
        pairsInhibit.Add(new Pair<int>(0, 6));
        pairsInhibit.Add(new Pair<int>(8, 6));
        pairsInhibit.Add(new Pair<int>(0, 7));
        pairsInhibit.Add(new Pair<int>(7, 7));
        pairsInhibit.Add(new Pair<int>(8, 7));
        pairsInhibit.Add(new Pair<int>(0, 8));
        pairsInhibit.Add(new Pair<int>(1, 8));
        pairsInhibit.Add(new Pair<int>(7, 8));
        pairsInhibit.Add(new Pair<int>(8, 8));

        DumpTable();
        foreach (var pair in pairsInhibit)
        {
            SetTable(0xf, pair);
        }
        DumpTable();

        listOfShapes.Add(shape1);
        listOfShapes.Add(shape2);
        listOfShapes.Add(shape3);
        listOfShapes.Add(shape4);
        listOfShapes.Add(shape5);
        listOfShapes.Add(shape6);
        listOfShapes.Add(shape7);
        listOfShapes.Add(shape8);
        listOfShapes.Add(shape9);
        listOfShapes.Add(shape10);
        listOfShapes.Add(shape11);

    }
    protected void SetTable(int value, Pair<int> pair)
    {
        table[pair.Value2, pair.Value1] = value;
    }

    public int GetTable(int x, int y)
    {
        return table[y, x];
    }

    public void InitTable(int month, int day, int weekDay)
    {
        InitTableBase();

        pairsMonthList.Add(new Pair<int>(0, 4)); // 1
        pairsMonthList.Add(new Pair<int>(0, 3)); // 2
        pairsMonthList.Add(new Pair<int>(1, 2)); // 3
        pairsMonthList.Add(new Pair<int>(1, 1)); // 4
        pairsMonthList.Add(new Pair<int>(2, 0)); // 5
        pairsMonthList.Add(new Pair<int>(3, 0)); // 6

        pairsMonthList.Add(new Pair<int>(5, 0)); // 7
        pairsMonthList.Add(new Pair<int>(6, 0)); // 8
        pairsMonthList.Add(new Pair<int>(6, 1)); // 9
        pairsMonthList.Add(new Pair<int>(7, 2)); // 10
        pairsMonthList.Add(new Pair<int>(7, 3)); // 11
        pairsMonthList.Add(new Pair<int>(8, 4)); // 12

        pairsWeekDayList.Add(new Pair<int>(2, 1));
        pairsWeekDayList.Add(new Pair<int>(3, 1));
        pairsWeekDayList.Add(new Pair<int>(4, 1));
        pairsWeekDayList.Add(new Pair<int>(5, 1));
        pairsWeekDayList.Add(new Pair<int>(3, 2));
        pairsWeekDayList.Add(new Pair<int>(4, 2));
        pairsWeekDayList.Add(new Pair<int>(5, 2));

        pairsDayList.Add(new Pair<int>(1, 3));
        pairsDayList.Add(new Pair<int>(2, 3));
        pairsDayList.Add(new Pair<int>(3, 3));
        pairsDayList.Add(new Pair<int>(4, 3));
        pairsDayList.Add(new Pair<int>(5, 3));
        pairsDayList.Add(new Pair<int>(6, 3));

        pairsDayList.Add(new Pair<int>(1, 4));
        pairsDayList.Add(new Pair<int>(2, 4));
        pairsDayList.Add(new Pair<int>(3, 4));
        pairsDayList.Add(new Pair<int>(4, 4));
        pairsDayList.Add(new Pair<int>(5, 4));
        pairsDayList.Add(new Pair<int>(6, 4));
        pairsDayList.Add(new Pair<int>(7, 4));

        pairsDayList.Add(new Pair<int>(1, 5));
        pairsDayList.Add(new Pair<int>(2, 5));
        pairsDayList.Add(new Pair<int>(3, 5));
        pairsDayList.Add(new Pair<int>(4, 5));
        pairsDayList.Add(new Pair<int>(5, 5));
        pairsDayList.Add(new Pair<int>(6, 5));

        pairsDayList.Add(new Pair<int>(2, 6));
        pairsDayList.Add(new Pair<int>(3, 6));
        pairsDayList.Add(new Pair<int>(4, 6));
        pairsDayList.Add(new Pair<int>(5, 6));
        pairsDayList.Add(new Pair<int>(6, 6));

        pairsDayList.Add(new Pair<int>(2, 7));
        pairsDayList.Add(new Pair<int>(3, 7));
        pairsDayList.Add(new Pair<int>(4, 7));
        pairsDayList.Add(new Pair<int>(5, 7));

        pairsDayList.Add(new Pair<int>(3, 8));
        pairsDayList.Add(new Pair<int>(4, 8));
        pairsDayList.Add(new Pair<int>(5, 8));

        var pairMonth = pairsMonthList[month - 1];
        var pairDay = pairsDayList[day - 1];
        var pairWeekDay = pairsWeekDayList[weekDay - 1];

        SetTable(0xe, pairMonth);
        SetTable(0xe, pairDay);
        SetTable(0xe, pairWeekDay);

    }

    public void DumpTable()
    {
        Debug.Log("Table:\n");
        for (int y = 0; y < 9; y++)
        {
            string tableString = "";
            if (y % 2 != 0)
                tableString += " ";
            for (int x = 0; x < 9; x++)
            {
                tableString += $"{table[y, x]:X} ";
            }
            Debug.Log(tableString);
        }
        for (int y = 0; y < 9; y++)
        {
            for (int x = 0; x < 9; x++)
            {
                if (table[y, x] != GetTable(x, y))
                {
                    Debug.Log($"GetTable ERROR {x},{y}: {table[y, x]:X}/{GetTable(x, y):X}");
                }
            }

        }
    }


    private void Start()
    {
       // InitTable(11, 30, 1);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
