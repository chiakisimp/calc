using CalcLibrary;
using System.Globalization;

namespace CalcLibraryTests;

[TestClass]
public class CalcTests
{
    private static Calc CreateCalc() => new();

    private static void Press(Calc calc, params string[] keys)
    {
        foreach (var key in keys)
            calc.SetCharCommand.Execute(key);
    }

    private static void Enter(Calc calc, string value)
    {
        foreach (var ch in value)
        {
<<<<<<< HEAD
            ICalc calc = new Calc();
            Assert.AreEqual("0", calc.Display);
        }


        [TestMethod]
        public void Дисплей_ДолженИметьЗначение3_ПриНажатии()
        {
            ICalc calc = new Calc();
            calc.SetCharCommand.Execute("3");
            Assert.AreEqual("3", calc.Display);
        }

        [TestMethod]
        public void Дисплей_ДолженСложитьСимволы_ПриДобавлении()
        {
            ICalc calc = new Calc();

            calc.SetCharCommand.Execute("3");
            calc.SetCharCommand.Execute("2");
            Assert.AreEqual("32", calc.Display);
        }

        [TestMethod]
        public void Дисплей_ДолженНеИзменится_ПриОперацииПЛюс()
        {
            ICalc calc = new Calc();

            calc.SetCharCommand.Execute("3");
            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("+");
            Assert.AreEqual("32", calc.Display);
        }

        [TestMethod]
        public void Дисплей_ДолженЗаписатьНовоеЧисло_ПослеОперацииПлюс()
        {
            ICalc calc = new Calc();

            calc.SetCharCommand.Execute("3");
            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("4");
            Assert.AreEqual("14", calc.Display);
        }

        [TestMethod]
        public void Дисплей_ДолженДатьРезультатОперации_ПослеРавно()
        {
            ICalc calc = new Calc();

            calc.SetCharCommand.Execute("3");
            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("4");
            calc.SetCharCommand.Execute("=");
            Assert.AreEqual("46", calc.Display);
        }

        [TestMethod]
        public void Дисплей_ДолженПрибавитьВторойОперандЕщеРазх1_ПослеРавно()
        {
            ICalc calc = new Calc();

            calc.SetCharCommand.Execute("3");
            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("4");
            calc.SetCharCommand.Execute("=");
            calc.SetCharCommand.Execute("=");
            Assert.AreEqual("60", calc.Display);
        }

        [TestMethod]
        public void Дисплей_ДолженПрибавитьВторойОперандЕщеРазх2_ПослеРавно()
        {
            ICalc calc = new Calc();

            calc.SetCharCommand.Execute("3");
            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("4");
            calc.SetCharCommand.Execute("=");
            calc.SetCharCommand.Execute("=");
            calc.SetCharCommand.Execute("=");
            Assert.AreEqual("74", calc.Display);
        }

        [TestMethod]
        public void Дисплей_ДолженСложитьОперанды_ПослеОперацииПлюс()
        {
            ICalc calc = new Calc();

            calc.SetCharCommand.Execute("3");
            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("4");
            calc.SetCharCommand.Execute("+");
            Assert.AreEqual("46", calc.Display);
        }

        [TestMethod]
        public void Дисплей_ДолженЗаписатьНовоеЧисло_ПослеДвухОперацийПлюс()
        {
            ICalc calc = new Calc();

            calc.SetCharCommand.Execute("3");
            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("4");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("5");
            calc.SetCharCommand.Execute("6");
            Assert.AreEqual("56", calc.Display);
        }

        [TestMethod]
        public void Дисплей_ДолженЗаписатьНовоеЧисло_ПослеЗавершеннойОперации()
        {
            ICalc calc = new Calc();

            calc.SetCharCommand.Execute("3");
            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("4");
            calc.SetCharCommand.Execute("=");
            calc.SetCharCommand.Execute("7");
            calc.SetCharCommand.Execute("8");
            Assert.AreEqual("78", calc.Display);
        }

        [TestMethod]
        public void Дисплей_НеДолженМенятьсяПослеЗавершеннойОперации_ПослеЗаписиНовойОперации()
        {
            ICalc calc = new Calc();

            calc.SetCharCommand.Execute("3");
            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("4");
            calc.SetCharCommand.Execute("=");
            calc.SetCharCommand.Execute("7");
            calc.SetCharCommand.Execute("8");
            calc.SetCharCommand.Execute("-");
            Assert.AreEqual("78", calc.Display);
        }

        [TestMethod]
        public void Дисплей_ДолженПослеЗавершеннойОперацииЗаписатьНовоеЧисло_ПослеЗаписиНовойОперацииИНовогоЧисла()
        {
            ICalc calc = new Calc();

            calc.SetCharCommand.Execute("3");
            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("4");
            calc.SetCharCommand.Execute("=");
            calc.SetCharCommand.Execute("7");
            calc.SetCharCommand.Execute("8");
            calc.SetCharCommand.Execute("-");
            calc.SetCharCommand.Execute("9");
            Assert.AreEqual("9", calc.Display);
        }

        [TestMethod]
        public void Дисплей_ДолженПослеЗавершеннойОперацииДатьНовыйРезультат_ПослеНажатияРавно()
        {
            ICalc calc = new Calc();

            calc.SetCharCommand.Execute("3");
            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("4");
            calc.SetCharCommand.Execute("=");
            calc.SetCharCommand.Execute("7");
            calc.SetCharCommand.Execute("8");
            calc.SetCharCommand.Execute("-");
            calc.SetCharCommand.Execute("9");
            calc.SetCharCommand.Execute("=");
            Assert.AreEqual("69", calc.Display);
        }

        [TestMethod]
        public void Дисплей_ДолженСложитьЧислоССобой_ПослеНажатияРавно()
        {
            ICalc calc = new Calc();

            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("=");
            Assert.AreEqual("4", calc.Display);
        }

        [TestMethod]
        public void Дисплей_ДолженПредотвратитьДелениеНаНоль()
        {
            ICalc calc = new Calc();

            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("/");
            calc.SetCharCommand.Execute("0");
            calc.SetCharCommand.Execute("=");
            Assert.AreEqual("ERROR", calc.Display);
        }
        [TestMethod]
        public void Дисплей_ДолженПравильноВывестиРезультатКорня()
        {
            ICalc calc = new Calc();

            calc.SetCharCommand.Execute("4");
            calc.SetCharCommand.Execute("√");
            calc.SetCharCommand.Execute("=");
            Assert.AreEqual("2", calc.Display);
        }
        [TestMethod]
        public void Дисплей_ДолженПравильноВывестиРезультатКорняВОперации()
        {
            ICalc calc = new Calc();

            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("9");
            calc.SetCharCommand.Execute("√");
            calc.SetCharCommand.Execute("=");
            Assert.AreEqual("5", calc.Display);
        }
        [TestMethod]
        public void Дисплей_ДолженПравильноВывестиРезультатКвадрата()
        {
            ICalc calc = new Calc();

            calc.SetCharCommand.Execute("4");
            calc.SetCharCommand.Execute("x²");
            calc.SetCharCommand.Execute("=");
            Assert.AreEqual("16", calc.Display);
        }
        [TestMethod]
        public void Дисплей_ДолженПравильноВывестиРезультатКвадратаВОперации()
        {
            ICalc calc = new Calc();

            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("9");
            calc.SetCharCommand.Execute("x²");
            calc.SetCharCommand.Execute("=");
            Assert.AreEqual("83", calc.Display);
        }
        [TestMethod]
        public void Дисплей_ДолженПравильноВывестиРезультат_ПослеДеления1НаОперанд()
        {
            ICalc calc = new Calc();

            calc.SetCharCommand.Execute("4");
            calc.SetCharCommand.Execute("1/x");
            calc.SetCharCommand.Execute("=");
            Assert.AreEqual("0,25", calc.Display);
        }
        [TestMethod]
        public void Дисплей_ДолженПравильноВывестиРезультат_ПослеДеления1НаОперандВОперации()
        {
            ICalc calc = new Calc();

            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("4");
            calc.SetCharCommand.Execute("1/x");
            calc.SetCharCommand.Execute("=");
            Assert.AreEqual("2,25", calc.Display);
        }


        [TestMethod]
        public void Дисплей_ДолженПравильноВывестиРезультат_ПослеСложенияСПроцентом()
        {
            var calc = new Calc();

            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("0");
            calc.SetCharCommand.Execute("0");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("0");
            calc.SetCharCommand.Execute("%");
            calc.SetCharCommand.Execute("=");

            Assert.AreEqual("220", calc.Display);
        }

        [TestMethod]
        public void Дисплей_ДолженПравильноВывестиРезультат_ПослеИнверсииЧисла()
        {
            var calc = new Calc();

            calc.SetCharCommand.Execute("5");
            calc.SetCharCommand.Execute("±");

            Assert.AreEqual("-5", calc.Display);
        }

        [TestMethod]
        public void Дисплей_ДолженПравильноВывестиРезультат_ПослеСтиранияЦифры()
        {
            var calc = new Calc();

            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("3");
            calc.SetCharCommand.Execute("⌫");

            Assert.AreEqual("12", calc.Display);
        }

        [TestMethod]
        public void Дисплей_ДолженПравильноВывестиРезультат_ПослеОчисткиДисплея()
        {
            var calc = new Calc();

            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("CE");

            Assert.AreEqual("0", calc.Display);
        }

        [TestMethod]
        public void Дисплей_ДолженПравильноВывестиРезультат_ПослеЗагрузкиИзПамяти()
        {
            var calc = new Calc();

            calc.SetCharCommand.Execute("4");
            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("MS");
            calc.SetCharCommand.Execute("C");
            calc.SetCharCommand.Execute("MR");

            Assert.AreEqual("42", calc.Display);
        }

        [TestMethod]
        public void История_ДолжнаСохранятьПолноеВыражение()
        {
            var calc = new Calc();

            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("5");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("5");
            calc.SetCharCommand.Execute("=");

            Assert.HasCount(1, calc.HistoryList);
            Assert.AreEqual("40", calc.HistoryList[0]);
        }

        [TestMethod]
        public void История_ДолжнаСохранятьПовторныеВычисления()
        {
            var calc = new Calc();

            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("5");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("5");
            calc.SetCharCommand.Execute("=");

            calc.SetCharCommand.Execute("=");

            Assert.HasCount(2, calc.HistoryList);
            Assert.AreEqual("40", calc.HistoryList[0]);
            Assert.AreEqual("55", calc.HistoryList[1]);
        }

        [TestMethod]
        public void Память_MS_ДобавляетНесколькоЗначений()
        {
            var calc = new Calc();

            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("0");
            calc.SetCharCommand.Execute("MS");

            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("0");
            calc.SetCharCommand.Execute("MS");

            Assert.HasCount(2, calc.MemoryList);
            Assert.AreEqual("20", calc.MemoryList[0].Value);
            Assert.AreEqual("10", calc.MemoryList[1].Value);
        }

        [TestMethod]
        public void Память_MPlus_ИзменяетВыбранноеЗначение()
        {
            var calc = new Calc();

            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("0");
            calc.SetCharCommand.Execute("MS");

            calc.SetCharCommand.Execute("5");
            calc.SetCharCommand.Execute("M+");

            Assert.AreEqual("15", calc.MemoryList[0].Value);
        }

        [TestMethod]
        public void Память_Minus_ИзменяетВыбранноеЗначение()
        {
            var calc = new Calc();

            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("0");
            calc.SetCharCommand.Execute("MS");

            calc.SetCharCommand.Execute("5");
            calc.SetCharCommand.Execute("M-");

            Assert.AreEqual("15", calc.MemoryList[0].Value);
        }

        [TestMethod]
        public void Память_MC_ОчищаетВсеЗначения()
        {
            var calc = new Calc();

            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("0");
            calc.SetCharCommand.Execute("MS");

            calc.SetCharCommand.Execute("MC");

            Assert.IsEmpty(calc.MemoryList);
        }

        [TestMethod]
        public void История_НажатиеНаРезультатВосстанавливаетЕго()
        {
            var calc = new Calc();

            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("5");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("5");
            calc.SetCharCommand.Execute("=");

            calc.RecallHistoryCommand.Execute("40");

            Assert.AreEqual("40", calc.Display);
        }

        [TestMethod]
        public void Память_ДолжнаВосстановитьВыбранноеЗначение()
        {
            var calc = new Calc();

            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("0");
            calc.SetCharCommand.Execute("MS");

            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("0");
            calc.SetCharCommand.Execute("MS");

            calc.SelectMemoryItemCommand.Execute(calc.MemoryList[1].Id);

            Assert.AreEqual("10", calc.Display);
        }

        [TestMethod]
        public void Память_ДолжнаУдалитьВыбранноеЗначение()
        {
            var calc = new Calc();

            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("0");
            calc.SetCharCommand.Execute("MS");

            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("0");
            calc.SetCharCommand.Execute("MS");

            calc.ClearMemoryItemCommand.Execute(calc.MemoryList[0].Id);

            Assert.HasCount(1, calc.MemoryList);
            Assert.AreEqual("10", calc.MemoryList[0].Value);
        }

        [TestMethod]
        public void Память_MCНеДолжнаОчищатьИсторию()
        {
            var calc = new Calc();

            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("3");
            calc.SetCharCommand.Execute("=");

            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("0");
            calc.SetCharCommand.Execute("MS");

            calc.SetCharCommand.Execute("MC");

            Assert.IsEmpty(calc.MemoryList);
            Assert.HasCount(1, calc.HistoryList);
            Assert.AreEqual("5", calc.HistoryList[0]);
        }

        [TestMethod]
        public void Очистка_CНеДолжнаУдалятьПамять()
        {
            var calc = new Calc();

            calc.SetCharCommand.Execute("4");
            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("MS");

            calc.SetCharCommand.Execute("C");

            Assert.AreEqual("0", calc.Display);
            Assert.HasCount(1, calc.MemoryList);
            Assert.AreEqual("42", calc.MemoryList[0].Value);
        }

        [TestMethod]
        public void История_ПослеВосстановленияРезультатаДолжнаПозволятьНовыйВвод()
        {
            var calc = new Calc();

            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("5");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("5");
            calc.SetCharCommand.Execute("=");

            calc.RecallHistoryCommand.Execute("40");

            calc.SetCharCommand.Execute("7");

            Assert.AreEqual("7", calc.Display);
        }

        [TestMethod]
        public void История_ПослеВосстановленияРезультатаДолжнаСбрасыватьПредыдущуюОперацию()
        {
            var calc = new Calc();

            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("5");
            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("5");
            calc.SetCharCommand.Execute("=");

            calc.RecallHistoryCommand.Execute("40");

            calc.SetCharCommand.Execute("+");
            calc.SetCharCommand.Execute("2");
            calc.SetCharCommand.Execute("=");

            Assert.AreEqual("42", calc.Display);
=======
            if (ch == ',' || ch == '.')
                calc.SetCharCommand.Execute(".");
            else if (ch == '-')
                calc.SetCharCommand.Execute("±");
            else
                calc.SetCharCommand.Execute(ch.ToString());
>>>>>>> 82609302c715f073eb3a865c35544151cbf6b37e
        }
        [TestMethod]
        public void Память_ЗначениеERRORНеДолжноПопадатьВПамять()
        {
            var calc = new Calc();

            calc.SetCharCommand.Execute("1");
            calc.SetCharCommand.Execute("/");
            calc.SetCharCommand.Execute("0");
            calc.SetCharCommand.Execute("MS");

            Assert.HasCount(0, calc.MemoryList);
        }
    }

    [TestMethod]
    public void Display_IsZero_OnStartup()
    {
        ICalc calc = CreateCalc();
        Assert.AreEqual("0", calc.Display);
    }

    [TestMethod]
    public void DigitInput_AppendsDigits()
    {
        var calc = CreateCalc();
        Press(calc, "3", "2");
        Assert.AreEqual("32", calc.Display);
    }

    [TestMethod]
    public void DigitInput_ReplacesDisplayAfterOperation()
    {
        var calc = CreateCalc();
        Press(calc, "3", "2", "+", "1", "4");
        Assert.AreEqual("14", calc.Display);
    }

    [DataTestMethod]
    [DataRow("2", "+", "3", "5")]
    [DataRow("9", "-", "4", "5")]
    [DataRow("6", "*", "7", "42")]
    [DataRow("8", "/", "2", "4")]
    public void BinaryOperations_CalculateCorrectly(string left, string operation, string right, string expected)
    {
        var calc = CreateCalc();
        Enter(calc, left);
        Press(calc, operation);
        Enter(calc, right);
        Press(calc, "=");
        Assert.AreEqual(expected, calc.Display);
    }

    [TestMethod]
    public void DivisionByZero_ShowsError()
    {
        var calc = CreateCalc();
        Press(calc, "2", "/", "0", "=");
        Assert.AreEqual("ERROR", calc.Display);
    }

    [TestMethod]
    public void Equals_RepeatsLastOperation()
    {
        var calc = CreateCalc();
        Press(calc, "3", "2", "+", "1", "4", "=", "=");
        Assert.AreEqual("60", calc.Display);
    }

    [TestMethod]
    public void ChainedOperations_CalculatePreviousOperation()
    {
        var calc = CreateCalc();
        Press(calc, "3", "2", "+", "1", "4", "+");
        Assert.AreEqual("46", calc.Display);
    }

    [TestMethod]
    public void DecimalSeparator_UsesRussianCulture()
    {
        var calc = CreateCalc();
        Press(calc, "1", "2", ".", "5", "+", "2", "=");
        Assert.AreEqual("14,5", calc.Display);
    }

    [TestMethod]
    public void DecimalSeparator_CannotBeEnteredTwice()
    {
        var calc = CreateCalc();
        Press(calc, "1", ".", "2", ".", "3");
        Assert.AreEqual("1,23", calc.Display);
    }

    [TestMethod]
    public void ClearEntry_ResetsDisplayOnly()
    {
        var calc = CreateCalc();
        Press(calc, "1", "2", "CE");
        Assert.AreEqual("0", calc.Display);
    }

    [TestMethod]
    public void ClearAll_ResetsDisplayAndOperationButKeepsMemory()
    {
        var calc = CreateCalc();
        Press(calc, "4", "2", "MS", "C");
        Assert.AreEqual("0", calc.Display);
        Assert.AreEqual(1, calc.MemoryList.Count);
        Assert.AreEqual("42", calc.MemoryList[0].Value);
    }

    [TestMethod]
    public void Backspace_RemovesLastDigit()
    {
        var calc = CreateCalc();
        Press(calc, "1", "2", "3", "⌫");
        Assert.AreEqual("12", calc.Display);
    }

    [TestMethod]
    public void SignChange_NegatesNumber()
    {
        var calc = CreateCalc();
        Press(calc, "5", "±");
        Assert.AreEqual("-5", calc.Display);
    }

    [TestMethod]
    public void SquareRoot_ReturnsRoot()
    {
        var calc = CreateCalc();
        Press(calc, "9", "√");
        Assert.AreEqual("3", calc.Display);
    }

    [TestMethod]
    public void SquareRootOfNegative_ShowsError()
    {
        var calc = CreateCalc();
        Press(calc, "5", "±", "√");
        Assert.AreEqual("ERROR", calc.Display);
    }

    [TestMethod]
    public void Square_ReturnsSquaredValue()
    {
        var calc = CreateCalc();
        Press(calc, "4", "x²");
        Assert.AreEqual("16", calc.Display);
    }

    [TestMethod]
    public void Reciprocal_ReturnsOneDividedByValue()
    {
        var calc = CreateCalc();
        Press(calc, "4", "1/x");
        Assert.AreEqual("0,25", calc.Display);
    }

    [TestMethod]
    public void ReciprocalOfZero_ShowsError()
    {
        var calc = CreateCalc();
        Press(calc, "1/x");
        Assert.AreEqual("ERROR", calc.Display);
    }

    [TestMethod]
    public void Percent_AddsPercentageOfFirstOperand()
    {
        var calc = CreateCalc();
        Press(calc, "2", "0", "0", "+", "1", "0", "%", "=");
        Assert.AreEqual("220", calc.Display);
    }

    [TestMethod]
    public void History_AddsResultAfterSuccessfulCalculation()
    {
        var calc = CreateCalc();
        Press(calc, "2", "5", "+", "1", "5", "=");
        Assert.AreEqual(1, calc.HistoryList.Count);
        Assert.AreEqual("40", calc.HistoryList[0]);
    }

    [TestMethod]
    public void History_StoresRepeatedEqualsResults()
    {
        var calc = CreateCalc();
        Press(calc, "2", "5", "+", "1", "5", "=", "=");
        CollectionAssert.AreEqual(new[] { "40", "55" }, calc.HistoryList.ToArray());
    }

    [TestMethod]
    public void History_RecallRestoresResultAndResetsPendingOperation()
    {
        var calc = CreateCalc();
        Press(calc, "2", "5", "+", "1", "5", "=");
        calc.RecallHistoryCommand.Execute("40");
        Press(calc, "+", "2", "=");
        Assert.AreEqual("42", calc.Display);
    }

    [TestMethod]
    public void History_RecallIgnoresNullOrWhitespace()
    {
        var calc = CreateCalc();
        calc.RecallHistoryCommand.Execute(" ");
        Assert.AreEqual("0", calc.Display);
    }

    [TestMethod]
    public void MemoryStore_AddsNewestItemAtBeginning()
    {
        var calc = CreateCalc();
        Press(calc, "1", "0", "MS", "2", "0", "MS");
        Assert.AreEqual(2, calc.MemoryList.Count);
        Assert.AreEqual("20", calc.MemoryList[0].Value);
        Assert.AreEqual("10", calc.MemoryList[1].Value);
    }

    [TestMethod]
    public void MemoryRecall_RestoresSelectedItem()
    {
        var calc = CreateCalc();
        Press(calc, "1", "0", "MS", "2", "0", "MS");
        calc.SelectMemoryCommand.Execute(calc.MemoryList[1].Id);
        Assert.AreEqual("10", calc.Display);
    }

    [TestMethod]
    public void MemoryRecall_RestoresMostRecentItemWhenNothingSelected()
    {
        var calc = CreateCalc();
        Press(calc, "1", "0", "MS", "2", "0", "MS", "C", "MR");
        Assert.AreEqual("20", calc.Display);
    }

    [TestMethod]
    public void MemoryPlus_AddsDisplayToSelectedMemoryItem()
    {
        var calc = CreateCalc();
        Press(calc, "1", "0", "MS", "5", "M+");
        Assert.AreEqual("15", calc.MemoryList[0].Value);
    }

    [TestMethod]
    public void MemoryMinus_SubtractsDisplayFromSelectedMemoryItem()
    {
        var calc = CreateCalc();
        Press(calc, "2", "0", "MS", "5", "M-");
        Assert.AreEqual("15", calc.MemoryList[0].Value);
    }

    [TestMethod]
    public void MemoryPlusWithoutSelection_CreatesMemoryItem()
    {
        var calc = CreateCalc();
        Press(calc, "5", "M+");
        Assert.AreEqual(1, calc.MemoryList.Count);
        Assert.AreEqual("5", calc.MemoryList[0].Value);
    }

    [TestMethod]
    public void MemoryMinusWithoutSelection_CreatesNegativeMemoryItem()
    {
        var calc = CreateCalc();
        Press(calc, "5", "M-");
        Assert.AreEqual("-5", calc.MemoryList[0].Value);
    }

    [TestMethod]
    public void MemoryItemCommands_AddAndSubtractById()
    {
        var calc = CreateCalc();
        Press(calc, "1", "0", "MS");
        var id = calc.MemoryList[0].Id;

        Press(calc, "5");
        calc.AddToMemoryItemCommand.Execute(id);
        Assert.AreEqual("15", calc.MemoryList[0].Value);

        Press(calc, "2");
        calc.SubFromMemoryItemCommand.Execute(id);
        Assert.AreEqual("13", calc.MemoryList[0].Value);
    }

    [TestMethod]
    public void ClearMemoryItem_RemovesOnlyRequestedItem()
    {
        var calc = CreateCalc();
        Press(calc, "1", "0", "MS", "2", "0", "MS");
        var idToRemove = calc.MemoryList[0].Id;

        calc.ClearMemoryItemCommand.Execute(idToRemove);

        Assert.AreEqual(1, calc.MemoryList.Count);
        Assert.AreEqual("10", calc.MemoryList[0].Value);
    }

    [TestMethod]
    public void ClearMemoryItem_ClearsSelectionWhenSelectedItemIsRemoved()
    {
        var calc = CreateCalc();
        Press(calc, "1", "0", "MS");
        var id = calc.MemoryList[0].Id;
        calc.SelectMemoryCommand.Execute(id);
        calc.ClearMemoryItemCommand.Execute(id);

        Press(calc, "5", "M+");

        Assert.AreEqual(1, calc.MemoryList.Count);
        Assert.AreEqual("5", calc.MemoryList[0].Value);
    }

    [TestMethod]
    public void ClearAllMemory_DoesNotClearHistory()
    {
        var calc = CreateCalc();
        Press(calc, "2", "+", "3", "=", "1", "0", "MS", "MC");

        Assert.AreEqual(0, calc.MemoryList.Count);
        Assert.AreEqual(1, calc.HistoryList.Count);
        Assert.AreEqual("5", calc.HistoryList[0]);
    }

    [TestMethod]
    public void MemoryAndHistoryItems_HaveUniqueIds()
    {
        var calc = CreateCalc();
        Press(calc, "1", "MS", "1", "MS");

        Assert.AreNotEqual(calc.MemoryList[0].Id, calc.MemoryList[1].Id);
    }
}
