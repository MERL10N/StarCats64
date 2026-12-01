using UnityEngine;

public class StateMachine : MonoBehaviour
{
    private IState currentState { get; set; }

    public void Start()
    {
        currentState?.Update();
    }

    public void ChangeState(IState state)
    {
        currentState = state;
        currentState.Enter();
    }
    
}
