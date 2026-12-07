using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class DialogueManagerTest
{
    private GameObject dialogueManagerObject;
    private GameObject dialogueBoxObject;

    private DialogueManager dialogueManager;

    [SetUp]
    public void SetUp()
    {
        dialogueManagerObject =
            new GameObject("TestDialogueManager");

        dialogueBoxObject =
            new GameObject("TestDialogueBox");

        dialogueManager =
            dialogueManagerObject.AddComponent<DialogueManager>();

        SetDialogueManagerField(
            "dialogueBox",
            dialogueBoxObject);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(dialogueManagerObject);
        Object.DestroyImmediate(dialogueBoxObject);
    }

    // Dialogue State Tests

    [Test]
    public void DialogueBox_PauseTrigger_DeactivatesDialogueBox()
    {
        // Arrange
        dialogueBoxObject.SetActive(true);

        // Act
        InvokeDialogueManagerMethod("onPauseTrigger");

        // Assert
        Assert.IsFalse(dialogueBoxObject.activeSelf);
    }

    [Test]
    public void DialogueBox_ResumeTrigger_ActivatesDialogueBox()
    {
        // Arrange
        dialogueBoxObject.SetActive(false);

        // Act
        InvokeDialogueManagerMethod("onResumeTrigger");

        // Assert
        Assert.IsTrue(dialogueBoxObject.activeSelf);
    }

    // Story Selection Tests

    [Test]
    public void StartNextStory_WithNoDialogueAssets_DoesNotThrow()
    {
        // Arrange
        dialogueManager.dialogueAssetList =
            new TextAsset[0];

        // Act and Assert
        Assert.DoesNotThrow(
            () => dialogueManager.StartNextStory());
    }

    // Helper Methods

    private void SetDialogueManagerField(
        string name,
        object value)
    {
        FieldInfo field =
            typeof(DialogueManager).GetField(
                name,
                BindingFlags.Instance |
                BindingFlags.NonPublic);

        Assert.IsNotNull(field, "Missing field: " + name);

        field.SetValue(dialogueManager, value);
    }

    private void InvokeDialogueManagerMethod(string name)
    {
        MethodInfo method =
            typeof(DialogueManager).GetMethod(
                name,
                BindingFlags.Instance |
                BindingFlags.NonPublic);

        Assert.IsNotNull(method, "Missing method: " + name);

        method.Invoke(dialogueManager, null);
    }
}