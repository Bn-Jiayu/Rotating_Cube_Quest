using System.Collections.Generic;
using UnityEngine;

public class CubeState : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //sides
    public List<GameObject> front = new List<GameObject>();
    public List<GameObject> back = new List<GameObject>();
    public List<GameObject> up = new List<GameObject>();
    public List<GameObject> down = new List<GameObject>();
    public List<GameObject> left = new List<GameObject>();
    public List<GameObject> right = new List<GameObject>();

    public static bool autorotatingB = false;
    public static bool startedB = false;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Pickup(List<GameObject> cubeside)
    {
        foreach (GameObject face in cubeside)
        {
            // Attach the parent of each face (the little cube)
            // to the parent of 4th index (the little cube in the middle)
            // Unless it is already the 4th index
            if (face != cubeside[4])
            {
                face.transform.parent.transform.parent = cubeside[4].transform.parent;
            }
        }
    }

    public void Putdown(List<GameObject> littlecubes, Transform pivot)
    {
        foreach (GameObject littlecube in littlecubes)
        {
            if (littlecube != littlecubes[4])
            {
                littlecube.transform.parent.transform.parent = pivot;
            }
        }
    }

    public string Getstatestring()
    {
        string stateString = "";
        stateString += Getsidestring(up);
        stateString += Getsidestring(right);
        stateString += Getsidestring(front);
        stateString += Getsidestring(down);
        stateString += Getsidestring(left);
        stateString += Getsidestring(back);
        return stateString;
    }

    string Getsidestring(List<GameObject> side)
    {
        string sideString = "";

        foreach (GameObject face in side)
        {
            sideString += face.name[0].ToString();
        }

        return sideString;
    }
}
