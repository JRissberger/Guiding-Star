using System.Runtime.InteropServices.WindowsRuntime;
using Unity.Behavior;
using UnityEngine;
using System.Collections.Generic;

public class StarManager : MonoBehaviour
{
    private StarState starCurrentState;
    private BehaviorGraphAgent behaviorGraph;

    private bool isFearless = false;
    public bool IsFearless { get { return isFearless; } set { isFearless = value; } }

    private RespawnManager respawnManager;

    [Tooltip("The UI element on Star that displays their state")]
    [SerializeField] private GameObject stateDisplayUI;

    [Tooltip("The individual elements for Star's states")]
    [SerializeField] private GameObject scaredDisplay;
    [SerializeField] private GameObject curiousDisplay;
    [SerializeField] private GameObject startleDisplay;

    [Tooltip("Camera, reference used for rotating state display")]
    [SerializeField] private Camera camera;

    //A list of the gameobjects, used to loop through when toggling
    private List<GameObject> displays;

    //Using a dictionary to associate enum states and displays with each other
    private Dictionary<StarState, GameObject> stateDisplays;

    private void Start()
    {
        displays = new List<GameObject> { scaredDisplay, curiousDisplay, startleDisplay };

        stateDisplays = new Dictionary<StarState, GameObject>
        {
            {StarState.Scared, scaredDisplay },
            {StarState.Curious, curiousDisplay },
            {StarState.Startled, startleDisplay }
        };

        behaviorGraph = GetComponent<BehaviorGraphAgent>();

        if (!behaviorGraph)
        {
            Debug.LogWarning("Behavior graph was not found!");
        }

        respawnManager = GameObject.Find("LevelManager").GetComponent<RespawnManager>();

        DisableDisplays();
    }

    private void LateUpdate()
    {
        RotateStateDisplay();
    }

    /// <summary>
    /// Toggles an override to temporarily fully disable the behavior tree
    /// </summary>
    public void ToggleBehavior()
    {
        behaviorGraph.enabled = !behaviorGraph.enabled;
    }

    /// <summary>
    /// Rotates the state display UI to match the camera
    /// </summary>
    public void RotateStateDisplay()
    {
        if (camera)
        {
            stateDisplayUI.transform.forward = camera.transform.forward;
        }
    }

    /// <summary>
    /// Updates Star's current state and corresponding display
    /// </summary>
    /// <param name="newState">The state Star is now in</param>
    public void UpdateStar(StarState newState)
    {
        starCurrentState = newState;

        //Check Star's current state
        Debug.Log("Star is now " + starCurrentState);

        DisableDisplays();
        
        //Enable current state display if applicable
        if (stateDisplays.ContainsKey(starCurrentState))
        {
            Debug.Log(stateDisplays[starCurrentState]);
            stateDisplays[starCurrentState].SetActive(true);
        }

    }

    /// <summary>
    /// Disables all state displays
    /// </summary>
    private void DisableDisplays()
    {
        foreach (GameObject display in displays)
        {
            display.SetActive(false);
        }
    }

    /// <summary>
    /// Triggers a respawn if Star's hit by an object thrown by the player
    /// </summary>
    public void StarHit()
    {
        respawnManager.Respawn();
    }
}

//States for Star--will likely update if we need more precise ones
public enum StarState
{
    Scared,
    Curious,
    Startled,
    Wander
}
