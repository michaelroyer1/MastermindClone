using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MastermindClone
{
    public static class MastermindHelper
    {
        public enum OutcomeEnum
        {
            Valid,
            NotFourDigits,
            NotAllNumeric,
            NegativeNumber,
            DigitsOutOfRange,
            Null
        }

        public static string GetNewPassword(int length)
        {
            Random rand = new Random();
            string newPassword = string.Empty;

            for (int i = 0; i < length; i++)
            {
                newPassword += rand.Next(1, 6).ToString();
            }

            return newPassword;
        }

        public static OutcomeEnum IsValidGuess(string? currentGuess)
        {
            if (currentGuess == null)
            {
                return OutcomeEnum.Null;
            }
            else if (int.TryParse(currentGuess, out int result) == false)
            {
                return OutcomeEnum.NotAllNumeric;
            }
            else if (currentGuess.Length != 4)
            {
                return OutcomeEnum.NotFourDigits;
            }
            else if (result < 0)
            {
                return OutcomeEnum.NegativeNumber;
            }
            else if (currentGuess.Select(c => c - '0').ToArray().Any(i => (i < 1 || i > 6)))
            {
                return OutcomeEnum.DigitsOutOfRange;
            }
            else
            {
                return OutcomeEnum.Valid;
            }
        }

        public static string ComparePasswords(string password, string guess)
        {
            int exactCount = 0;
            int somewhereCount = 0;

            int[] possibleSomewheres = [ 0, 0, 0, 0, 0, 0, 0, 0 ];
            int[] numbersGuessed = [ 0, 0, 0, 0, 0, 0, 0, 0 ];

            // exact matches
            for (int i = 0; i < guess.Length; i++)
            {
                if (guess[i].Equals(password[i]))
                {
                    exactCount++;
                }
                else
                {
                    possibleSomewheres[password[i] - '0']++;
                    numbersGuessed[guess[i] - '0']++;
                }
            }

            // soft matches
            for (int i = 1; i < 7; i++)
            {
                if (possibleSomewheres[i] > 0 && numbersGuessed[i] > 0)
                {
                    somewhereCount += Math.Min(possibleSomewheres[i], numbersGuessed[i]);
                }
            }

            return new string('+', exactCount) + new string('-', somewhereCount);
        }

        public static string GetMessageFromOutcomeEnum(OutcomeEnum outcome)
        {
            switch (outcome)
            {
                case OutcomeEnum.NotFourDigits:
                    return "Passcode must be exactly 4 digits.";
                case OutcomeEnum.NotAllNumeric:
                    return "Passcode digits must all be numeric.";
                case OutcomeEnum.NegativeNumber:
                    return "Passcode cannot be a negative number. Nice Try.";
                case OutcomeEnum.DigitsOutOfRange:
                    return "Passcode digits must be between 1 and 6.";
                case OutcomeEnum.Null: 
                    return "Your guess was null... how did you manage that?";
                default: 
                    return "Passcode must be 4 digits, each digit ranging from 1 to 6.";
            }
        }
    }
}