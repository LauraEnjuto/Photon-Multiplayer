using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Moves the camera with the mouse only while the right button is pressed.
/// </summary>
public class CamWhenMouseDown : MonoBehaviour
{
    #region Unity Lifecycle

    private void Start()
    {
        CinemachineCore.GetInputAxis = GetAxisCustom;
    }

    #endregion

    #region Private Methods

    private float GetAxisCustom(string axisName)
    {
        bool isMouseAxis = axisName == "Mouse X" || axisName == "Mouse Y";

        if (isMouseAxis && !Input.GetMouseButton(1)) return 0f;

        return Input.GetAxis(axisName);
    }

    #endregion
}
