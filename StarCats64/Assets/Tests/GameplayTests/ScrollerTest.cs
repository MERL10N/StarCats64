using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class ScrollerTest
{
    private GameObject scrollerObject;
    private Scroller scroller;

    [SetUp]
    public void SetUp()
    {
        scrollerObject = new GameObject("TestScroller");
        scroller = scrollerObject.AddComponent<Scroller>();
    }

    [TearDown]
    public void TearDown()
    {
        if (scrollerObject != null)
        {
            Object.DestroyImmediate(scrollerObject);
        }
    }

    [Test]
    public void Update_MovesTransformUpwardInWorldSpace()
    {
        // Arrange
        scrollerObject.transform.position = new Vector3(2f, 4f, 6f);
        scrollerObject.transform.rotation = Quaternion.Euler(0f, 0f, 90f);

        Vector3 initialPosition = scrollerObject.transform.position;
        float deltaTime = Time.deltaTime;

        // Act
        MethodInfo update = typeof(Scroller).GetMethod(
            "Update",
            BindingFlags.Instance | BindingFlags.NonPublic);

        Assert.IsNotNull(update, "Missing method: Update");
        update.Invoke(scroller, null);

        // Assert
        Vector3 expectedPosition =
            initialPosition + new Vector3(0f, 3f * deltaTime, 0f);

        Assert.AreEqual(
            expectedPosition,
            scrollerObject.transform.position);
    }
}