using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;

namespace SciCalc.ViewModels
{
    internal partial class CalculatorPageViewModel : ObservableObject
    {
        [ObservableProperty]
        private string inputText = string.Empty;

        [ObservableProperty]
        private string calculatedResult = "0";

        private bool isSciOpWaiting = false;

        // -------------------- Reset --------------------
        [RelayCommand]
        private void Reset()
        {
            CalculatedResult = "0";
            InputText = string.Empty;
            isSciOpWaiting = false;
        }

        // -------------------- Calculate --------------------
        [RelayCommand]
        private void Calculate()
        {
            if (string.IsNullOrWhiteSpace(InputText))
                return;

            if (isSciOpWaiting)
            {
                InputText += ")";
                isSciOpWaiting = false;
            }

            try
            {
                // Tavalised tehete arvutused ainult NCalc-iga
                var inputString = NormalizeInputString();
                var expression = new NCalc.Expression(inputString);
                var result = expression.Evaluate();

                CalculatedResult = result?.ToString() ?? "0";
            }
            catch
            {
                CalculatedResult = "Error";
            }
        }

        // -------------------- Normalize Input --------------------
        private string NormalizeInputString()
        {
            var _opMapper = new Dictionary<string, string>
            {
                {"×", "*"},
                {"÷", "/"},
                {"POW", "Pow"}
            };

            var retString = InputText;

            foreach (var key in _opMapper.Keys)
                retString = retString.Replace(key, _opMapper[key]);

            return retString;
        }

        // -------------------- Backspace --------------------
        [RelayCommand]
        private void Backspace()
        {
            if (!string.IsNullOrEmpty(InputText))
                InputText = InputText.Substring(0, InputText.Length - 1);
        }

        // -------------------- Number Input --------------------
        [RelayCommand]
        private void NumberInput(string key)
        {
            InputText += key;
        }

        // -------------------- Math Operator --------------------
        [RelayCommand]
        private void MathOperator(string? op)
        {
            if (string.IsNullOrEmpty(op))
                return;

            if (isSciOpWaiting)
            {
                InputText += ")";
                isSciOpWaiting = false;
            }

            InputText += $" {op} ";
        }

        // -------------------- Region Operator --------------------
        [RelayCommand]
        private void RegionOperator(string? op)
        {
            if (string.IsNullOrEmpty(op))
                return;

            if (isSciOpWaiting)
            {
                InputText += ")";
                isSciOpWaiting = false;
            }

            InputText += op;
        }

        // -------------------- Scientific Operator --------------------
        [RelayCommand]
        private void ScientificOperator(string? op)
        {
            if (string.IsNullOrEmpty(op) || string.IsNullOrWhiteSpace(InputText))
                return;

            if (!double.TryParse(InputText, out double value))
                return;

            double result = op.ToUpper() switch
            {
                "SIN" => Math.Sin(DegreesToRadians(value)),
                "COS" => Math.Cos(DegreesToRadians(value)),
                "TAN" => Math.Tan(DegreesToRadians(value)),
                "ASIN" => Math.Asin(value),
                "ACOS" => Math.Acos(value),
                "ATAN" => Math.Atan(value),
                "LOG" => Math.Log(value),
                "LOG10" => Math.Log10(value),
                "EXP" => Math.Exp(value),
                "SQRT" => Math.Sqrt(value),
                "ABS" => Math.Abs(value),
                "FACT" => Factorial(value),
                _ => value
            };

            CalculatedResult = result.ToString();
            InputText = CalculatedResult;
        }

        // -------------------- Helper: Degrees to Radians --------------------
        private double DegreesToRadians(double degrees) => degrees * Math.PI / 180.0;

        // -------------------- Helper: Factorial --------------------
        private double Factorial(double n)
        {
            if (n < 0) return double.NaN;
            if (n == 0) return 1;

            double fact = 1;
            for (int i = 1; i <= (int)n; i++)
                fact *= i;
            return fact;
        }
    }
}
