
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace CalcLibrary
{
    public interface ICalc
    {
        string Display { get; }
        IRelayCommand<string> SetCharCommand { get; }
        ObservableCollection<string> HistoryList { get; }
        ObservableCollection<string> MemoryList { get; }
    }

    public partial class Calc : ObservableObject, ICalc
    {
        private string? _operation = null;
        private string? _prevsomeChar = null;
        private double? _firstOperand = null;
        private double? _secondOperand = null;

        [ObservableProperty]
        private string _display = "0";

        public ObservableCollection<string> HistoryList { get; } = new ObservableCollection<string>();
        public ObservableCollection<string> MemoryList { get; } = new ObservableCollection<string>();

        [RelayCommand]
        private void SetChar(string someChar)
        {
            switch (someChar)
            {

                case "0":
                case "1":
                case "2":
                case "3":
                case "4":
                case "5":
                case "6":
                case "7":
                case "8":
                case "9":
                    if (Display == "ERROR")
                    {
                        Display = "0";
                        _firstOperand = null;
                        _secondOperand = null;
                        _operation = null;
                    }

                    if (_operation != null && _firstOperand == null)
                    {
                        _firstOperand = Convert.ToDouble(Display);
                        Display = "0";
                    }

                    if (Display == "0" || _prevsomeChar == "=")
                    {
                        Display = someChar.ToString();
                    }
                    else
                    {
                        Display += someChar.ToString();
                    }
                    break;
                case "+":
                case "-":
                case "*":
                case "/":
                    if (_operation != null && _firstOperand != null && _secondOperand == null)
                    {
                        SetChar("=");
                    }
                    _firstOperand = null;
                    _secondOperand = null;
                    _operation = someChar;
                    break;
                case "√":
                    _secondOperand = Math.Sqrt(Convert.ToDouble(Display));
                    break;
                case "x²":
                    _secondOperand = Math.Pow(Convert.ToDouble(Display), 2);
                    break;
                case "1/x":
                    _secondOperand = 1 / Convert.ToDouble(Display);
                    break;


                case "=":
                    double? result = null;

                    if (_secondOperand == null)
                    {
                        _secondOperand = Convert.ToDouble(Display);
                    }
                    if (_operation != null && _firstOperand == null)
                    {
                        _firstOperand = Convert.ToDouble(Display);
                    }
                    switch (_operation)
                    {
                        case "+":
                            result = _firstOperand + _secondOperand;
                            break;
                        case "*":
                            result = _firstOperand * _secondOperand;
                            break;
                        case "-":
                            result = _firstOperand - _secondOperand;
                            break;
                        case "/":
                            if (_secondOperand > 0.0000001 || _secondOperand < -0.0000001)
                            {

                                result = _firstOperand / _secondOperand;
                            }
                            else
                            {
                                result = null;
                            }
                            break;
                        default:
                            result = _secondOperand;
                            break;

                    }

                    if (result == null)
                    {
                        Display = "ERROR";
                    }
                    else
                    {
                        Display = result.ToString();
                        HistoryList.Add(Display);
                        _firstOperand = result;
                    }
                    break;


                default:
                    break;
            }
            _prevsomeChar = someChar;
        }
    }
}