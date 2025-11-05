using
public string FizzBuzz(int number)
{
    string result = "";

    if (number % 3 == 0) result += "fizz";
    if (number % 5 == 0) result += "buzz";

    return string.IsNullOrEmpty(result) ? number.ToString() : result;
}
    
    