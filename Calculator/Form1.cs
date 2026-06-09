namespace Calculator
{
    public enum Operation
    {
        None,
        Addition,
        Substraction,
        Division,
        Multiplication,
    }

    public partial class Calculator : Form
    {
        private string _firstValue;
        private Operation _currentOperation = Operation.None;
        private string _secondValue;
        private bool _isTheResultOnTheScreen = false;

        public Calculator()
        {
            InitializeComponent();
            textBox.Text = "0";
        }

        private void OnBtnNumberClick(object sender, EventArgs e)
        {
            var clickedValue = (sender as Button).Text;

            if (textBox.Text == "0" && clickedValue != ",")
            {
                textBox.Text = string.Empty;
            }
            else
                textBox.Text += clickedValue;

            if(_currentOperation != Operation.None)
                _secondValue += clickedValue;
            else
                SetOperationBtnState(true);

            if (_isTheResultOnTheScreen)
            {
                _isTheResultOnTheScreen = false;
                textBox.Text = string.Empty;

                if (clickedValue == ",")
                {
                    clickedValue = "0,";
                }
            }
        }

        private void OnBtnOperationClick(object sender, EventArgs e)
        {
            _firstValue = textBox.Text;

            var operation = (sender as Button).Text;

            _currentOperation = operation switch
            {
                "+" => Operation.Addition,
                "-" => Operation.Substraction,
                "/" => Operation.Division,
                "*" => Operation.Multiplication,
                _ => Operation.None
            };

            textBox.Text += operation;

            if (_isTheResultOnTheScreen)
                _isTheResultOnTheScreen = false; 
            
            SetOperationBtnState(false);
            SetResultBtnState(true);
        }

        private void OnBtnResultClick(object sender, EventArgs e)
        {
            if (_currentOperation == Operation.None)
                return;
            var firstNumber = double.Parse(_firstValue);
            var secondNumber = double.Parse(_secondValue);

            var result = Calculate(firstNumber, secondNumber);
            textBox.Text = result.ToString();
            _secondValue = string.Empty;
            _currentOperation = Operation.None;
            _isTheResultOnTheScreen = true;
            SetResultBtnState(true);
        }

        private void OnBtnClearClick(object sender, EventArgs e)
        {
            textBox.Text = "0";
            _firstValue = string.Empty;
            _secondValue = string.Empty;
            _currentOperation = Operation.None;

        }

        private double Calculate(double firstNumber, double secondNumber)
        {
            switch (_currentOperation)
            {
                case Operation.None:
                    return firstNumber;
                 
                case Operation.Addition:
                    return firstNumber + secondNumber;
                case Operation.Substraction:
                    return firstNumber - secondNumber;
                case Operation.Division:
                    if (secondNumber == 0)
                    {
                        MessageBox.Show("Cannot divide by zero");
                        return 0;
                    }
                    return firstNumber / secondNumber;
                case Operation.Multiplication:
                    return firstNumber * secondNumber;
            }
            return 0;
        }

        private void SetOperationBtnState(bool value)
        {
            btnAdd.Enabled = value;
            btnMultiplication.Enabled = value;
            btnDivision.Enabled = value;
            btnSubstraction.Enabled = value;
        }

        private void SetResultBtnState(bool value)
        {
            btnResult.Enabled = value;
        }
    }
}
