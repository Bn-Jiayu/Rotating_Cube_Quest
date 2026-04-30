using System.Collections.Generic;
//using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class CubeMap : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    CubeState CubeState;
    ReadCube readCube;
    SceneFade sceneFade;

    public Transform up;
    public Transform down;
    public Transform left;
    public Transform right;
    public Transform front;
    public Transform back;

    public Sprite Face_0_0;
    public Sprite Face_1_0;
    public Sprite Face_2_0;
    public Sprite Face_3_0;
    public Sprite Face_4_0;
    public Sprite Face_5_0;

    //bool[] bluedB = new bool[9]; 

    public bool checkB = false;

    public string levelName;
    public int stepC = 0;

    void Start()
    {
        readCube = FindFirstObjectByType<ReadCube>();

        ApplyLevelConfig();
        switch (levelName)
        {
            case "3D2Scene":
                stepC = 30;
                readCube.stepT.text = stepC.ToString();
                break;
            case "3D3":
                stepC = 30;
                readCube.stepT.text = stepC.ToString();
                break;
            case "3D4":
                stepC = 50;
                readCube.stepT.text = stepC.ToString();
                break;
            case "3D5":
                stepC = 20;
                readCube.stepT.text = stepC.ToString();
                break;
            case "3D6":
                stepC = 20;
                readCube.stepT.text = stepC.ToString();
                break;
            case "3D7":
                stepC = 30;
                readCube.stepT.text = stepC.ToString();
                break;
            case "3D8":
                stepC = 60;
                readCube.stepT.text = stepC.ToString();
                break;
        }
    }

    void ApplyLevelConfig()
    {
        levelName = SceneManager.GetActiveScene().name;
        Debug.Log(levelName);
    }

    // Update is called once per frame
    void Update()
    {
        // 偵測是否按下 R 鍵
        if (Input.GetKeyDown(KeyCode.R))
        {
            // 取得目前場景名稱
            string currentScene = SceneManager.GetActiveScene().name;
            // 重新載入該場景
            SceneFade.Instance.FadeAndLoadScene(currentScene);
        }
    }

    public void Set()
    {
        CubeState = FindFirstObjectByType<CubeState>();

        Updatemap(CubeState.front, front);
        Updatemap(CubeState.back, back);
        Updatemap(CubeState.left, left);
        Updatemap(CubeState.right, right);
        Updatemap(CubeState.up, up);
        Updatemap(CubeState.down, down);
    }

    public bool Checkanswer(Transform side)
    {
        bool blueB = true;
        
        switch (levelName)
        {
            case "3D2Scene":
                string[] targetNames = { "1", "3", "4", "5", "7" }; // 需要檢查的目標名稱

                foreach (string target in targetNames)
                {
                    Transform map = side.Find(target); // 在 side 下找到對應名字的子物件
                    if (map.GetComponent<Image>().sprite)
                    {
                        blueB = false;
                        return blueB;
                    }
                }

                return blueB;

            case "3D3":
                string[] targetNames3 = { "0", "2", "6", "8"};

                foreach (string target in targetNames3)
                {
                    Transform map = side.Find(target);
                    if (map.GetComponent<Image>().sprite)
                    {
                        blueB = false;
                        return blueB;
                    }
                }

                return blueB;

            case "3D4":
                string[] targetNames4 = {"3", "5"};

                foreach (string target in targetNames4)
                {
                    Transform map = side.Find(target);
                    if (map.GetComponent<Image>().sprite)
                    {
                        blueB = false;
                        return blueB;
                    }
                }

                return blueB;

            case "3D5":
                string[] targetNames5 = { "1", "3", "5", "7" };

                foreach (string target in targetNames5)
                {
                    Transform map = side.Find(target);
                    if (map.GetComponent<Image>().sprite)
                    {
                        blueB = false;
                        return blueB;
                    }
                }

                return blueB;

            case "3D6":
                string[] targetNames6 = { "0", "2", "6", "8" };

                foreach (string target in targetNames6)
                {
                    Transform map = side.Find(target);
                    if (map.GetComponent<Image>().sprite)
                    {
                        blueB = false;
                        return blueB;
                    }
                }

                return blueB;

            case "3D7":
                string[] targetNames7 = { "1", "3", "4", "5", "7" };

                foreach (string target in targetNames7)
                {
                    Transform map = side.Find(target);
                    if (map.GetComponent<Image>().sprite)
                    {
                        blueB = false;
                        return blueB;
                    }
                }

                return blueB;

            case "3D8":
                string[] targetNames8 = { "0", "1", "2", "3", "4", "5", "6", "7", "8"};

                foreach (string target in targetNames8)
                {
                    Transform map = side.Find(target);
                    if (map.GetComponent<Image>().sprite)
                    {
                        blueB = false;
                        return blueB;
                    }
                }

                return blueB;
        }

        return false; // ⭐ 重要：避免 CS0161
        /*
        if (blueB)
        {
            Debug.Log("Vectory!");
            SceneManager.LoadScene("DB1");
        }
        else
        {
            //Debug.Log("Not yet!");
        }
        */
    }

    public void Win()
    {
        Debug.Log("Vectory!");
        switch (levelName)
        {
            case "3D2Scene":
                SceneFade.Instance.FadeAndLoadScene("DB1");
                break;
            case "3D3":
                SceneFade.Instance.FadeAndLoadScene("DB2");
                break;
            case "3D4":
                SceneFade.Instance.FadeAndLoadScene("DB3");
                break;
            case "3D5":
                SceneFade.Instance.FadeAndLoadScene("DB4");
                break;
            case "3D6":
                SceneFade.Instance.FadeAndLoadScene("DB5");
                break;
            case "3D7":
                SceneFade.Instance.FadeAndLoadScene("DB6");
                break;
            case "3D8":
                SceneFade.Instance.FadeAndLoadScene("DB7");
                break;
        }

        //SceneManager.LoadScene("DB1");
    }
    

    void Updatemap(List<GameObject> face, Transform side) // have to change
    {
        int i = 0;
        switch (levelName)
        {
            case "3D2Scene":
                i = 0;
                foreach (Transform map in side)
                {
                    if (i >= face.Count)
                        break; // 避免 face 不足

                    if (face[i].name[0] == 'D')
                    {
                        if (map.name == "1")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "3")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "4")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "5")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "7")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else
                        {
                            map.GetComponent<Image>().sprite = Face_0_0;
                            map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                        }  
                    }

                    if (face[i].name[0] == 'B')
                    {
                        //map.GetComponent<Image>().color = Color.red;
                        map.GetComponent<Image>().sprite = Face_1_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'U')
                    {
                        //map.GetComponent<Image>().color = Color.yellow;
                        map.GetComponent<Image>().sprite = Face_2_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'F')
                    {
                        //map.GetComponent<Image>().color = Color.white;
                        map.GetComponent<Image>().sprite = Face_3_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'L')
                    {
                        //map.GetComponent<Image>().color = Color.green;
                        map.GetComponent<Image>().sprite = Face_4_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'R')
                    {
                        //map.GetComponent<Image>().color = Color.blue;
                        map.GetComponent<Image>().sprite = Face_5_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    i++;
                }

                break;

            case "3D3":
                i = 0;
                foreach (Transform map in side)
                {
                    if (i >= face.Count)
                        break; // 避免 face 不足

                    if (face[i].name[0] == 'D')
                    {
                        if (map.name == "0")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "2")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "6")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "8")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else
                        {
                            map.GetComponent<Image>().sprite = Face_0_0;
                            map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                        }  
                    }

                    if (face[i].name[0] == 'B')
                    {
                        //map.GetComponent<Image>().color = Color.red;
                        map.GetComponent<Image>().sprite = Face_1_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'U')
                    {
                        //map.GetComponent<Image>().color = Color.yellow;
                        map.GetComponent<Image>().sprite = Face_2_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'F')
                    {
                        //map.GetComponent<Image>().color = Color.white;
                        map.GetComponent<Image>().sprite = Face_3_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'L')
                    {
                        //map.GetComponent<Image>().color = Color.green;
                        map.GetComponent<Image>().sprite = Face_4_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'R')
                    {
                        //map.GetComponent<Image>().color = Color.blue;
                        map.GetComponent<Image>().sprite = Face_5_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    i++;
                }

                break;

            case "3D4":
                i = 0;
                foreach (Transform map in side)
                {
                    if (i >= face.Count)
                        break; // 避免 face 不足

                    if (face[i].name[0] == 'B' || face[i].name[0] == 'F' || face[i].name[0] == 'L' || face[i].name[0] == 'R')
                    {
                        if (map.name == "3")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "5")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else
                        {
                            map.GetComponent<Image>().sprite = Face_3_0;
                            map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                        } 
                    }
                    
                    if (face[i].name[0] == 'U')
                    {
                        //map.GetComponent<Image>().color = Color.yellow;
                        map.GetComponent<Image>().sprite = Face_2_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }
                    
                    if(face[i].name[0] == 'D')
                    {
                        //map.GetComponent<Image>().color = Color.white;
                        map.GetComponent<Image>().sprite = Face_0_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    i++;
                }

                break;

                case "3D5":
                i = 0;
                foreach (Transform map in side)
                {
                    if (i >= face.Count)
                        break; // 避免 face 不足

                    if (face[i].name[0] == 'U')
                    {
                        if (map.name == "1")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "3")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "5")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "7")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else
                        {
                            map.GetComponent<Image>().sprite = Face_2_0;
                            map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                        }  
                    }

                    if (face[i].name[0] == 'B')
                    {
                        //map.GetComponent<Image>().color = Color.red;
                        map.GetComponent<Image>().sprite = Face_1_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'D')
                    {
                        //map.GetComponent<Image>().color = Color.yellow;
                        map.GetComponent<Image>().sprite = Face_0_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'F')
                    {
                        //map.GetComponent<Image>().color = Color.white;
                        map.GetComponent<Image>().sprite = Face_3_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'L')
                    {
                        //map.GetComponent<Image>().color = Color.green;
                        map.GetComponent<Image>().sprite = Face_4_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'R')
                    {
                        //map.GetComponent<Image>().color = Color.blue;
                        map.GetComponent<Image>().sprite = Face_5_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    i++;
                }

                break;

                case "3D6":
                i = 0;
                foreach (Transform map in side)
                {
                    if (i >= face.Count)
                        break; // 避免 face 不足

                    if (face[i].name[0] == 'U')
                    {
                        if (map.name == "0")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "2")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "6")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "8")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else
                        {
                            map.GetComponent<Image>().sprite = Face_2_0;
                            map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                        }  
                    }

                    if (face[i].name[0] == 'B')
                    {
                        //map.GetComponent<Image>().color = Color.red;
                        map.GetComponent<Image>().sprite = Face_1_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'D')
                    {
                        //map.GetComponent<Image>().color = Color.yellow;
                        map.GetComponent<Image>().sprite = Face_0_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'F')
                    {
                        //map.GetComponent<Image>().color = Color.white;
                        map.GetComponent<Image>().sprite = Face_3_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'L')
                    {
                        //map.GetComponent<Image>().color = Color.green;
                        map.GetComponent<Image>().sprite = Face_4_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'R')
                    {
                        //map.GetComponent<Image>().color = Color.blue;
                        map.GetComponent<Image>().sprite = Face_5_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    i++;
                }

                break;

                case "3D7":
                i = 0;
                foreach (Transform map in side)
                {
                    if (i >= face.Count)
                        break; // 避免 face 不足

                    if (face[i].name[0] == 'U')
                    {
                        if (map.name == "1")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "3")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "4")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "5")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "7")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else
                        {
                            map.GetComponent<Image>().sprite = Face_2_0;
                            map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                        }  
                    }

                    if (face[i].name[0] == 'B')
                    {
                        //map.GetComponent<Image>().color = Color.red;
                        map.GetComponent<Image>().sprite = Face_1_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'D')
                    {
                        //map.GetComponent<Image>().color = Color.yellow;
                        map.GetComponent<Image>().sprite = Face_0_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'F')
                    {
                        //map.GetComponent<Image>().color = Color.white;
                        map.GetComponent<Image>().sprite = Face_3_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'L')
                    {
                        //map.GetComponent<Image>().color = Color.green;
                        map.GetComponent<Image>().sprite = Face_4_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'R')
                    {
                        //map.GetComponent<Image>().color = Color.blue;
                        map.GetComponent<Image>().sprite = Face_5_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    i++;
                }

                break;

                case "3D8":
                i = 0;
                foreach (Transform map in side)
                {
                    if (i >= face.Count)
                        break; // 避免 face 不足

                    if (face[i].name[0] == 'U')
                    {
                        map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                        map.GetComponent<Image>().sprite = null;
                    }

                    if (face[i].name[0] == 'B')
                    {
                        //map.GetComponent<Image>().color = Color.red;
                        map.GetComponent<Image>().sprite = Face_1_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'D')
                    {
                        //map.GetComponent<Image>().color = Color.yellow;
                        map.GetComponent<Image>().sprite = Face_0_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'F')
                    {
                        //map.GetComponent<Image>().color = Color.white;
                        map.GetComponent<Image>().sprite = Face_3_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'L')
                    {
                        //map.GetComponent<Image>().color = Color.green;
                        map.GetComponent<Image>().sprite = Face_4_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'R')
                    {
                        //map.GetComponent<Image>().color = Color.blue;
                        map.GetComponent<Image>().sprite = Face_5_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    i++;
                }

                break;

                case "Bingo":
                i = 0;
                foreach (Transform map in side)
                {
                    if (i >= face.Count)
                        break; // 避免 face 不足

                    if (face[i].name[0] == 'D')
                    {
                        if (map.name == "1")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "3")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "4")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "5")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else if (map.name == "7")
                        {
                            map.GetComponent<Image>().color = new Color(0.255f, 0.412f, 0.882f, 1f);
                            map.GetComponent<Image>().sprite = null;
                        }
                        else
                        {
                            map.GetComponent<Image>().sprite = Face_0_0;
                            map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                        }  
                    }

                    if (face[i].name[0] == 'B')
                    {
                        //map.GetComponent<Image>().color = Color.red;
                        map.GetComponent<Image>().sprite = Face_1_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'U')
                    {
                        //map.GetComponent<Image>().color = Color.yellow;
                        map.GetComponent<Image>().sprite = Face_2_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'F')
                    {
                        //map.GetComponent<Image>().color = Color.white;
                        map.GetComponent<Image>().sprite = Face_3_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'L')
                    {
                        //map.GetComponent<Image>().color = Color.green;
                        map.GetComponent<Image>().sprite = Face_4_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    if (face[i].name[0] == 'R')
                    {
                        //map.GetComponent<Image>().color = Color.blue;
                        map.GetComponent<Image>().sprite = Face_5_0;
                        map.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    }

                    i++;
                }

                break;
        }
    }
}
