
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Globalization;

namespace CalcLibrary
{
    public interface ICalc
    {
        string Display { get; }
        IRelayCommand<string> SetCharCommand { get; }
        IRelayCommand<string> RecallHistoryCommand { get; }
        ObservableCollection<string> HistoryList { get; }
        ObservableCollection<MemoryItem> MemoryList { get; }
    }

    public partial class Calc : ObservableObject, ICalc
    {
        private string? _operation;
        private double? _firstOperand;
        private double? _lastOperand;
        private string? _lastOperation;

        private bool _startNewEntry = true;
        private MemoryItem? _selectedMemory;

        [ObservableProperty]
        private string _display = "0";

        public ObservableCollection<string> HistoryList { get; } = new();
        public ObservableCollection<MemoryItem> MemoryList { get; } = new();

        private double CurrentValue
        {
            get
            {
                double.TryParse(
                    Display,
                    NumberStyles.Float,
                    CultureInfo.GetCultureInfo("ru-RU"),
                    out double value);

                return value;
            }
        }

        private string Format(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                return "ERROR";

            return value.ToString("G15", CultureInfo.GetCultureInfo("ru-RU"));
        }

        [RelayCommand(CanExecute = nameof(CanExecuteChar))]
        private void SetChar(string someChar)
        {
            if (string.IsNullOrEmpty(someChar))
                return;

            if (someChar == "C")
            {
                ClearAll();
                return;
            }

            if (someChar == "CE")
            {
                Display = "0";
                _startNewEntry = true;
                return;
            }

            if (someChar == "⌫")
            {
                Backspace();
                return;
            }

            if (someChar == "MC")
            {
                MemoryList.Clear();
                _selectedMemory = null;
                return;
            }

            if (someChar == "MR")
            {
                RecallMemory();
                return;
            }

            if (someChar == "MS")
            {
                StoreMemory(CurrentValue);
                _startNewEntry = true;
                return;
            }

            if (someChar == "M+")
            {
                ChangeMemory(CurrentValue);
                _startNewEntry = true;
                return;
            }

            if (someChar == "M-")
            {
                ChangeMemory(-CurrentValue);
                _startNewEntry = true;
                return;
            }

            if (someChar == "±")
            {
                Display = Format(-CurrentValue);
                _startNewEntry = true;
                return;
            }

            if (someChar == ".")
            {
                AddDecimalSeparator();
                return;
            }

            if ("0123456789".Contains(someChar))
            {
                AddDigit(someChar);
                return;
            }

            if (someChar == "√")
            {
                if (CurrentValue < 0)
                {
                    Display = "ERROR";
                    _startNewEntry = true;
                    return;
                }

                Display = Format(Math.Sqrt(CurrentValue));
                _startNewEntry = true;
                return;
            }

            if (someChar == "x²")
            {
                Display = Format(CurrentValue * CurrentValue);
                _startNewEntry = true;
                return;
            }

            if (someChar == "1/x")
            {
                if (CurrentValue == 0)
                {
                    Display = "ERROR";
                    _startNewEntry = true;
                    return;
                }

                Display = Format(1 / CurrentValue);
                _startNewEntry = true;
                return;
            }

            if (someChar == "%")
            {
                ApplyPercent();
                return;
            }

            if (someChar == "+" || someChar == "-" ||
                someChar == "*" || someChar == "/")
            {
                SetOperation(someChar);
                return;
            }

            if (someChar == "=")
            {
                Calculate();
            }
        }

        private void AddDigit(string digit)
        {
            if (Display == "ERROR")
                ClearAll();

            if (_startNewEntry)
            {
                Display = digit;
                _startNewEntry = false;
            }
            else if (Display == "0")
            {
                Display = digit;
            }
            else if (Display.Length < 16)
            {
                Display += digit;
            }
        }

        [RelayCommand(CanExecute = nameof(CanExecuteCommand))]
        private void AddDecimalSeparator()
        {
            if (Display == "ERROR")
                ClearAll();

            string separator =
                CultureInfo.GetCultureInfo("ru-RU").NumberFormat.NumberDecimalSeparator;

            if (_startNewEntry)
            {
                Display = "0" + separator;
                _startNewEntry = false;
            }
            else if (!Display.Contains(separator))
            {
                Display += separator;
            }
        }

        [RelayCommand(CanExecute = nameof(CanExecuteCommand))]
        private void SetOperation(string operation)
        {
            if (Display == "ERROR")
                return;

            if (_operation != null && !_startNewEntry)
                Calculate();

            _firstOperand = CurrentValue;
            _operation = operation;
            _startNewEntry = true;
        }

        [RelayCommand(CanExecute = nameof(CanExecuteCommand))]
        private void Calculate()
        {
            string? operation;
            double firstOperand;
            double secondOperand;

            if (_operation != null && _firstOperand != null)
            {
                operation = _operation;
                firstOperand = _firstOperand.Value;
                secondOperand = CurrentValue;
            }
            else if (_lastOperation != null && _lastOperand != null)
            {
                operation = _lastOperation;
                firstOperand = CurrentValue;
                secondOperand = _lastOperand.Value;
            }
            else
            {
                return;
            }

            double result;

            switch (operation)
            {
                case "+":
                    result = firstOperand + secondOperand;
                    break;

                case "-":
                    result = firstOperand - secondOperand;
                    break;

                case "*":
                    result = firstOperand * secondOperand;
                    break;

                case "/":
                    if (secondOperand == 0)
                    {
                        Display = "ERROR";
                        ResetOperation();
                        _startNewEntry = true;
                        return;
                    }

                    result = firstOperand / secondOperand;
                    break;

                default:
                    return;
            }

            if (double.IsNaN(result) || double.IsInfinity(result))
            {
                Display = "ERROR";
                ResetOperation();
                _startNewEntry = true;
                return;
            }

            _lastOperand = secondOperand;
            _lastOperation = operation;

            Display = Format(result);
            HistoryList.Add(Display);

            _firstOperand = result;
            _operation = null;
            _startNewEntry = true;
        }

        private void ApplyPercent()
        {
            double value = CurrentValue;

            if (_firstOperand != null && _operation != null)
            {
                value = _operation == "+" || _operation == "-"
                    ? _firstOperand.Value * value / 100
                    : value / 100;
            }
            else
            {
                value /= 100;
            }

            Display = Format(value);
            _startNewEntry = true;
        }

        private void Backspace()
        {
            if (_startNewEntry || Display == "ERROR")
            {
                Display = "0";
                _startNewEntry = false;
                return;
            }

            if (Display.Length <= 1 ||
                (Display.Length == 2 && Display.StartsWith("-")))
            {
                Display = "0";
            }
            else
            {
                Display = Display[..^1];
            }
        }

        [RelayCommand(CanExecute = nameof(CanExecuteCommand))]
        private void StoreMemory(double value)
        {
            if (Display == "ERROR")
                return;

            var item = new MemoryItem(value.ToString());
            MemoryList.Insert(0, item);
            _selectedMemory = item;
        }

        [RelayCommand(CanExecute = nameof(CanExecuteCommand))]
        private void ChangeMemory(double value)
        {
            if (_selectedMemory == null)
            {
                StoreMemory(value);
                return;
            }

            double memoryValue = double.Parse(
                _selectedMemory.Value,
                CultureInfo.GetCultureInfo("ru-RU"));

            _selectedMemory.Value = Format(value + memoryValue);
        }

        [RelayCommand(CanExecute = nameof(CanExecuteCommand))]
        private void RecallMemory()
        {
            string? value = _selectedMemory?.Value ?? MemoryList.FirstOrDefault()?.Value;

            if (value == null)
                return;

            Display = value;
            _startNewEntry = true;
        }

        [RelayCommand(CanExecute = nameof(CanExecuteCommand))]
        private void SelectMemoryItem(Guid id)
        {
            var item = MemoryList.FirstOrDefault(x => x.Id == id);
            _selectedMemory = item;
            RecallMemory();
        }

        [RelayCommand(CanExecute = nameof(CanExecuteCommand))]
        private void ClearMemoryItem(Guid id)
        {
            var item = MemoryList.FirstOrDefault(x => x.Id == id);
            if (item == null)
                return;
            MemoryList.Remove(item);
            if (_selectedMemory == item)
                _selectedMemory = null;
        }

        [RelayCommand(CanExecute = nameof(CanExecuteCommand))]
        private void AddToMemoryItem(Guid id)
        {
            var item = MemoryList.FirstOrDefault(x => x.Id == id);
            if (item == null)
                return;

            double memoryValue = double.Parse(item.Value,
                CultureInfo.GetCultureInfo("ru-RU"));

            item.Value = Format(memoryValue + CurrentValue);
        }

        [RelayCommand(CanExecute = nameof(CanExecuteCommand))]
        private void SubFromMemoryItem(Guid id)
        {
            var item = MemoryList.FirstOrDefault(x => x.Id == id);
            if (item == null)
                return;

            double memoryValue = double.Parse(item.Value,
                CultureInfo.GetCultureInfo("ru-RU"));

            item.Value = Format(memoryValue - CurrentValue);
        }

        [RelayCommand(CanExecute = nameof(CanExecuteCommand))]
        private void RecallHistory(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return;

            Display = value;

            _firstOperand = null;
            _operation = null;
            _lastOperand = null;
            _lastOperation = null;

            _startNewEntry = true;
        }

        private void ClearAll()
        {
            Display = "0";
            _firstOperand = null;
            _lastOperand = null;
            _lastOperation = null;
            _operation = null;
            _startNewEntry = true;
        }

        private void ResetOperation()
        {
            _firstOperand = null;
            _lastOperand = null;
            _lastOperation = null;
            _operation = null;
        }

        private bool CanExecuteCommand()
        {
            return (Display != "ERROR");
        }

        private bool CanExecuteChar(string value)
        {
            if (Display != "ERROR")
                return true;

            if (string.IsNullOrEmpty(value))
                return false;

            return value is "C" or "CE" or "⌫" or "MC" or "."
                || (value.Length == 1 && char.IsDigit(value[0]));
        }

        [RelayCommand(CanExecute = nameof(CanExecuteCommand))]
        private void SetOp(string value)
        {
            SetChar(value);
        }
        

        partial void OnDisplayChanged(string value)
        { 
            SetCharCommand.NotifyCanExecuteChanged();
            SetOpCommand.NotifyCanExecuteChanged();
        }
    }
}
