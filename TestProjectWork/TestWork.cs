using ClassLibraryWork;
namespace TestProjectWork
{
    [TestClass]
    public sealed class TestWork
    {
        [TestMethod]
        public void TestMethodadd()
        {
            int a = 5;
            int b = 6;

            int res = ClassWork.Add(a,b);

            Assert.AreEqual(11, res);
        }
    }
}
