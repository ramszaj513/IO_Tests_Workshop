using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Workshop1;

namespace WorkshopTests
{
    [TestClass]
    public sealed class StringCalculatorTests
    {
        private StringCalculator _calculator = null!;

        [TestInitialize]
        public void Setup()
        {
            _calculator = new StringCalculator();
        }

        [TestMethod]
        public void Calculate_EmptyString_ReturnsZero()
        {
            int result = _calculator.Calculate(string.Empty);

            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void Calculate_SingleNumber_ReturnsParsedInteger()
        {
            int result = _calculator.Calculate("52");

            Assert.AreEqual(52, result);
        }

        [TestMethod]
        public void Calculate_TwoNumbersComaSeperated_ReturnsSum()
        {
            int result = _calculator.Calculate("1,2");
            Assert.AreEqual(3, result);
        }

        [TestMethod]
        public void Calculate_TwoNumbersNewLineSeperated_ReturnsSum()
        {
            int result = _calculator.Calculate("1\n2");
            Assert.AreEqual(3, result);
        }

        [TestMethod]
        public void Calculate_ThreeNumbers_ReturnsSum()
        {
            int result = _calculator.Calculate("1\n2,3");
            Assert.AreEqual(6, result);
        }

        [TestMethod]
        [ExpectedException(typeof(FormatException))]
        public void Calculate_NegativeNumbers_ThrowsFormatException()
        {
            _calculator.Calculate("13,-54");
        }

        [TestMethod]
        public void Calculate_NumbersBiggerThan100Ignored()
        {
            int result = _calculator.Calculate("1,1000,12,2,3123123");
            int result2 = _calculator.Calculate("3123123");

            Assert.AreEqual(1015, result);
            Assert.AreEqual(0, result2);
        }

        [TestMethod]
        public void Calculate_CustomDelimiter_ReturnsSum()
        {
            int result = _calculator.Calculate("//;1;2;3");
            Assert.AreEqual(6, result);
        }

        [TestMethod]
        public void Calculate_MultiCharCustomDelimiter_ReturnsSum()
        {
            int result = _calculator.Calculate("//[***]\n1***2***3");
            Assert.AreEqual(6, result);
        }

        [TestMethod]
        public void Calculate_MultipleMultiCharCustomDelimiters_ReturnsSum()
        {
            int result = _calculator.Calculate("//[**][%%%]\n1**2%%%3");
            Assert.AreEqual(6, result);
        }
    }
}