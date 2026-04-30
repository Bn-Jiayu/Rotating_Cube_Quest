using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class PivotRotation : MonoBehaviour
{
    // ✅ 新增旗標
    public bool isPlayerMove = false;

    private List<GameObject> activeside;
    private Vector3 localForward;
    private Vector3 mouseRef;
    private bool draggingB = false;
    private bool autorotatingB = false;
    private float sensitivity = 0.4f;
    private float speedF = 300f;

    private Vector3 rotation;

    private Quaternion targetQuaternion;

    private ReadCube ReadCube;
    private CubeState CubeState;
    private AudioSource audioSource;

    CubeMap CubeMap;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ReadCube = FindFirstObjectByType<ReadCube>();
        CubeState = FindFirstObjectByType<CubeState>();
        CubeMap = FindFirstObjectByType<CubeMap>();

        audioSource = GetComponent<AudioSource>();
    }

    // LateUpdate is called once per frame at the end
    void LateUpdate()
    {
        if (draggingB && !autorotatingB)
        {
            Spinside(activeside);
            if (Input.GetMouseButtonUp(0))
            {
                draggingB = false;
                Rotatetorightangle();
            }
        }

        if (autorotatingB)
        {
            Autorotate();
            audioSource.Play();
        }
    }

    public void Rotate(List<GameObject> side)
    {
        activeside = side;
        mouseRef = Input.mousePosition;
        draggingB = true;

        // ✅ 玩家開始操作
        isPlayerMove = true;

        // create a vector to rotate around
        localForward = Vector3.zero - side[4].transform.parent.transform.localPosition;
    }

    public void Rotatetorightangle()
    {
        Vector3 vec = transform.localEulerAngles;

        // round vec to nearest 90 degrees
        vec.x = Mathf.Round(vec.x / 90) * 90;
        vec.y = Mathf.Round(vec.y / 90) * 90;
        vec.z = Mathf.Round(vec.z / 90) * 90;

        targetQuaternion.eulerAngles = vec;
        autorotatingB = true;
    }

    public void Startautorotate(List<GameObject> side, float angle)
    {
        CubeState.Pickup(side);
        Vector3 localForward = Vector3.zero - side[4].transform.parent.transform.localPosition;
        targetQuaternion = Quaternion.AngleAxis(angle, localForward) * transform.localRotation;
        activeside = side;
        autorotatingB = true;
    }

    private void Spinside(List<GameObject> side)
    {
        // reset the rotation 
        rotation = Vector3.zero;

        // current mouse position minus the last mouse position
        Vector3 mouseOffet = (Input.mousePosition - mouseRef);

        if (side == CubeState.up)
        {
            rotation.y = ((mouseOffet.x + mouseOffet.y) * sensitivity * 1);
        }

        if (side == CubeState.down)
        {
            rotation.y = ((mouseOffet.x + mouseOffet.y) * sensitivity * -1);
        }

        if (side == CubeState.left)
        {
            rotation.z = ((mouseOffet.x + mouseOffet.y) * sensitivity * 1);
        }

        if (side == CubeState.right)
        {
            rotation.z = ((mouseOffet.x + mouseOffet.y) * sensitivity * -1);
        }

        if (side == CubeState.front)
        {
            rotation.x = ((mouseOffet.x + mouseOffet.y) * sensitivity * -1);
        }

        if (side == CubeState.back)
        {
            rotation.x = ((mouseOffet.x + mouseOffet.y) * sensitivity * 1);
        }

        // rotate
        transform.Rotate(rotation, Space.Self);

        // store mouse
        mouseRef = Input.mousePosition;
    }

    private void Autorotate()
    {
        draggingB = false;
        var step = speedF * Time.deltaTime;
        transform.localRotation = Quaternion.RotateTowards(transform.localRotation, targetQuaternion, step);

        // if within one degree, set angle to target angle and end the rotation
        if (Quaternion.Angle(transform.localRotation, targetQuaternion) <= 1)
        {
            transform.localRotation = targetQuaternion;

            // unparent the littie cubes
            CubeState.Putdown(activeside, transform.parent);

            if (isPlayerMove && Automate.shuffledB)
            {
                CubeMap.checkB = true;
                
                // Reset，避免重複觸發
                isPlayerMove = false;
            }
            ReadCube.Readstate();

            CubeState.autorotatingB = false;
            autorotatingB = false;
        }
    }
}