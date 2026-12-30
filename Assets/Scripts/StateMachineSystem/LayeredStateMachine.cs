using System.Collections.Generic;
using UnityEngine;

namespace Powerfish.StateMachineSystem
{
    public class LayeredStateMachine
    {
        public readonly Dictionary<string, StateMachine> layers;

        public LayeredStateMachine()
        {
            layers = new Dictionary<string, StateMachine>();
        }

        public void AddLayer(string layerName, StateMachine stateMachine)
        {
            if (!layers.ContainsKey(layerName))
            {
                layers[layerName] = stateMachine;
            }
        }

        public void InitializeLayer(string layerName, State startingState)
        {
            if (layers.TryGetValue(layerName, out var stateMachine))
            {
                stateMachine.Initialize(startingState);
            }
        }

        public void UpdateLayerLogic(string layerName)
        {
            if (layers.TryGetValue(layerName, out var stateMachine))
            {
                stateMachine.CurrentState.LogicUpdate();
            }
        }

        public void UpdateLayerPhysics(string layerName)
        {
            if (layers.TryGetValue(layerName, out var stateMachine))
            {
                stateMachine.CurrentState.PhysicsUpdate();
            }
        }

        public void ChangeLayerState(string layerId, State newState)
        {
            if (layers.TryGetValue(layerId, out var stateMachine))
            {
                stateMachine.ChangeState(newState);
            }
        }

        public void AnimationTriggerLayerState(State state)
        {
            var stateMachine = state.stateMachine;
            stateMachine.ChangeState(state);
        }

        public void AnimationFinishTriggerLayerState(State state)
        {
            foreach (var layer in layers)
            {
                if (layer.Value.CurrentState == state)
                {
                    layer.Value.CurrentState.AnimationFinishTrigger();
                    break;
                }
            }
        }
    }
}
