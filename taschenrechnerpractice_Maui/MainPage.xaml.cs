namespace taschenrechnerpractice_Maui
{
    public partial class MainPage : ContentPage
    {

        private string _currentEntry = string.Empty;
        private string _operator;
        private double _firstNumber;
        private double _secondNumber;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnButtonClicked(object sender, EventArgs e)
        {
            Button button = sender as Button;
            string buttonText = button.Text;

            if (double.TryParse(buttonText, out double number) || buttonText == ".")
            {
                _currentEntry += buttonText;
                Display.Text = _currentEntry;
            }
            else
            {
                switch (buttonText)
                {
                    case "C":
                        Clear();
                        break;
                    case "=":
                        Calculate();
                        break;
                    default:
                        SetOperator(buttonText);
                        break;
                }
            }
        }

        private void Clear()
        {
            _currentEntry = string.Empty;
            _operator = string.Empty;
            _firstNumber = 0;
            _secondNumber = 0;
            Display.Text = "0";
        }

        private void SetOperator(string op)
        {
            if (!string.IsNullOrEmpty(_currentEntry))
            {
                _firstNumber = double.Parse(_currentEntry);
                _currentEntry = string.Empty;
            }
            _operator = op;
        }

        private void Calculate()
        {
            if (!string.IsNullOrEmpty(_currentEntry))
            {
                _secondNumber = double.Parse(_currentEntry);
                double result = 0;

                switch (_operator)
                {
                    case "+":
                        result = _firstNumber + _secondNumber;
                        break;
                    case "-":
                        result = _firstNumber - _secondNumber;
                        break;
                    case "*":
                        result = _firstNumber * _secondNumber;
                        break;
                    case "/":
                        result = _firstNumber / _secondNumber;
                        break;
                }

                Display.Text = result.ToString();
                _currentEntry = string.Empty;
                _operator = string.Empty;
            }

        }
    }

}
