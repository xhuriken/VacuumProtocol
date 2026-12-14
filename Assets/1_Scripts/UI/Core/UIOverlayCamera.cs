using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Description: URP Overlay camera that renders only the menu UI, stacked on top of whichever Base camera is active.
/// Context: Child of the UI_Menu prefab, next to its Canvas (Screen Space - Camera bound to this camera). One per scene.
/// Justification: The menu used to be bound to the player camera at 0.5 m, so world geometry (the robot itself, walls) covered it
/// and gameplay post-processing hit it. An overlay camera clears depth and only sees the UI layer, so nothing in the world can occlude the menu.
/// </summary>
[RequireComponent(typeof(Camera))]
public class UIOverlayCamera : MonoBehaviour
{
    /// <summary>The menu overlay camera of the loaded scene.</summary>
    public static UIOverlayCamera Instance { get; private set; }

    private Camera _camera;
    private Camera _baseCamera;

    private void Awake()
    {
        Instance = this;
        _camera = GetComponent<Camera>();
        if (_camera.GetUniversalAdditionalCameraData().renderType != CameraRenderType.Overlay)
        {
            Debug.LogError($"[UIOverlayCamera] '{name}' must be an Overlay camera, otherwise it replaces the game view.", this);
        }
    }

    private void Start()
    {
        // Menus without a player (main menu) stack on the scene's main camera; in game PlayerV2_Look attaches the local player camera.
        if (_baseCamera == null && Camera.main != null)
        {
            AttachTo(Camera.main);
        }
    }

    /// <summary>Stacks this overlay camera on <paramref name="baseCamera"/>, removing it from the previous base camera first.</summary>
    public void AttachTo(Camera baseCamera)
    {
        if (baseCamera == null)
        {
            Debug.LogError($"[UIOverlayCamera] '{name}': no base camera to stack on, the menu will not render.", this);
            return;
        }

        Detach();
        var stack = baseCamera.GetUniversalAdditionalCameraData().cameraStack;
        if (!stack.Contains(_camera)) stack.Add(_camera);
        _baseCamera = baseCamera;
    }

    private void Detach()
    {
        if (_baseCamera != null)
        {
            _baseCamera.GetUniversalAdditionalCameraData().cameraStack.Remove(_camera);
        }
        _baseCamera = null;
    }

    private void OnDestroy()
    {
        Detach();
        if (Instance == this) Instance = null;
    }
}
