using NUnit.Framework;
using UnityEngine;

public class StateMachineTest
{
    // Test double implementing the IState interface.
    private class TestState : IState
    {
        public int EnterCount { get; private set; }
        public int UpdateCount { get; private set; }

        public void Enter()
        {
            EnterCount++;
        }

        public void Update()
        {
            UpdateCount++;
        }
    }

    private GameObject stateMachineObject;
    private StateMachine stateMachine;
    private TestState firstState;
    private TestState secondState;

    [SetUp]
    public void SetUp()
    {
        stateMachineObject =
            new GameObject("TestStateMachine");

        stateMachine =
            stateMachineObject.AddComponent<StateMachine>();

        firstState = new TestState();
        secondState = new TestState();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(stateMachineObject);
    }

    [Test]
    public void Start_NoCurrentState_DoesNotThrow()
    {
        // Act and Assert
        Assert.DoesNotThrow(() => stateMachine.Start());
    }

    [Test]
    public void ChangeState_CallsEnterOnce()
    {
        // Act
        stateMachine.ChangeState(firstState);

        // Assert
        Assert.AreEqual(1, firstState.EnterCount);
        Assert.AreEqual(0, firstState.UpdateCount);
    }

    [Test]
    public void Start_UpdatesCurrentState()
    {
        // Arrange
        stateMachine.ChangeState(firstState);

        // Act
        stateMachine.Start();

        // Assert
        Assert.AreEqual(1, firstState.UpdateCount);
    }

    [TestCase(1)]
    [TestCase(3)]
    [TestCase(10)]
    public void Start_MultipleCalls_UpdateCurrentState(
        int updateCount)
    {
        // Arrange
        stateMachine.ChangeState(firstState);

        // Act
        for (int i = 0; i < updateCount; i++)
        {
            stateMachine.Start();
        }

        // Assert
        Assert.AreEqual(
            updateCount, firstState.UpdateCount);

        Assert.AreEqual(1, firstState.EnterCount);
    }

    [Test]
    public void ChangeState_EntersNewState()
    {
        // Arrange
        stateMachine.ChangeState(firstState);

        // Act
        stateMachine.ChangeState(secondState);

        // Assert
        Assert.AreEqual(1, firstState.EnterCount);
        Assert.AreEqual(1, secondState.EnterCount);
    }

    [Test]
    public void ChangeState_OnlyNewStateReceivesUpdates()
    {
        // Arrange
        stateMachine.ChangeState(firstState);
        stateMachine.Start();

        // Act
        stateMachine.ChangeState(secondState);
        stateMachine.Start();
        stateMachine.Start();

        // Assert
        Assert.AreEqual(1, firstState.UpdateCount);
        Assert.AreEqual(2, secondState.UpdateCount);
    }

    [Test]
    public void ChangeState_ReturnToPreviousState()
    {
        // Arrange
        stateMachine.ChangeState(firstState);
        stateMachine.ChangeState(secondState);

        // Act
        stateMachine.ChangeState(firstState);
        stateMachine.Start();

        // Assert
        Assert.AreEqual(2, firstState.EnterCount);
        Assert.AreEqual(1, firstState.UpdateCount);

        Assert.AreEqual(1, secondState.EnterCount);
        Assert.AreEqual(0, secondState.UpdateCount);
    }

    [Test]
    public void ChangeState_SameState_CallsEnterAgain()
    {
        // Arrange
        stateMachine.ChangeState(firstState);

        // Act
        stateMachine.ChangeState(firstState);

        // Assert
        Assert.AreEqual(2, firstState.EnterCount);
    }
}