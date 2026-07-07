using MastermindClone;

const int MAX_ATTEMPTS = 10;

string passcode = MastermindHelper.GetNewPassword(4);
int currentAttempt = 1;

Console.WriteLine("*******************************************************************************************");
Console.WriteLine("** Welcome to Mastermind! You have 10 attempts to correctly guess the 4-digit password. **");
Console.WriteLine("*******************************************************************************************\n\n");



while (currentAttempt <= MAX_ATTEMPTS)
{
    Console.WriteLine("You have " + (MAX_ATTEMPTS - currentAttempt + 1) + " attempt(s) left.");
    string? userGuess = Console.ReadLine();
    MastermindHelper.OutcomeEnum validationResult = MastermindHelper.IsValidGuess(userGuess);
    if (validationResult == MastermindHelper.OutcomeEnum.Valid)
    {
        string comparison = MastermindHelper.ComparePasswords(passcode, userGuess!);
        if (comparison.Equals("++++"))
        {
            Console.WriteLine("You guessed correctly! The password was: " + passcode);
            break;
        }
        else
        {
            Console.WriteLine(comparison);
        }
        
        currentAttempt++;
    }
    else
    {
        // invalid guess
        Console.Write("Invalid Guess! ");
        Console.WriteLine(MastermindHelper.GetMessageFromOutcomeEnum(validationResult) + " Try Again.");
    }
}

if (currentAttempt > MAX_ATTEMPTS)
{
    Console.WriteLine("Out of guesses! Better luck next time. *sad trombone noise*");
    Console.WriteLine("The password was: " + passcode);
}

Console.WriteLine("\n\nPress any key to exit...");
Console.Read();