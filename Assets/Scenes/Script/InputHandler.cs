using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour

{
    //Ref
    [SerializeField]
    private MAPCREATOR mapCreator;
    //Input Actions
    private InputAction F_Key;
    private InputAction R_Key;
    void Start()
    {
        F_Key = InputSystem.actions.FindAction("F");
        R_Key = InputSystem.actions.FindAction("R");
    }
    void Update()
    {
        if (F_Key.WasPressedThisFrame())
        {
            mapCreator.CreateDungeon();
        }
        if (R_Key.WasPressedThisFrame())
        {
            mapCreator.ClearDungeon();
        }
    }
}
