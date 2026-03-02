using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.ComponentModel.Design;

public class GameManager : MonoBehaviour
{
    public GameObject mesh;
    public TMP_Text titleText;
    public TMP_Dropdown biomeDropdown;
    public Toggle makeStuffToggle;
    public TMP_InputField seedInput;
    public Button generateButton;
    public enum GameState { Menu, Viewing }
    public GameState currentState = GameState.Menu;

    public void SetGameState(GameState newState)
    { 
        currentState = newState;

        switch (currentState) //Determining what UI elements will be displayed depending on GameState.
        { 
            case GameState.Menu:
                titleText.gameObject.SetActive(true);
                biomeDropdown.gameObject.SetActive(true);
                makeStuffToggle.gameObject.SetActive(true);
                seedInput.gameObject.SetActive(true);
                generateButton.gameObject.SetActive(true);
                break;

            case GameState.Viewing:
                titleText.gameObject.SetActive(false);
                biomeDropdown.gameObject.SetActive(false);
                makeStuffToggle.gameObject.SetActive(false);
                seedInput.gameObject.SetActive(false);
                generateButton.gameObject.SetActive(false);
                break;
        }

    }
    
    public int currentBiomeIndex {
        get { return biomeDropdown.value; }
    }
    
    public string currentBiomeName { 
        get { return biomeDropdown.options[biomeDropdown.value].text; }
    }
    

    void Start()
    {
        SetGameState(GameState.Menu);
        Camera.main.transform.position = new Vector3(0f, 50f, -75f); //Camera is moved to hte starting position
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

        if (Input.GetKeyDown(KeyCode.Space)) //Change to view mode.
        {
            if (currentState == GameState.Menu)
            {
                SetGameState(GameState.Viewing);
            }
            else if (currentState == GameState.Viewing)
            {
                SetGameState(GameState.Menu);
            }
        }
    }
}
