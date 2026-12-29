using Game.Core;
using UnityEditor.Animations;
using UnityEngine;

namespace Game.Editor
{
    public static partial class CharacterAnimator
    {
        const float TurnBlend = 0.08f;
        const float TurnsRound = 0.5f;
        const float FallSpeed = 1.4f;

        static void Steps(AnimatorController controller)
        {
            var steps = Tree(controller, "Steps", BlendTreeType.FreeformDirectional2D, "MoveX");
            steps.blendParameterY = "MoveY";
            const float walk = SurvivorPose.WalkSpeed;
            var slant = walk / Mathf.Sqrt(2f);
            steps.AddChild(Clip("Idle"), Vector2.zero);
            steps.AddChild(Clip("WalkForward"), new Vector2(0f, walk));
            steps.AddChild(Clip("Run"), new Vector2(0f, SurvivorPose.RunSpeed));
            steps.AddChild(Clip("WalkLeft"), new Vector2(-walk, 0f));
            steps.AddChild(Clip("WalkRight"), new Vector2(walk, 0f));
            steps.AddChild(Clip("WalkBack"), new Vector2(0f, -walk));
            steps.AddChild(Clip("WalkBackLeft"), new Vector2(-slant, -slant));
            steps.AddChild(Clip("WalkBackRight"), new Vector2(slant, -slant));

            var body = Layer(controller, "Steps", null);
            var state = body.AddState("Steps");
            state.motion = steps;
            state.speedParameterActive = true;
            state.speedParameter = "StepRate";
            TurnRound(body, state, "TurnLeft", AnimatorConditionMode.Less, -TurnsRound);
            TurnRound(body, state, "TurnRight", AnimatorConditionMode.Greater, TurnsRound);
            var fall = body.AddState("Fall");
            fall.motion = Clip("Fall");
            fall.speed = FallSpeed;
        }

        static void TurnRound(AnimatorStateMachine body, AnimatorState steps, string clip, AnimatorConditionMode way, float from)
        {
            var round = body.AddState(clip);
            round.motion = Clip(clip);
            round.speedParameterActive = true;
            round.speedParameter = "StepRate";
            Now(steps.AddTransition(round), TurnBlend).AddCondition(way, from, "Turn");
            var back = way == AnimatorConditionMode.Less ? AnimatorConditionMode.Greater : AnimatorConditionMode.Less;
            Now(round.AddTransition(steps), StepBlend).AddCondition(back, from, "Turn");
        }
    }
}
