using CalcLibrary;

namespace CalcLibraryTests
{
    [TestClass]
    public class CalcTests
    {
        [TestMethod]
        public void Дисплей_ДолженБыть0_ПриЗапуске()
        {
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
}
