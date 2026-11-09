using UnityEngine;

public class StateMachine : MonoBehaviour
{
    public IState currentState { get; private set; }

    public void ChangeState(IState state)
    {
        currentState = state;
        currentState.Enter();
    }

    public void Update()
    {
        currentState?.Update();
    }
}
