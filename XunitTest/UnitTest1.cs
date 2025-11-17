using ArithmeticLib;

namespace XunitTest
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {

        }
        [Fact]
        public void Sum_ShouldReturnCorrectSum()
        {
            var arithmetic = new Calculator();
            var result = Calculator.SumOfTwoNumbers(3, 4);
            Assert.Equal(7, result);

        }
        [Fact]
        public void Difference_ShouldReturnCorrectDiff()
        {
            var arithmetic = new Calculator();
            var result = Calculator.DifferenceOfTwoNumbers(3, 1);
            Assert.Equal(2, result);
        }
        [Fact]
        public void Product_ShouldReturnCorrectProduct()
        {
            var arithmetic = new Calculator();
            var result = Calculator.ProductOfTwoNumbers(3, 9);
            Assert.Equal(27, result);
        }
        [Fact]
        public void Divide_ShouldReturnCorrecQuo()
        {
            var arithmetic = new Calculator();
            var result = Calculator.DivisionOfTwoNumbers(3, 3);
            Assert.Equal(1, result);
        }
    }
}