namespace testee;

[TestClass]
public class TesteeClass
{
    [TestMethod]
    public void TestMethod1()
    {
        Console.WriteLine("ConsoleOut");
    }

    [TestMethod]
    public void TestMethod_Pass()
    {
        // 基本断言
        Assert.AreEqual(1, 1)
        Assert.IsTrue(true);
        Assert.IsNotNull("hello");
    }

    [TestMethod]
    public void TestMethod_StringAssert()
    {
        string actual = "Hello World";
        StringAssert.Contains(actual, "World");
        StringAssert.StartsWith(actual, "Hello");
        StringAssert.EndsWith(actual, "World");
    }

    [TestMethod]
    public void TestMethod_CollectionAssert()
    {
        var expected = new[] { 1, 2, 3 };
        var actual = new[] { 1, 2, 3 };
        CollectionAssert.AreEqual(expected, actual);
        CollectionAssert.AllItemsAreNotNull(expected);
    }

    [DataTestMethod]
    [DataRow(1, 2, 3)]
    [DataRow(10, 20, 30)]
    [DataRow(-1, -2, -3)]
    public void TestMethod_DataRow(int a, int b, int expected)
    {
        Assert.AreEqual(expected, a + b, $"Sum of {a}+{b} should be {expected}");
    }

    [TestMethod]
    public void TestMethod_ExpectedException()
    {
        try {
            int zero = 0;
            int result = 1 / zero; // throws DivideByZeroException
            Assert.Fail("Should have thrown DivideByZeroException");
        } catch (DivideByZeroException) {
            // Expected
        }
    }

    [TestMethod]
    [Timeout(1000)]
    public async Task TestMethod_Timeout()
    {
        await Task.Delay(10); // Fast enough to pass
    }

    private static int _classCleanupCounter = 0;

    [TestMethod]
    public void TestMethod_ConsoleOutAndError()
    {
        Console.WriteLine("Standard output line");
        Console.Error.WriteLine("Standard error line");
        Console.WriteLine("More standard output");
    }
}