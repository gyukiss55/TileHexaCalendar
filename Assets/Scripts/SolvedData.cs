// SolvedData.cs

using System;
using System.Collections.Generic;

[Serializable]
public class Position
{
    public int first;
    public int second;
}

[Serializable]
public class ShapePosition
{
    public int index;
    public Position position;
    public int orientation;
}

[Serializable]
public class SolvedItem
{
    public int solveIndex;
    public List<ShapePosition> shapePositionList =
        new List<ShapePosition>();
}

[Serializable]
public class SolvedHeader
{
    public int month;
    public int dayMonth;
    public int dayWeek;
}

[Serializable]
public class SolvedObject
{
    public SolvedHeader solvedHeader;
    public List<SolvedItem> solvedItemList =
        new List<SolvedItem>();
}

[Serializable]
public class SolvedUnion
{
    public string jsonFileID = "SolvedUnion V.1.0.0";

    public List<SolvedObject> solvedObjectList =
        new List<SolvedObject>();
}
