using System;
using System.Diagnostics.CodeAnalysis;

namespace Advanced._04_ExceptionHandling
{
    public class ResultPattern
    {
        public static void Run()
        {
            Console.WriteLine("--- Result Pattern Demo ---\n");

            ProcessTransfer(fromBalance: 5000m, amount: 1500m);
            ProcessTransfer(fromBalance: 500m, amount: 1500m);
            ProcessTransfer(fromBalance: 500m, amount: -50m);
        }

        private static void ProcessTransfer(decimal fromBalance, decimal amount)
        {
            Result<TransferReceipt> result = TransferFunds(fromBalance, amount);

            string output = result.Match(
                onSuccess: receipt => $"Success -> TxId: {receipt.TransactionId} | Remaining Balance: {receipt.RemainingBalance:N2}",
                onFailure: error => $"Failed  -> [{error.Code}] {error.Message}"
            );

            Console.WriteLine(output);
        }

        private static Result<TransferReceipt> TransferFunds(decimal balance, decimal amount)
        {
            if (amount <= 0)
            {
                return Result<TransferReceipt>.Failure(new Error("INVALID_AMOUNT", "Transfer amount must be greater than zero."));
            }

            if (amount > balance)
            {
                return Result<TransferReceipt>.Failure(new Error("INSUFFICIENT_FUNDS", $"Available balance ({balance:N2}) is less than {amount:N2}."));
            }

            var receipt = new TransferReceipt(Guid.NewGuid().ToString("N")[..8].ToUpper(), balance - amount);
            return Result<TransferReceipt>.Success(receipt);
        }

        private record Error(string Code, string Message);

        private record TransferReceipt(string TransactionId, decimal RemainingBalance);

        private sealed class Result<T> where T : notnull
        {
            [MemberNotNullWhen(true, nameof(Value))]
            [MemberNotNullWhen(false, nameof(Error))]
            public bool IsSuccess { get; }

            public T? Value { get; }
            public Error? Error { get; }

            private Result(T value)
            {
                IsSuccess = true;
                Value = value;
            }

            private Result(Error error)
            {
                IsSuccess = false;
                Error = error;
            }

            public static Result<T> Success(T value) => new(value);
            public static Result<T> Failure(Error error) => new(error);

            public TResult Match<TResult>(Func<T, TResult> onSuccess, Func<Error, TResult> onFailure)
                => IsSuccess ? onSuccess(Value) : onFailure(Error);
        }
    }
}
