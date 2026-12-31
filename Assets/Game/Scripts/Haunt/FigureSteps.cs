using Game.Core;
using UnityEngine;

namespace Game.Haunt
{
    /// <summary>Makes a figure step the way it is moved, whoever moves it.</summary>
    [RequireComponent(typeof(Animator))]
    public sealed class FigureSteps : MonoBehaviour
    {
        const float Smoothing = 10f;
        const float MaxSpeed = 5f;

        static readonly int MoveX = Animator.StringToHash("MoveX");
        static readonly int MoveY = Animator.StringToHash("MoveY");
        static readonly int StepRate = Animator.StringToHash("StepRate");

        Vector3? last;
        Vector2 move;

        void OnEnable() => (last, move) = (null, Vector2.zero);

        void Update() => Move(transform.position, transform.eulerAngles.y, Time.deltaTime);

        /// <param name="yaw">Degrees: where the figure faces.</param>
        public void Move(Vector3 position, float yaw, float deltaTime)
        {
            var measured = Vector2.ClampMagnitude(StepDirection.Local(last ?? position, position, yaw, deltaTime), MaxSpeed) / transform.lossyScale.y;
            last = position;
            move = Vector2.Lerp(move, measured, 1f - Mathf.Exp(-Smoothing * deltaTime));
            var animator = GetComponent<Animator>();
            animator.SetFloat(MoveX, move.x);
            animator.SetFloat(MoveY, move.y);
            animator.SetFloat(StepRate, SurvivorPose.StepRate(move));
        }
    }
}
