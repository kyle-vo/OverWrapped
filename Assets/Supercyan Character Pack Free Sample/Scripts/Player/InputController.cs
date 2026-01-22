using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem;
using System;
using UnityEngine.InputSystem.XR;

public class InputController : MonoBehaviour
{
    public enum playerActions { pickup, drop, throwToy, work, jump, dash };
    public enum input { keyboard0, keyboard1, controller };       // Removed keyboard2 from enum

    // This function takes an input method and returns the proper mappings
    public static Dictionary<playerActions, InputAction> getInputMap(input input, int controllerId = 0)
    {
        if (input == input.controller)
        {
            return getControllerMap(controllerId);
        }
        else if (input == input.keyboard0)
        {
            return getKeyboard0Map();
        }
        else if (input == input.keyboard1)
        {
            return getKeyboard1Map();
        }
        return null;
    }

    // Returns the proper horizontal tag for input axis
    public static string getHorizontalTag(input input, int controllerNum = 0)
    {
        if (input == input.controller)
        {
            return "JoyHorizontal" + controllerNum;
        }
        else if (input == input.keyboard0)
        {
            return "Horizontal";
        }
        else if (input == input.keyboard1)
        {
            return "Horizontal1";
        }
        return "Horizontal"; // Default fallback
    }

    // Returns the proper vertical tag for input axis
    public static string getVerticalTag(input input, int controllerNum = 0)
    {
        if (input == input.controller)
        {
            return "JoyVertical" + controllerNum;
        }
        else if (input == input.keyboard0)
        {
            return "Vertical";
        }
        else if (input == input.keyboard1)
        {
            return "Vertical1";
        }
        return "Vertical"; // Default fallback
    }

    private static string getControllerType(int controllerIndex) {
        String joyName = Input.GetJoystickNames()[controllerIndex];
        if (string.IsNullOrEmpty(joyName)) return null;
        if (joyName == "Wireless Controller" || joyName == "DualSense Wireless Controller") return "PlayStation";
        else return "Xbox";
    }

    // Returns mappings for controller
    private static Dictionary<playerActions, InputAction> getControllerMap(int controllerId)
    {
        Dictionary<playerActions, InputAction> controllerMap;
        string controllerType = getControllerType(controllerId);
        if (string.IsNullOrEmpty(controllerType)) return null;
        else if(controllerType == "Xbox")
        {
            controllerMap = new Dictionary<playerActions, InputAction>()
            {
                { playerActions.work, new InputAction("PadButtonNorth" + controllerId) },
                { playerActions.pickup, new InputAction("PadButtonEast" + controllerId) },
                { playerActions.drop, new InputAction("PadButtonSouth" + controllerId) },
                { playerActions.throwToy, new InputAction("PadRightBumper" + controllerId) },
                { playerActions.jump, new InputAction("PadButtonWest" + controllerId) },
                { playerActions.dash, new InputAction("PadLeftBumper" + controllerId) }
            };
        }
        else
        {
            controllerMap = new Dictionary<playerActions, InputAction>()
            {
                { playerActions.work, new InputAction("PadButtonNorth" + controllerId) },
                { playerActions.pickup, new InputAction("PadButtonWest" + controllerId) },
                { playerActions.drop, new InputAction("PadButtonEast" + controllerId) },
                { playerActions.throwToy, new InputAction("PadRightBumper" + controllerId) },
                { playerActions.jump, new InputAction("PadButtonSouth" + controllerId) },
                { playerActions.dash, new InputAction("PadLeftBumper" + controllerId) }
            };
        }
        return controllerMap;
    }

    // Returns mappings for keyboard0 (WASD + other keys)
    private static Dictionary<playerActions, InputAction> getKeyboard0Map()
    {
        return new Dictionary<playerActions, InputAction>()
        {
            { playerActions.work, new InputAction(KeyCode.R) },
            { playerActions.pickup, new InputAction(KeyCode.E) },
            { playerActions.drop, new InputAction(KeyCode.Q) },
            { playerActions.throwToy, new InputAction(KeyCode.F) },
            { playerActions.jump, new InputAction(KeyCode.Space) },
            { playerActions.dash, new InputAction(KeyCode.LeftShift) }
        };
    }

    // Returns mappings for keyboard1 (Arrow keys + other keys)
    private static Dictionary<playerActions, InputAction> getKeyboard1Map()
    {
        return new Dictionary<playerActions, InputAction>()
        {
            { playerActions.work, new InputAction(KeyCode.P) },
            { playerActions.pickup, new InputAction(KeyCode.O) },
            { playerActions.drop, new InputAction(KeyCode.U) },
            { playerActions.throwToy, new InputAction(KeyCode.Semicolon) },
            { playerActions.jump, new InputAction(KeyCode.M) },
            { playerActions.dash, new InputAction(KeyCode.B) }
        };
    }
}

// This class is in charge of combining the ButtonControl object with the KeyCode enum.
// Doing this allows a simple way of defining keyboard and controller inputs in the same dictionary.
public class InputAction
{
    public KeyCode KeyCode { get; private set; }
    public string PadInput { get; private set; }

    public bool isController;

    // Adds a KeycCode for keyboard 
    public InputAction(KeyCode keyCode)
    {
        KeyCode = keyCode;
        isController = false;
    }

    // Adds a InputAction for controller
    public InputAction(string buttonControl)
    {
        PadInput = buttonControl;
        isController = true;
    }

    // Checks if the button is currently being pressed
    public bool isPressed() {
        if (isController)
        {
            try
            {
                return Input.GetButton(PadInput);
            }
            catch (InvalidOperationException e)
            {
                Debug.Log("Controller was disconnected: " + e.Message);
                return false;
            }
        }
        return Input.GetKey(KeyCode);
    }

    // Checks if the button was pressed this frame
    public bool pressedThisFrame()
    {
        if (isController)
        {
            try
            {
                return Input.GetButtonDown(PadInput);
            } catch (InvalidOperationException e)
            {
                Debug.Log("Controller was disconnected." + e.Message);
                return false;
            }


        }
        return Input.GetKeyDown(KeyCode);
    }
}
