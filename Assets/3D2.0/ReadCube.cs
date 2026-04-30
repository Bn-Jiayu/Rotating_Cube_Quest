using System.Collections.Generic;
using System.Xml;
using Unity.VisualScripting.Antlr3.Runtime;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ReadCube : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Transform tUp;
    public Transform tDown;
    public Transform tLeft;
    public Transform tRight;
    public Transform tFront;
    public Transform tBack;

    private List<GameObject> frontRays = new List<GameObject>();
    private List<GameObject> backRays = new List<GameObject>();
    private List<GameObject> upRays = new List<GameObject>();
    private List<GameObject> downRays = new List<GameObject>();
    private List<GameObject> leftRays = new List<GameObject>();
    private List<GameObject> rightRays = new List<GameObject>();

    public GameObject emptyGo;

    private int layerMask = 1 << 8; // this layermask is for the faces of the cube only

    CubeState CubeState;
    CubeMap CubeMap;

    public TextMeshProUGUI stepT;

    void Start()
    {
        Setraytransforms();

        CubeState = FindFirstObjectByType<CubeState>();
        CubeMap = FindFirstObjectByType<CubeMap>();
        Readstate();

        CubeState.startedB = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Readstate()
    {
        CubeState = FindFirstObjectByType<CubeState>();

        // set the state of each position in the list of sides so we know what colar is in what position
        CubeState.up = Readface(upRays, tUp);
        CubeState.down = Readface(downRays, tDown);
        CubeState.left = Readface(leftRays, tLeft);
        CubeState.right = Readface(rightRays, tRight);
        CubeState.front = Readface(frontRays, tFront);
        CubeState.back = Readface(backRays, tBack);

        /*
        // 測試：印出每個面的 ray 結果
        PrintFace("Up", CubeState.up);
        PrintFace("Down", CubeState.down);
        PrintFace("Left", CubeState.left);
        PrintFace("Right", CubeState.right);
        PrintFace("Front", CubeState.front);
        PrintFace("Back", CubeState.back);
        */

        // update the map with the found positions
        CubeMap.Set();
        
        if (CubeMap.checkB)
        {
            switch (CubeMap.levelName)
            {
                case "3D2Scene":

                    if (CubeMap.Checkanswer(CubeMap.down))
                    {
                        CubeMap.Win();
                    }
                    else
                    {
                        CubeMap.stepC--;
                        stepT.text = CubeMap.stepC.ToString();

                        if(CubeMap.stepC == 0)
                        {
                            // 取得目前場景名稱
                            string currentScene = SceneManager.GetActiveScene().name;
                            // 重新載入該場景
                            SceneFade.Instance.FadeAndLoadScene(currentScene);
                        }
                    }

                    break;
                
                case "3D3":
                    if (CubeMap.Checkanswer(CubeMap.down))
                    {
                        CubeMap.Win();
                    }
                    else
                    {
                        CubeMap.stepC--;
                        stepT.text = CubeMap.stepC.ToString();

                        if(CubeMap.stepC == 0)
                        {
                            // 取得目前場景名稱
                            string currentScene = SceneManager.GetActiveScene().name;
                            // 重新載入該場景
                            SceneFade.Instance.FadeAndLoadScene(currentScene);
                        }
                    }

                    break;

                case "3D4":
                    if (CubeMap.Checkanswer(CubeMap.front) && CubeMap.Checkanswer(CubeMap.left) && CubeMap.Checkanswer(CubeMap.right) && CubeMap.Checkanswer(CubeMap.back))
                    {
                        CubeMap.Win();
                    }
                    else
                    {
                        CubeMap.stepC--;
                        stepT.text = CubeMap.stepC.ToString();

                        if(CubeMap.stepC == 0)
                        {
                            // 取得目前場景名稱
                            string currentScene = SceneManager.GetActiveScene().name;
                            // 重新載入該場景
                            SceneFade.Instance.FadeAndLoadScene(currentScene);
                        }
                    }

                    break;

                case "3D5":
                    if (CubeMap.Checkanswer(CubeMap.up))
                    {
                        CubeMap.Win();
                    }
                    else
                    {
                        CubeMap.stepC--;
                        stepT.text = CubeMap.stepC.ToString();

                        if(CubeMap.stepC == 0)
                        {
                            // 取得目前場景名稱
                            string currentScene = SceneManager.GetActiveScene().name;
                            // 重新載入該場景
                            SceneFade.Instance.FadeAndLoadScene(currentScene);
                        }
                    }

                    break;

                case "3D6":
                    if (CubeMap.Checkanswer(CubeMap.up))
                    {
                        CubeMap.Win();
                    }
                    else
                    {
                        CubeMap.stepC--;
                        stepT.text = CubeMap.stepC.ToString();

                        if(CubeMap.stepC == 0)
                        {
                            // 取得目前場景名稱
                            string currentScene = SceneManager.GetActiveScene().name;
                            // 重新載入該場景
                            SceneFade.Instance.FadeAndLoadScene(currentScene);
                        }
                    }

                    break;

                case "3D7":
                    if (CubeMap.Checkanswer(CubeMap.up))
                    {
                        CubeMap.Win();
                    }
                    else
                    {
                        CubeMap.stepC--;
                        stepT.text = CubeMap.stepC.ToString();

                        if(CubeMap.stepC == 0)
                        {
                            // 取得目前場景名稱
                            string currentScene = SceneManager.GetActiveScene().name;
                            // 重新載入該場景
                            SceneFade.Instance.FadeAndLoadScene(currentScene);
                        }
                    }

                    break;

                case "3D8":
                    if (CubeMap.Checkanswer(CubeMap.up))
                    {
                        CubeMap.Win();
                    }
                    else
                    {
                        CubeMap.stepC--;
                        stepT.text = CubeMap.stepC.ToString();

                        if(CubeMap.stepC == 0)
                        {
                            // 取得目前場景名稱
                            string currentScene = SceneManager.GetActiveScene().name;
                            // 重新載入該場景
                            SceneFade.Instance.FadeAndLoadScene(currentScene);
                        }
                    }

                    break;
            }
        }

        CubeMap.checkB = false;
    }

    /*
    private void PrintFace(string faceName, List<GameObject> face)
    {
        string result = faceName + ": ";
        for (int i = 0; i < face.Count; i++)
        {
            result += face[i].name + " ";
        }
        Debug.Log(result);
    }
    */

    public List<GameObject> Readface(List<GameObject> Raystarts, Transform rayTransform)
    {
        List<GameObject> facesHit = new List<GameObject>();

        foreach (GameObject Raystart in Raystarts)
        {
            Vector3 ray = Raystart.transform.position;
            RaycastHit hit;

            //Dose the ray intersect any objects in the layermask
            if (Physics.Raycast(ray, rayTransform.forward, out hit, Mathf.Infinity, layerMask))
            {
                Debug.DrawRay(ray, rayTransform.forward * hit.distance, Color.yellow);
                facesHit.Add(hit.collider.gameObject);
                //Debug.Log(hit.collider.gameObject.name);
            }
            else
            {
                Debug.DrawRay(ray, rayTransform.forward * 1000, Color.green);
            }
        }

        return facesHit;
    }

    List<GameObject> Buildrays(Transform rayTransform, Vector3 direction)
    {
        // the ray count is used to name the rays so we can be sure they are in the right order.
        int rayCount = 0;
        List<GameObject> rays = new List<GameObject>();
        // this creates 9 rays in the shape of the side of the cube with
        // Ray 0 at the top left and Ray 8 at the bottom right
        // |0|1|2|
        // |3|4|5|
        // |6|7|8|

        for (int y = 1; y > -2; y--)
        {
            for (int x = -1; x < 2; x++)
            {
                Vector3 startPos = new Vector3(rayTransform.localPosition.x + x, rayTransform.localPosition.y + y, rayTransform.localPosition.z);
                GameObject rayStart = Instantiate(emptyGo, startPos, Quaternion.identity, rayTransform);
                rayStart.name = rayCount.ToString();
                rays.Add(rayStart);
                rayCount++;

            }
        }

        rayTransform.localRotation = Quaternion.Euler(direction);
        return rays;
    }

    void Setraytransforms()
    {
        //populate the ray lists with raycasts eminating from the transform , angled towards the cube
        upRays = Buildrays(tUp, new Vector3(90, 90, 0));
        downRays = Buildrays(tDown, new Vector3(270, 90, 0));
        leftRays = Buildrays(tLeft, new Vector3(0, 180, 0));
        rightRays = Buildrays(tRight, new Vector3(0, 0, 0));
        frontRays = Buildrays(tFront, new Vector3(0, 90, 0));
        backRays = Buildrays(tBack, new Vector3(0, 270, 0));
    }
}
