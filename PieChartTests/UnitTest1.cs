using System;
using Xunit;

namespace Testing1314Practice.Tests
{
    public class PieChartTests
    {
        [Fact]
        public void GetMaxValue_SimpleArray_ReturnsMaxValue()
        {
            var testData = new double[] { 10, 20, 30, 40 };
            var pieChart = new PieChart(testData);
            var result = pieChart.GetMaxValue();
            Assert.Equal(40, result);
        }

        [Fact]
        public void GetMinValue_SimpleArray_ReturnsMinValue()
        {
            var testData = new double[] { 10, 20, 30, 40 };
            var pieChart = new PieChart(testData);
            var result = pieChart.GetMinValue();
            Assert.Equal(10, result);
        }

        [Fact]
        public void GetPercentages_SumEquals100_ReturnsSameValues()
        {
            var testData = new double[] { 10, 20, 30, 40 };
            var pieChart = new PieChart(testData);
            var expected = new double[] { 10, 20, 30, 40 };
            var result = pieChart.GetPercentages();

            Assert.Equal(expected.Length, result.Length);
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.Equal(expected[i], result[i], 1);
            }
        }

        [Fact]
        public void GetPercentages_SumNot100_CalculatesCorrectly()
        {
            var testData = new double[] { 1, 2, 3 };
            var pieChart = new PieChart(testData);
            var result = pieChart.GetPercentages();

            Assert.Equal(3, result.Length);
            Assert.Equal(16.67, result[0], 2);
            Assert.Equal(33.33, result[1], 2);
            Assert.Equal(50.0, result[2], 2);
        }

        [Fact]
        public void GetMaxValue_NegativeNumbers_ReturnsMaxValue()
        {
            var testData = new double[] { -5, -10, -15 };
            var pieChart = new PieChart(testData);
            var result = pieChart.GetMaxValue();
            Assert.Equal(-5, result);
        }

        [Fact]
        public void GetMinValue_NegativeNumbers_ReturnsMinValue()
        {
            var testData = new double[] { -5, -10, -15 };
            var pieChart = new PieChart(testData);
            var result = pieChart.GetMinValue();
            Assert.Equal(-15, result);
        }

        [Fact]
        public void GetPercentages_ZeroSum_ThrowsInvalidOperationException()
        {
            var testData = new double[] { 0, 0, 0 };
            var pieChart = new PieChart(testData);
            Assert.Throws<InvalidOperationException>(() => pieChart.GetPercentages());
        }

        [Fact]
        public void GetMaxValue_EmptyArray_ThrowsInvalidOperationException()
        {
            var pieChart = new PieChart();
            Assert.Throws<InvalidOperationException>(() => pieChart.GetMaxValue());
        }

        [Fact]
        public void GetMinValue_EmptyArray_ThrowsInvalidOperationException()
        {
            var pieChart = new PieChart();
            Assert.Throws<InvalidOperationException>(() => pieChart.GetMinValue());
        }

        [Fact]
        public void GetPercentages_EmptyArray_ThrowsInvalidOperationException()
        {
            var pieChart = new PieChart();
            Assert.Throws<InvalidOperationException>(() => pieChart.GetPercentages());
        }

        [Fact]
        public void Constructor_NullData_ThrowsArgumentNullException()
        {
            double[] nullData = null;
            var exception = Assert.Throws<ArgumentNullException>(() => new PieChart(nullData));
            Assert.Equal("data", exception.ParamName);
        }

        [Fact]
        public void GetPercentages_EqualValues_ReturnsFiftyFifty()
        {
            var testData = new double[] { 5.5, 5.5 };
            var pieChart = new PieChart(testData);
            var result = pieChart.GetPercentages();

            Assert.Equal(2, result.Length);
            Assert.Equal(50, result[0], 1);
            Assert.Equal(50, result[1], 1);
        }

        [Fact]
        public void GetPercentages_FloatingPointNumbers_CalculatesCorrectly()
        {
            var testData = new double[] { 1.111111, 2.222222 };
            var pieChart = new PieChart(testData);
            var result = pieChart.GetPercentages();

            Assert.Equal(2, result.Length);
            Assert.Equal(33.33, result[0], 2);
            Assert.Equal(66.67, result[1], 2);
        }
    }
}