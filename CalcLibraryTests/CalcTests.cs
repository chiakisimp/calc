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
    }
}
