using UnityEngine;

public class StateMachine : MonoBehaviour
{
    private IState CurrentState { get; set; }

    public void Start()
    {
        CurrentState?.Update();
    }

    public void ChangeState(IState state)
    {
        CurrentState = state;
        CurrentState.Enter();
    }
    
}
