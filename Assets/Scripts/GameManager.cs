using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject mesh;
    public TMP_Text titleText;
    public TMP_Dropdown biomeDropdown;
    public Toggle makeStuffToggle;
    public TMP_InputField seedInput;
    public Button generateButton;
    public Button balloonButton;
    public TMP_Text balloonText;
    public TMP_Text POIText;
    public MapGenerator mapGenerator;
    public enum GameState { Menu, Viewing, Balloon }
    public GameState currentState = GameState.Menu;
    public float topLeftX;
    public float topLeftZ;
    int currentPOI = 0;
    float speed = 5f;
    Transform cam;
    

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
                balloonButton.gameObject.SetActive(true);
                POIText.gameObject.SetActive(false);
                break;

            case GameState.Viewing:
                titleText.gameObject.SetActive(false);
                biomeDropdown.gameObject.SetActive(false);
                makeStuffToggle.gameObject.SetActive(false);
                seedInput.gameObject.SetActive(false);
                generateButton.gameObject.SetActive(false);
                balloonButton.gameObject.SetActive(false);
                POIText.gameObject.SetActive(false);
                break;

            case GameState.Balloon:
                titleText.gameObject.SetActive(false);
                biomeDropdown.gameObject.SetActive(false);
                makeStuffToggle.gameObject.SetActive(false);
                seedInput.gameObject.SetActive(false);
                generateButton.gameObject.SetActive(false);
                balloonButton.gameObject.SetActive(true);
                POIText.gameObject.SetActive(true);
                break;
        }

    }

    public int currentBiomeIndex
    {
        get { return biomeDropdown.value; }
    }

    public string currentBiomeName
    {
        get { return biomeDropdown.options[biomeDropdown.value].text; }
    }


    void Start()
    {
        cam = Camera.main.transform;
        topLeftX = (mapGenerator.mapWidth - 1) / -2f;
        topLeftZ = (mapGenerator.mapHeight - 1) / 2f;
        SetGameState(GameState.Menu);
        cam.position = new Vector3(0f, 50f, -75f); //Camera is moved to hte starting position
        cam.LookAt(mesh.transform); //Camera's angle is changed to face Mesh
    }

    void Update()
    {
        Vector3 moveAmt = Vector3.zero;
        if (currentState == GameState.Menu)
        {
            moveAmt.x = -30f * Time.deltaTime; //The camera continually moves left while in the menu
            cam.Translate(moveAmt, Space.Self); //The camera moves along its own axes.
            cam.LookAt(mesh.transform); //Camera angle adjusts again so it still faces Mesh.
        } else if (currentState == GameState.Viewing)
        {
            if (Input.GetKey(KeyCode.LeftArrow))
                moveAmt.x = -60f * Time.deltaTime; //The camera moves left when the left arrow key is pressed.
            else if (Input.GetKey(KeyCode.RightArrow))
                moveAmt.x = 60f * Time.deltaTime; //Same as above, but with the right arrow key.
            if (Input.GetKey(KeyCode.UpArrow))
                moveAmt.y = 60f * Time.deltaTime; //Same as above, but with the up arrow key.
            else if (Input.GetKey(KeyCode.DownArrow))
                moveAmt.y = -60f * Time.deltaTime; //Same as above, but with the left arrow key.
            cam.Translate(moveAmt, Space.Self); //The camera moves along its own axes.
            cam.LookAt(mesh.transform); //Camera angle adjusts again so it still faces Mesh.
        } else if (currentState == GameState.Balloon)
        {
            balloonTrip();
            cam.position =
                new Vector3(cam.position.x,
                20 + Mathf.Sin(Time.time),
                cam.position.z);

            if (Input.GetKey(KeyCode.UpArrow))
                cam.Rotate(Vector3.left * 60f * Time.deltaTime, Space.Self); //The camera rotates.
            else if (Input.GetKey(KeyCode.DownArrow))
                cam.Rotate(Vector3.right * 60f * Time.deltaTime, Space.Self); //The camera rotates.
            if (Input.GetKey(KeyCode.RightArrow))
                cam.Rotate(Vector3.up * 60f * Time.deltaTime, Space.World); //The camera rotates.
            else if (Input.GetKey(KeyCode.LeftArrow))
                cam.Rotate(Vector3.down * 60f * Time.deltaTime, Space.World); //The camera rotates.
        }

        if (Input.GetKeyDown(KeyCode.Space)) //Change gameState.
        {
            if (currentState == GameState.Menu)
            {
                SetGameState(GameState.Viewing);
            }
            else if (currentState == GameState.Viewing)
            {
                SetGameState(GameState.Menu);
                cam.position = new Vector3(0f, 50f, -75f); //Camera is moved to hte starting position
                cam.LookAt(mesh.transform); //Camera's angle is changed to face Mesh
            }
        }
    }

    public void BalloonButtonClicked()
    {
        if (currentState == GameState.Menu)
        {
            currentPOI = 0;
            cam.position = new Vector3(0f, 10f, 0f);
            SetGameState(GameState.Balloon);
            balloonText.text = "Menu";
        }
        else if (currentState == GameState.Balloon)
        {
            SetGameState(GameState.Menu);
            cam.position = new Vector3(0f, 50f, -75f); //Camera is moved to hte starting position
            cam.LookAt(mesh.transform); //Camera's angle is changed to face Mesh
            balloonText.text = "Balloon";
        }
    }

    void balloonTrip()
    {
        mapGenerator.pointsOfInterest = GetPath(mapGenerator.pointsOfInterest);
        POIText.text = "Now Approaching: " + mapGenerator.pointsOfInterest[currentPOI].name.ToString();
        if (currentPOI >= mapGenerator.pointsOfInterest.Count)
        {
            return;
        }
        
        Vector2 poi = mapGenerator.pointsOfInterest[currentPOI].coords;
        Vector3 target = new Vector3(topLeftX + poi.x, cam.position.y, topLeftZ - poi.y);

        cam.position = Vector3.MoveTowards(
            cam.position,
            target,
            speed * Time.deltaTime
            );

        if (Vector3.Distance(cam.position, target) < 0.1f)
        {
            UnityEngine.Debug.Log("Reached POI: " + mapGenerator.pointsOfInterest[currentPOI].name);
            currentPOI++;
        }
    }

    List<pointOfInterest> GetPath(List<pointOfInterest> points)
    {
        List<pointOfInterest> path = new List<pointOfInterest>();
        List<pointOfInterest> remaining = new List<pointOfInterest>(points);

        pointOfInterest current = remaining[0];
        path.Add(current);
        remaining.RemoveAt(0);

        while (remaining.Count > 0)
        {
            float bestDist = float.MaxValue;
            int bestIndex = 0;

            for (int i = 0; i < remaining.Count; i++)
            {
                float dist = Vector2Int.Distance(current.coords, remaining[i].coords);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    bestIndex = i;
                }
            }

            current = remaining[bestIndex];
            path.Add(current);
            remaining.RemoveAt(bestIndex);
        }
        return path;
    }
}