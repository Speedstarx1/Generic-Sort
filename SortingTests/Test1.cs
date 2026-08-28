namespace SortingTests;
using SortingApp;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Sort_IntegerArray_ReturnsSortedArray()
    {
        // Arrange
        int[] input = { 5, 3, 1 };
        int[] expected = { 1, 3, 5 };

        // Act
        int[] actual = GenericSorter.Sort(input);

        // Assert
        CollectionAssert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void Sort_SingleElement_ReturnsSameElement()
    {
        int[] input = { 1 };
        int[] expected = { 1 };

        int[] actual = GenericSorter.Sort(input);

        CollectionAssert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void Sort_EmptyArray_ReturnsEmptyArray()
    {
        int[] input = { };
        int[] expected = { };

        int[] actual = GenericSorter.Sort(input);

        CollectionAssert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void Sort_DuplicateArray_ReturnsSortedArray()
    {
        int[] input = { 5, 3, 1, 3, 5 };
        int[] expected = { 1, 3, 3, 5, 5 };

        int[] actual = GenericSorter.Sort(input);

        CollectionAssert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void Sort_StringArray_ReturnsAlphabeticalOrder()
    {
        string[] input = { "Zebra", "Apple", "Boy" };
        string[] expected = { "Apple", "Boy", "Zebra" };

        string[] actual = GenericSorter.Sort(input);

        CollectionAssert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void Sort_DoubleArray_ReturnsSortedArray(){
        double[] input = { 5.5, 3.3, 1.1, 3.3, 5.5 };
        double[] expected = { 1.1, 3.3, 3.3, 5.5, 5.5 };

        double[] actual = GenericSorter.Sort(input);

        CollectionAssert.AreEqual(expected, actual);
    }

}
