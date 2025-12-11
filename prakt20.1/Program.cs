using System;

public class NotEnoughMoneyException : Exception
{
    public decimal Balance { get; }
    public decimal RequiredAmount { get; }

    public NotEnoughMoneyException(decimal balance, decimal requiredAmount)
        : base($"Недостаточно средств! Баланс: {balance}, нужно: {requiredAmount}")
    {
        Balance = balance;
        RequiredAmount = requiredAmount;
    }
}

public class WrongPinException : Exception
{
    public int AttemptsLeft { get; }

    public WrongPinException(int attemptsLeft)
        : base($"Неверный PIN! Осталось попыток: {attemptsLeft}")
    {
        AttemptsLeft = attemptsLeft;
    }
}

public class ATM
{
    private decimal balance;
    private const int CorrectPin = 1234;
    private int pinAttempts = 3;

    public ATM(decimal initialBalance)
    {
        balance = initialBalance;
    }

    public void EnterPin(int pin)
    {
        if (pin != CorrectPin)
        {
            pinAttempts--;
            if (pinAttempts <= 0)
            {
                throw new InvalidOperationException("Карта заблокирована!");
            }
            throw new WrongPinException(pinAttempts);
        }
        pinAttempts = 3;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Сумма должна быть положительной");
        }

        if (amount > balance)
        {
            throw new NotEnoughMoneyException(balance, amount);
        }

        balance -= amount;
        Console.WriteLine($"Успешно снято {amount}. Новый баланс: {balance}");
    }

    public decimal GetBalance() => balance;
}