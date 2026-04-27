using System;
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class RouletteCameraTransitionController : MonoBehaviour
{
    [Serializable]
    public struct CameraViewPose
    {
        public Transform PoseTransform;
        public bool OverrideProjection;
        public bool Orthographic;
        [Min(0.01f)] public float FieldOfView;
        [Min(0.01f)] public float OrthographicSize;
    }

    [Header("Bindings")]
    [SerializeField] private Camera targetCamera;

    [Header("Views")]
    [SerializeField] private CameraViewPose bettingView;
    [SerializeField] private CameraViewPose rouletteSpinView;

    [Header("Transition")]
    [SerializeField] [Min(0f)] private float duration = 0.6f;
    [SerializeField] private AnimationCurve easeCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private Coroutine _activeTransition;

    public Coroutine TransitionToBettingView()
    {
        return StartTransition(bettingView);
    }

    public Coroutine TransitionToRouletteSpinView()
    {
        return StartTransition(rouletteSpinView);
    }

    public IEnumerator TransitionToBettingViewRoutine()
    {
        yield return RunTransition(bettingView);
    }

    public IEnumerator TransitionToRouletteSpinViewRoutine()
    {
        yield return RunTransition(rouletteSpinView);
    }

    public void SetInstantBettingView()
    {
        ApplyPoseInstant(bettingView);
    }

    public void SetInstantRouletteSpinView()
    {
        ApplyPoseInstant(rouletteSpinView);
    }

    private Coroutine StartTransition(CameraViewPose targetPose)
    {
        if (!isActiveAndEnabled)
        {
            ApplyPoseInstant(targetPose);
            return null;
        }

        if (_activeTransition != null)
        {
            StopCoroutine(_activeTransition);
        }

        _activeTransition = StartCoroutine(AnimateToPose(targetPose));
        return _activeTransition;
    }

    private IEnumerator RunTransition(CameraViewPose targetPose)
    {
        if (_activeTransition != null)
        {
            StopCoroutine(_activeTransition);
            _activeTransition = null;
        }

        yield return AnimateToPose(targetPose);
    }

    private IEnumerator AnimateToPose(CameraViewPose targetPose)
    {
        if (targetPose.PoseTransform == null)
        {
            _activeTransition = null;
            yield break;
        }

        var cameraTransform = targetCamera.transform;
        var startPosition = cameraTransform.position;
        var startRotation = cameraTransform.rotation;
        var startFieldOfView = targetCamera.fieldOfView;
        var startOrthographicSize = targetCamera.orthographicSize;

        if (targetPose.OverrideProjection)
        {
            targetCamera.orthographic = targetPose.Orthographic;
        }

        if (duration <= 0f)
        {
            ApplyPoseInstant(targetPose);
            _activeTransition = null;
            yield break;
        }

        var elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            var normalizedTime = Mathf.Clamp01(elapsed / duration);
            var easedTime = easeCurve.Evaluate(normalizedTime);

            cameraTransform.position = Vector3.LerpUnclamped(startPosition, targetPose.PoseTransform.position, easedTime);
            cameraTransform.rotation = Quaternion.SlerpUnclamped(startRotation, targetPose.PoseTransform.rotation, easedTime);

            if (targetPose.OverrideProjection)
            {
                targetCamera.fieldOfView = Mathf.Lerp(startFieldOfView, targetPose.FieldOfView, easedTime);
                targetCamera.orthographicSize = Mathf.Lerp(startOrthographicSize, targetPose.OrthographicSize, easedTime);
            }

            yield return null;
        }

        ApplyPoseInstant(targetPose);
        _activeTransition = null;
    }

    private void ApplyPoseInstant(CameraViewPose targetPose)
    {
        if (targetPose.PoseTransform == null)
        {
            return;
        }

        var cameraTransform = targetCamera.transform;
        cameraTransform.SetPositionAndRotation(targetPose.PoseTransform.position, targetPose.PoseTransform.rotation);

        if (targetPose.OverrideProjection)
        {
            targetCamera.orthographic = targetPose.Orthographic;
            targetCamera.fieldOfView = targetPose.FieldOfView;
            targetCamera.orthographicSize = targetPose.OrthographicSize;
        }
    }
}
