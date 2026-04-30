using UnityEngine;
using Kociemba;
using System.Collections.Generic;

public class SolveTwoPhase : MonoBehaviour
{
    public ReadCube ReadCube;
    public CubeState CubeState;
    public CubeMap CubeMap;

    private bool doonceB = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CubeState = FindFirstObjectByType<CubeState>();
        ReadCube = FindFirstObjectByType<ReadCube>();
        CubeMap = FindFirstObjectByType<CubeMap>();
    }

    // Update is called once per frame
    void Update()
    {
        if (CubeState.startedB && doonceB)
        {
            doonceB = false;
            Solver();
        }
    }

    public void Solver()
    {
        ReadCube.Readstate();

        // get the state of the cube as the string
        string moveString = CubeState.Getstatestring();
        Debug.Log(moveString);

        // solve the cube
        string infoS = "";

        // First time build the tables
        //string solutionS = SearchRunTime.solution(moveString, out infoS, buildTables: true);

        // Every other time
        string solutionS = Search.solution(moveString, out infoS);

        // convert the solved moves from a string to a list
        List<string> solutionList = Stringtolist(solutionS);

        // Automate the list
        Automate.moveList = solutionList;

        Debug.Log(infoS);
    }

    List<string> Stringtolist(string solutionS)
    {
        List<string> solutionList = new List<string>(solutionS.Split(new string[] { " " }, System.StringSplitOptions.RemoveEmptyEntries));
        return solutionList;
    }
}
