using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using AP = Progression.ArithmeticProgression;

namespace Tests
{
    [TestClass]
    public class UnitTest
    {
        // Сума протилежних різниць.
        [TestMethod]
        public void Add_OppositeSteps_Constant()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.Add(new AP(5, -3));

            // Assert
            Assert.AreEqual(7m, actual.First);
            Assert.AreEqual(0m, actual.Difference);
        }

        // Додавання різних прогресій.
        [TestMethod]
        public void Add_DifferentSteps_BothAdded()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.Add(new AP(5, -1));

            // Assert
            Assert.AreEqual(7m, actual.First);
            Assert.AreEqual(2m, actual.Difference);
        }

        // Відсутній другий доданок.
        [TestMethod]
        public void Add_Null_Throws()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            Action action = () => a.Add(null);

            // Assert
            Assert.ThrowsException<ArgumentNullException>(action);
        }

        // Віднімання прогресій.
        [TestMethod]
        public void Subtract_Different_BothSubtracted()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.Subtract(new AP(5, -1));

            // Assert
            Assert.AreEqual(-3m, actual.First);
            Assert.AreEqual(4m, actual.Difference);
        }

        // Різниця однакових прогресій.
        [TestMethod]
        public void Subtract_Same_Zero()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.Subtract(a);

            // Assert
            Assert.AreEqual(0m, actual.First);
            Assert.AreEqual(0m, actual.Difference);
        }

        // Відсутній від’ємник.
        [TestMethod]
        public void Subtract_Null_Throws()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            Action action = () => a.Subtract(null);

            // Assert
            Assert.ThrowsException<ArgumentNullException>(action);
        }

        // Множення на від’ємне число.
        [TestMethod]
        public void Multiply_Negative_ReversesStep()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.Multiply(-2);

            // Assert
            Assert.AreEqual(-4m, actual.First);
            Assert.AreEqual(-6m, actual.Difference);
        }

        // Множення на нуль.
        [TestMethod]
        public void Multiply_Zero_Zero()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.Multiply(0);

            // Assert
            Assert.AreEqual(0m, actual.First);
            Assert.AreEqual(0m, actual.Difference);
        }

        // Дробовий множник.
        [TestMethod]
        public void Multiply_Fraction_ScalesBoth()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.Multiply(0.5m);

            // Assert
            Assert.AreEqual(1m, actual.First);
            Assert.AreEqual(1.5m, actual.Difference);
        }

        // Додавання додатного числа.
        [TestMethod]
        public void AddNumber_Positive_ShiftsFirst()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.AddNumber(5);

            // Assert
            Assert.AreEqual(7m, actual.First);
            Assert.AreEqual(3m, actual.Difference);
        }

        // Додавання від’ємного числа.
        [TestMethod]
        public void AddNumber_Negative_ShiftsFirst()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.AddNumber(-4);

            // Assert
            Assert.AreEqual(-2m, actual.First);
            Assert.AreEqual(3m, actual.Difference);
        }

        // Додавання нуля.
        [TestMethod]
        public void AddNumber_Zero_Unchanged()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.AddNumber(0);

            // Assert
            Assert.AreEqual(2m, actual.First);
            Assert.AreEqual(3m, actual.Difference);
        }

        // Перший член прогресії.
        [TestMethod]
        public void GetTerm_First_ReturnsFirst()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.GetTerm(1);

            // Assert
            Assert.AreEqual(2m, actual);
        }

        // П’ятий член прогресії.
        [TestMethod]
        public void GetTerm_Fifth_Returns14()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.GetTerm(5);

            // Assert
            Assert.AreEqual(14m, actual);
        }

        // Спадна прогресія.
        [TestMethod]
        public void GetTerm_Decreasing_Negative()
        {
            // Arrange
            var a = new AP(3, -2);

            // Act
            var actual = a.GetTerm(4);

            // Assert
            Assert.AreEqual(-3m, actual);
        }

        // Нульовий номер.
        [TestMethod]
        public void GetTerm_Zero_Throws()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            Action action = () => a.GetTerm(0);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(action);
        }

        // Від’ємний номер.
        [TestMethod]
        public void GetTerm_Negative_Throws()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            Action action = () => a.GetTerm(-1);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(action);
        }

        // Порожня сума.
        [TestMethod]
        public void Sum_Empty_Zero()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.Sum(0);

            // Assert
            Assert.AreEqual(0m, actual);
        }

        // Один доданок.
        [TestMethod]
        public void Sum_One_First()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.Sum(1);

            // Assert
            Assert.AreEqual(2m, actual);
        }

        // Сума п’яти членів.
        [TestMethod]
        public void Sum_Five_Returns40()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.Sum(5);

            // Assert
            Assert.AreEqual(40m, actual);
        }

        // Сума спадної прогресії.
        [TestMethod]
        public void Sum_Decreasing_Returns4()
        {
            // Arrange
            var a = new AP(4, -2);

            // Act
            var actual = a.Sum(4);

            // Assert
            Assert.AreEqual(4m, actual);
        }

        // Від’ємна кількість членів.
        [TestMethod]
        public void Sum_Negative_Throws()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            Action action = () => a.Sum(-1);

            // Assert
            Assert.ThrowsException<ArgumentOutOfRangeException>(action);
        }

        // Порівняння з копією.
        [TestMethod]
        public void Equals_Copy_True()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.Equals(new AP(a));

            // Assert
            Assert.AreEqual(true, actual);
        }

        // Різні перші члени.
        [TestMethod]
        public void Equals_OtherFirst_False()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.Equals(new AP(1, 3));

            // Assert
            Assert.AreEqual(false, actual);
        }

        // Різні різниці прогресій.
        [TestMethod]
        public void Equals_OtherStep_False()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.Equals(new AP(2, 4));

            // Assert
            Assert.AreEqual(false, actual);
        }

        // Порівняння з null.
        [TestMethod]
        public void Equals_Null_False()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.Equals(null);

            // Assert
            Assert.AreEqual(false, actual);
        }

        // Порівняння з іншим типом.
        [TestMethod]
        public void Equals_OtherType_False()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.Equals(2);

            // Assert
            Assert.AreEqual(false, actual);
        }

        // Однакові хеш-коди копій.
        [TestMethod]
        public void GetHashCode_Copy_SameHash()
        {
            // Arrange
            var a = new AP(2, 3);

            // Act
            var actual = a.GetHashCode();

            // Assert
            Assert.AreEqual(new AP(a).GetHashCode(), actual);
        }

        // Формат дробового числа.
        [TestMethod]
        public void ToString_Fraction_Invariant()
        {
            // Arrange
            var a = new AP(1.5m, -2);

            // Act
            var actual = a.ToString();

            // Assert
            Assert.AreEqual("a1 = 1.5, d = -2", actual);
        }

        // Конструктор без параметрів.
        [TestMethod]
        public void ToString_Default_Zero()
        {
            // Arrange
            var a = new AP();

            // Act
            var actual = a.ToString();

            // Assert
            Assert.AreEqual("a1 = 0, d = 0", actual);
        }

        // Стала прогресія з числа.
        [TestMethod]
        public void GetTerm_Conversion_Constant()
        {
            // Arrange
            var a = new AP(7);

            // Act
            var actual = a.GetTerm(8);

            // Assert
            Assert.AreEqual(7m, actual);
        }

        // Вихід за межі decimal.
        [TestMethod]
        public void Multiply_TooLarge_Throws()
        {
            // Arrange
            var a = new AP(decimal.MaxValue, 1);

            // Act
            Action action = () => a.Multiply(2);

            // Assert
            Assert.ThrowsException<OverflowException>(action);
        }
    }
}
