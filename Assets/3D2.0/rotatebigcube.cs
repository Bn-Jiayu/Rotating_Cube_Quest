using UnityEngine;

public class rotatebigcube : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Vector2 firstpressPos;
    Vector2 secondpressPos;
    Vector2 currentSwipe;

    Vector3 previousmousePos;
    Vector3 mouseSwipe;

    public GameObject target;
    public AudioSource audioSource;

    float speed = 200f;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Swipe();
        Drag();
    }

    void Swipe()
    {
        if (Input.GetMouseButtonDown(1))
        {
            //get the 2D position of the first mouse click
            firstpressPos = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
            //Debug.Log(firstpressPos);
        }

        if (Input.GetMouseButtonUp(1))
        {
            //get the 2D position of the second mouse click
            secondpressPos = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
            //create a vector from the first and second click positions
            currentSwipe = new Vector2(secondpressPos.x - firstpressPos.x, secondpressPos.y - firstpressPos.y);
            //normalize the 2D vector
            currentSwipe.Normalize();

            if (Leftswipe(currentSwipe))
            {
                target.transform.Rotate(0, 90, 0, Space.World);
            }
            else if (Rightswipe(currentSwipe))
            {
                target.transform.Rotate(0, -90, 0, Space.World);
            }
            else if (Upleftswipe(currentSwipe))
            {
                target.transform.Rotate(90, 0, 0, Space.World);
            }
            else if (Uprightswipe(currentSwipe))
            {
                target.transform.Rotate(0, 0, -90, Space.World);
            }
            else if (Downleftswipe(currentSwipe))
            {
                target.transform.Rotate(0, 0, 90, Space.World);
            }
            else if (Downrightswipe(currentSwipe))
            {
                target.transform.Rotate(-90, 0, 0, Space.World);
            }

            //audioSource.Play();
            //Debug.Log("Play");
        }
    }

    bool Leftswipe(Vector2 Pos)
    {
        return currentSwipe.x < 0 && currentSwipe.y > -0.5f && currentSwipe.y < 0.5f;
    }

    bool Rightswipe(Vector2 Pos)
    {
        return currentSwipe.x > 0 && currentSwipe.y > -0.5f && currentSwipe.y < 0.5f;
    }

    bool Upleftswipe(Vector2 Pos)
    {
        return currentSwipe.y > 0 && currentSwipe.x < 0f;
    }

    bool Uprightswipe(Vector2 Pos)
    {
        return currentSwipe.y > 0 && currentSwipe.x > 0f;
    }

    bool Downleftswipe(Vector2 Pos)
    {
        return currentSwipe.y < 0 && currentSwipe.x < 0f;
    }

    bool Downrightswipe(Vector2 Pos)
    {
        return currentSwipe.y < 0 && currentSwipe.x > 0f;
    }

    void Drag()
    {
        if (Input.GetMouseButton(1))
        {
            // While the mouse is held down the cube can be moved around its central axis to provide visual feedback
            mouseSwipe = Input.mousePosition - previousmousePos;
            mouseSwipe *= 0.1f; // redution of rotation speed
            transform.rotation = Quaternion.Euler(mouseSwipe.y, - mouseSwipe.x, 0) * transform.rotation;
        }
        else
        {
            //automatically move to the target position
            if (transform.rotation != target.transform.rotation)
            {
                var step = speed * Time.deltaTime;
                transform.rotation = Quaternion.RotateTowards(transform.rotation, target.transform.rotation, step);
            }
        }
        previousmousePos = Input.mousePosition;
    }

}
