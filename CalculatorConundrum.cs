public static class SimpleCalculator
{
    public static string Calculate(int operand1, int operand2, string? operation)
{
    if (operation == null)
        throw new ArgumentNullException(nameof(operation));

    if (operation == "")
        throw new ArgumentException();

    if (operation == "+")
        return $"{operand1} + {operand2} = {operand1 + operand2}";

    if (operation == "*")
        return $"{operand1} * {operand2} = {operand1 * operand2}";

    try{
        if (operation == "/")
        return $"{operand1} / {operand2} = {operand1 / operand2}";
        }
        catch (DivideByZeroException){
            return "Division by zero is not allowed.";
        }
        
    throw new ArgumentOutOfRangeException(nameof(operation));
}
}
