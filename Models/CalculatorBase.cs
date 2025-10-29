
public class CalculatorBase
{
  
    public char[] Operators = ['+', '-', '*', '/', '='];
    public double Operation(double num1, char operator1, double num2)

  {
 
    if (!Operators.Contains(operator1))
       throw new ArgumentException("Operator is not valid");

    switch (operator1)
    {
      case  '+':
        return num1 + num2;

      case '-':
        return num1 - num2;

      case '*':
        return num1 * num2;

      case '/':
        if (num2 == 0) throw new DivideByZeroException("Cannot divide by zero.");
        return num1 / num2;

      case '=':
        return num1;
        
      default:
      throw new InvalidOperationException("Unknown operator.");
    }


  }

}
