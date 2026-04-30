using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

public class Automate : MonoBehaviour
{
    public static List<string> moveList = new List<string>() { };
    public GameObject cube;
    public GameObject cubem;
    public GameObject stratB;
    public GameObject cuF;

    public GameObject bodyI;
    public GameObject BI;
    public GameObject NI;
    public GameObject levelname;
    public GameObject levelnum;
    public GameObject stC;
    public GameObject targetI;
    public GameObject stepbg;

    // ✅ 新增旗標
    public static bool shuffledB = false;

    private readonly List<String> allmovesS = new List<string>() { "U", "D", "L", "R", "F", "B", "U2", "D2", "L2", "R2", "F2", "B2", "U'", "D'", "L'", "R'", "F'", "B'" };
    private CubeState CubeState;
    private ReadCube ReadCube;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CubeState = FindFirstObjectByType<CubeState>();
        ReadCube = FindFirstObjectByType<ReadCube>();

        cube.SetActive(false);
        cubem.SetActive(false);
        stC.SetActive(false);
        targetI.SetActive(false);
        levelname.SetActive(false);
        levelnum.SetActive(false);
        cuF.SetActive(false);
        stepbg.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (moveList.Count > 0 && !CubeState.autorotatingB && CubeState.startedB)
        {
            // do the move at the first index
            Domove(moveList[0]);

            // remove the move at the first index
            moveList.Remove(moveList[0]);
        }
    }

    public void Shuffle()
    {
        cube.SetActive(true);
        cubem.SetActive(true);
        stC.SetActive(true);
        targetI.SetActive(true);
        levelname.SetActive(true);
        levelnum.SetActive(true);
        cuF.SetActive(true);
        stepbg.SetActive(true);

        Invoke(nameof(DoShuffle), 0.1f); // 延遲0.05秒再執行洗牌

        stratB.SetActive(false);
        BI.SetActive(false);
        NI.SetActive(false);
        bodyI.SetActive(false);
    }

    private void DoShuffle()
    {
        List<string> moves = new List<string>();
        int shuffleLength = UnityEngine.Random.Range(10, 30);

        for (int i = 0; i < shuffleLength; i++)
        {
            int randommoveI = UnityEngine.Random.Range(0, allmovesS.Count);
            moves.Add(allmovesS[randommoveI]);
        }

        moveList = moves;
        shuffledB = true;
    }

    void Rotateside(List<GameObject> side, float angle)
    {
        // automatically rotate the side by the angle
        PivotRotation pr = side[4].transform.parent.GetComponent<PivotRotation>();
        pr.Startautorotate(side, angle);

    }

    void Domove(string move)
    {
        ReadCube.Readstate();
        CubeState.autorotatingB = true;

        if (move == "U")
        {
            Rotateside(CubeState.up, -90);
            //Debug.Log("U");
        }

        if (move == "U'")
        {
            Rotateside(CubeState.up, 90);
            //Debug.Log("U");
        }

        if (move == "U2")
        {
            Rotateside(CubeState.up, -180);
        }

        if (move == "D")
        {
            Rotateside(CubeState.down, -90);
        }

        if (move == "D'")
        {
            Rotateside(CubeState.down, 90);
        }

        if (move == "D2")
        {
            Rotateside(CubeState.down, -180);
        }

        if (move == "L")
        {
            Rotateside(CubeState.left, -90);
        }

        if (move == "L'")
        {
            Rotateside(CubeState.left, 90);
        }

        if (move == "L2")
        {
            Rotateside(CubeState.left, -180);
        }

        if (move == "R")
        {
            Rotateside(CubeState.right, -90);
        }

        if (move == "R'")
        {
            Rotateside(CubeState.right, 90);
        }

        if (move == "R2")
        {
            Rotateside(CubeState.right, -180);
        }

        if (move == "F")
        {
            Rotateside(CubeState.front, -90);
        }

        if (move == "F'")
        {
            Rotateside(CubeState.front, 90);
        }

        if (move == "F2")
        {
            Rotateside(CubeState.front, -180);
        }

        if (move == "B")
        {
            Rotateside(CubeState.back, -90);
        }

        if (move == "B'")
        {
            Rotateside(CubeState.back, 90);
        }

        if (move == "B2")
        {
            Rotateside(CubeState.back, -180);
        }
    }
}
