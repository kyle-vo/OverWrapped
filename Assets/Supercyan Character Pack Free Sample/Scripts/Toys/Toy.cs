using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class Toy : MonoBehaviour
{
    // For ToyType, keep the same order as the list of active toys in the GameManager script.
    public enum ToyType { Car, Helicopter, Airplane}
    public ToyType toyType;

    public static string GetToyName(GameObject toy, ToyType type)
    {

        switch(type)
        {
            case ToyType.Car:
                if (toy.CompareTag("Toy")) return "Toy Car Parts";
                else if (toy.CompareTag("Paint")) return "Unpainted Toy Car";
                else if (toy.CompareTag("Wrap")) return "Toy Car";
                else if (toy.CompareTag("Finished")) return "Toy Car Present";
                break;
            case ToyType.Helicopter:
                if (toy.CompareTag("Toy")) return "Toy Helicopter Parts";
                else if (toy.CompareTag("Paint")) return "Unpainted Toy Helicopter";
                else if (toy.CompareTag("Wrap")) return "Toy Helicopter";
                else if (toy.CompareTag("Finished")) return "Toy Helicopter Present";
                break;
        }
        return "toy name not set";
    }
}
