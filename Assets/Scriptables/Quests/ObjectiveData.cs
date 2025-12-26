using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ObjectiveData
{
    public ObjectiveType type;
    public string targetId;
    public int requiredAmount = 1;
    public string description;

}

public enum ObjectiveType { Collect, Kill, GoTo }
