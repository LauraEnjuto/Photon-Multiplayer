using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Cinemachine;
 
public class CamWhenMouseDown : MonoBehaviour
{
    void Start()
    {
        CinemachineCore.GetInputAxis = GetAxisCustom;
    }

    public float GetAxisCustom(string axisName)
    {
        if (axisName == "Mouse X")
        {
            //If the right mouse button is pressed
            if (Input.GetMouseButton(1))
            {
                //Return the value of the horizontal mouse mov.
                return UnityEngine.Input.GetAxis("Mouse X");
            }
            else
            {
                return 0;
            }
        }
        else if (axisName == "Mouse Y")
        {
            //If the right mouse button is pressed
            if (Input.GetMouseButton(1))
            {
                //Return the value of the vertical mouse mov.
                return UnityEngine.Input.GetAxis("Mouse Y");
            }
            else
            {
                return 0;
            }
        }

        return UnityEngine.Input.GetAxis(axisName);
    }
}

