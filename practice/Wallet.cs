
public record WalletAccount(string AccountId,string OwnerName,decimal Balance, bool IsFrozen);


public class WalletService
{
    private readonly Dictionary<string, WalletAccount> _accounts = new(StringComparer.OrdinalIgnoreCase);
    private readonly decimal _dailyTransferLimit;

    public WalletService(decimal dailyTransferLimit)
    {
        if(dailyTransferLimit <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(dailyTransferLimit),"Daily transfer  limit should be non negative");

        }
        _dailyTransferLimit = dailyTransferLimit;

    }

    public void CreateAccount(string? accountId, string? ownerName, decimal initialDeposit)
    {
        if (string.IsNullOrWhiteSpace(accountId))
        {
            throw new ArgumentException("accountId is empty");
        }

        if (string.IsNullOrWhiteSpace(ownerName))
        {
            throw new ArgumentException("Owner name is empty");
        }
        if (initialDeposit < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(initialDeposit),"Initial deposit should be non negative");
        }
        accountId = accountId.Trim();
        ownerName = ownerName.Trim();
        var newaccount = new WalletAccount(accountId,ownerName,initialDeposit,false);

        if(!_accounts.TryAdd(accountId, newaccount))
        {
            throw new InvalidOperationException($"Possible duplicate key{accountId}");
        }

        
    }

    public void FreezeAccount(string? accountId)
    {
        if (string.IsNullOrWhiteSpace(accountId))
        {
            throw new ArgumentException("Account Id is null or empty");
        }

        accountId = accountId.Trim();
        

        if(_accounts.TryGetValue(accountId, out WalletAccount?  account))
        {
            if (!account.IsFrozen)
            {
                
                _accounts[accountId] = account with {IsFrozen = true};
            }
        }else
        {
            throw new KeyNotFoundException("Account id is invalid");
        }




    }

    public void Transfer(string? fromAccountId, string? toAccountId, decimal amount)
    {
        if(string.IsNullOrWhiteSpace(fromAccountId) || string.IsNullOrWhiteSpace(toAccountId))
        {
            throw new ArgumentException("Both from and to account id need to be filled");
            
        }
        fromAccountId = fromAccountId.Trim();
        toAccountId = toAccountId.Trim();

        if(fromAccountId.Equals(toAccountId, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Both accounts cannot be the same");
        }

        if(_accounts.TryGetValue(fromAccountId, out WalletAccount? fromaccount))
        {
            if(_accounts.TryGetValue(toAccountId, out WalletAccount? toaccount))
            {
                if (amount <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(amount),"Amount cannot be zero");
                }
                if(amount > _dailyTransferLimit)
                {
                    throw new InvalidOperationException("Amount exceeds daily transfer limit");
                }

                if(fromaccount.IsFrozen || toaccount.IsFrozen)
                {
                    throw new InvalidOperationException("One or both accounts status is frozen");
                }

                if(fromaccount.Balance < amount)
                {
                    throw new InvalidOperationException("Insufficient balance in sender account");
                }

                decimal frombalance = fromaccount.Balance - amount;
                decimal tobalance = toaccount.Balance + amount;

                _accounts[fromAccountId] = fromaccount with {Balance = frombalance};
                _accounts[toAccountId] = toaccount with {Balance = tobalance};
            }
            else
            {
                throw new KeyNotFoundException("Toaccount id doesnt exist");
            }
        }else
            {
                throw new KeyNotFoundException("Fromaccount id doesnt exist");
            }
    }


    public string GetAccountSummary(string? accountId)
    {
        if (string.IsNullOrWhiteSpace(accountId))
        {
            return "Invalid account ID.";
        }

        accountId = accountId.Trim();

        if(_accounts.TryGetValue(accountId, out WalletAccount? account))
        {
            return $"{account.OwnerName} ({account.AccountId}) - Balance: {account.Balance:F2} [{account.IsFrozen}]";
        }
        else
        {
            return "Account not found.";
        }
    }





}


// public record ExchangeRate(string Currency, decimal Rate);

// public class PricingFeedService
// {
//     // Simulated async network call that respects CancellationToken
//     public async Task<ExchangeRate> FetchRateAsync(string currency, CancellationToken ct = default)
//     {
//         // Task.Delay simulates network latency and throws OperationCanceledException if ct is canceled
//         await Task.Delay(300, ct);

//         return currency.ToUpperInvariant() switch
//         {
//             "KES" => new ExchangeRate("KES", 129.50m),
//             "EUR" => new ExchangeRate("EUR", 0.92m),
//             "GBP" => new ExchangeRate("GBP", 0.79m),
//             _ => throw new ArgumentException($"Unsupported currency: {currency}", nameof(currency))
//         };
//     }

//     // Concurrent execution with Task.WhenAll
//     public async Task<IReadOnlyList<ExchangeRate>> FetchAllRatesAsync(
//         IEnumerable<string> currencies,
//         CancellationToken ct = default)
//     {
//         // 1. Start all tasks without awaiting inside the loop
//         IEnumerable<Task<ExchangeRate>> tasks = currencies
//             .Select(c => FetchRateAsync(c, ct));

//         // 2. Await all of them concurrently (returns ExchangeRate[])
//         ExchangeRate[] results = await Task.WhenAll(tasks);
//         return results;
//     }
// }




