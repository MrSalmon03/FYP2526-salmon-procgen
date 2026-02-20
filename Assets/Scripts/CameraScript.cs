using UnityEngine;
using TMPro;

public class CameraScript : MonoBehaviour
{
    public GameObject mesh;
    public TMP_Text titleText;
    public TMP_Dropdown resolutionDropdown;

    void Start()
    {
        Camera.main.transform.position = new Vector3(0f, 0f, -75f); //Camera is moved to hte starting position
        Camera.main.transform.LookAt(mesh.transform); //Camera's angle is changed to face Mesh
    }

    void Update()
    {
        Vector3 moveAmt = Vector3.zero;
        if (Input.GetKey(KeyCode.LeftArrow))
            moveAmt.x = -60f * Time.deltaTime; //The camera moves left when the left arrow key is pressed.
        else if (Input.GetKey(KeyCode.RightArrow))
            moveAmt.x = 60f * Time.deltaTime; //Same as above, but with the right arrow key.
        if (Input.GetKey(KeyCode.UpArrow))
            moveAmt.y = 60f * Time.deltaTime; //Same as above, but with the up arrow key.
        else if (Input.GetKey(KeyCode.DownArrow))
            moveAmt.y = -60f * Time.deltaTime; //Same as above, but with the left arrow key.
        Camera.main.transform.Translate(moveAmt, Space.Self); //The camera moves along its own axes.
        Camera.main.transform.LookAt(mesh.transform); //Camera angle adjusts again so it still faces Mesh.
    }
}
