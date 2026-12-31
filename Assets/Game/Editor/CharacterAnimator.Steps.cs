using Game.Core;
using UnityEditor.Animations;
using UnityEngine;

namespace Game.Editor
{
    public static partial class CharacterAnimator
    {
        const float TurnBlend = 0.08f;
        const float TurnsRound = 0.5f;

        static void Numbers(AnimatorController controller, params string[] names)
        {
            foreach (var number in names)
            {
                controller.AddParameter(number, AnimatorControllerParameterType.Float);
            }

            controller.AddParameter(new AnimatorControllerParameter { name = "StepRate", type = AnimatorControllerParameterType.Float, defaultFloat = 1f });
        }

        static void StepsTurnsAndFall(AnimatorController controller)
        {
            var (body, steps) = Steps(controller, BodyBuild.Female);
            TurnRound(body, steps, "TurnLeft", AnimatorConditionMode.Less, -TurnsRound);
            TurnRound(body, steps, "TurnRight", AnimatorConditionMode.Greater, TurnsRound);
            var fall = body.AddState("Fall");
            fall.motion = Clip("Fall");
        }

        static (AnimatorStateMachine body, AnimatorState steps) Steps(AnimatorController controller, BodyBuild build)
        {
            var steps = Tree(controller, "Steps", BlendTreeType.FreeformDirectional2D, "MoveX");
            steps.blendParameterY = "MoveY";
            const float walk = SurvivorPose.WalkSpeed;
            var slant = walk / Mathf.Sqrt(2f);
            steps.AddChild(Clip("Idle", build), Vector2.zero);
            steps.AddChild(Clip("WalkForward", build), new Vector2(0f, walk));
            steps.AddChild(Clip("Run", build), new Vector2(0f, SurvivorPose.RunSpeed));
            steps.AddChild(Clip("WalkLeft", build), new Vector2(-walk, 0f));
            steps.AddChild(Clip("WalkRight", build), new Vector2(walk, 0f));
            steps.AddChild(Clip("WalkBack", build), new Vector2(0f, -walk));
            steps.AddChild(Clip("WalkBackLeft", build), new Vector2(-slant, -slant));
            steps.AddChild(Clip("WalkBackRight", build), new Vector2(slant, -slant));

            var body = Layer(controller, "Steps", null);
            var state = body.AddState("Steps");
            state.motion = steps;
            state.speedParameterActive = true;
            state.speedParameter = "StepRate";
            return (body, state);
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
