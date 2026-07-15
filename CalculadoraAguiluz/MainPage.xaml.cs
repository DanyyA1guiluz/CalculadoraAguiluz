using System;
using Microsoft.Maui.Controls;

namespace CalculadoraAguiluz
{
    public partial class MainPage : ContentPage
    {
        private string _currentInput = "0";
        private double _storedValue = 0;
        private string _pendingOperator = "";
        private bool _shouldResetInput = false;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnDigitClicked(object sender, EventArgs e)
        {
            var digit = ((Button)sender).Text;

            if (_currentInput == "0" || _shouldResetInput)
            {
                _currentInput = digit;
                _shouldResetInput = false;
            }
            else
            {
                _currentInput += digit;
            }

            ResultLabel.Text = _currentInput;
        }

        private void OnOperatorClicked(object sender, EventArgs e)
        {
            _storedValue = double.Parse(_currentInput);
            _pendingOperator = ((Button)sender).Text;
            _shouldResetInput = true;
        }

        private void OnEqualsClicked(object sender, EventArgs e)
        {
            double currentValue = double.Parse(_currentInput);
            double result = _pendingOperator switch
            {
                "+" => _storedValue + currentValue,
                "-" => _storedValue - currentValue,
                "*" => _storedValue * currentValue,
                "/" => currentValue != 0 ? _storedValue / currentValue : 0,
                _ => currentValue
            };

            _currentInput = result.ToString();
            ResultLabel.Text = _currentInput;
            _shouldResetInput = true;
        }

        private void OnClearClicked(object sender, EventArgs e)
        {
            _currentInput = "0";
            _storedValue = 0;
            _pendingOperator = "";
            ResultLabel.Text = _currentInput;
        }
    }
}
