using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Description: URP Overlay camera that renders only the menu UI, stacked on top of whichever Base camera is active,
/// and the single owner of the decision "which camera of the stack runs post-processing".
/// Context: Child of the UI_Menu prefab, next to its Canvas (Screen Space - Camera bound to this camera). One per scene.
/// Justification: The menu used to be bound to the player camera at 0.5 m, so world geometry covered it. Post-processing must run
/// exactly once, on the last camera that needs it: two passes apply the CRT renderer feature twice and darken the image.
/// When this camera owns post-processing it sees the base volumes plus the PostUI menu volume, so the menu look covers the whole screen.
/// </summary>
[RequireComponent(typeof(Camera))]
public class UIOverlayCamera : MonoBehaviour
{
    /// <summary>The menu overlay camera of the loaded scene.</summary>
    public static UIOverlayCamera Instance { get; private set; }

    [Tooltip("Role: True = this UI camera runs post-processing for the whole stack (main menu, open pause menu) and the base camera's post-processing is turned off. False = the base camera runs it (gameplay, keeps motion blur).")]
    [SerializeField] private bool _ownsPostProcess = true;

    private Camera _camera;
    private Camera _baseCamera;

    /// <summary>Whether this UI camera, rather than the base camera, runs post-processing. Setting it updates both cameras.</summary>
    public bool OwnsPostProcess
    {
        get => _ownsPostProcess;
        set
        {
            _ownsPostProcess = value;
            ApplyPostProcessOwnership();
        }
    }

    private void Awake()
    {
        Instance = this;
        _camera = GetComponent<Camera>();
        if (_camera.GetUniversalAdditionalCameraData().renderType != CameraRenderType.Overlay)
        {
            Debug.LogError($"[UIOverlayCamera] '{name}' must be an Overlay camera, otherwise it replaces the game view.", this);
        }
        ApplyPostProcessOwnership();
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
        ApplyPostProcessOwnership();
    }

    private void ApplyPostProcessOwnership()
    {
        _camera.GetUniversalAdditionalCameraData().renderPostProcessing = _ownsPostProcess;
        if (_baseCamera != null)
        {
            _baseCamera.GetUniversalAdditionalCameraData().renderPostProcessing = !_ownsPostProcess;
        }
    }

    private void Detach()
    {
        if (_baseCamera != null)
        {
            var data = _baseCamera.GetUniversalAdditionalCameraData();
            data.cameraStack.Remove(_camera);
            data.renderPostProcessing = true; // Alone again: the base camera runs its own post-processing.
        }
        _baseCamera = null;
    }

    private void OnDestroy()
    {
        Detach();
        if (Instance == this) Instance = null;
    }
}
