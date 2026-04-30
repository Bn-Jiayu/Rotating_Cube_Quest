
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

public class SelectFace : MonoBehaviour
{
    CubeState CubeState;
    ReadCube ReadCube;
    CubeMap CubeMap;
    int layerMask = 1 << 8;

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
        if (Input.GetMouseButtonDown(0) && !CubeState.autorotatingB)
        {
            // read the current state of cube
            ReadCube.Readstate();

            // raycast from the mouse towards the cube to see if a face is hit
            RaycastHit hit;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out hit, 100.0f, layerMask))
            {
                GameObject face = hit.collider.gameObject;

                // Make a list of all the sides (lsits of face gameobjects)
                List<List<GameObject>> Cubesides = new List<List<GameObject>>()
                {
                    CubeState.up, CubeState.down, CubeState.left, CubeState.right, CubeState.front, CubeState.back,
                };

                // if the face het exists within a side 
                foreach (List<GameObject> cubeside in Cubesides)
                {
                    if (cubeside.Contains(face))
                    {
                        // Pick it up
                        CubeState.Pickup(cubeside);

                        // start the side rotation logic
                        cubeside[4].transform.parent.GetComponent<PivotRotation>().Rotate(cubeside);
                    }
                }
            }
        }
    }
}
