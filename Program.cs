// Account Details
        string accountNumber = "8026744735";
        int pin = 1111;
        int balance = 0;

        // Tracking variables
        int totalDeposits = 0;
        int totalWithdrawals = 0;
        int totalTransactions = 0;
        int withdrawalLimit = 0;

        Console.WriteLine("Welcome to Smart ATM");

        // LOGIN
        int attempts = 0;
        bool isLoggedIn = false;

        while (attempts < 3)
        {
            Console.Write("Enter Account Number: ");
            string acctInput = Console.ReadLine();

            Console.Write("Enter PIN: ");
            string pinInput = Console.ReadLine();

            // Validate PIN (must be number)
            if (!int.TryParse(pinInput, out int pinEntry))
            {
                Console.WriteLine("Invalid PIN. Numbers only.");
                continue;
            }

            // Compare account number as string
            if (acctInput == accountNumber && pinEntry == pin)
            {
                Console.WriteLine("Login successful!");
                isLoggedIn = true;
                break;
            }
            else
            {
                attempts++;
                Console.WriteLine("Invalid details. Try again.");
            }
        }

        if (!isLoggedIn)
        {
            Console.WriteLine("Too many attempts. Session locked.");
            return;
        }
        
        
        // MENU LOOP
    bool isRunning = true;

    while (isRunning)
    {
        Console.WriteLine("\nMenu:");
        Console.WriteLine("1. Deposit");
        Console.WriteLine("2. Withdraw");
        Console.WriteLine("3. Check Balance");
        Console.WriteLine("4. Exit");
        
        Console.Write("Select option: ");
            string optionInput = Console.ReadLine();

            if (!int.TryParse(optionInput, out int option))
            {
                Console.WriteLine("Invalid option.");
                continue;
            }

            switch (option)
            {
                case 1:
                    Console.Write("Enter deposit amount: ");
                    string depInput = Console.ReadLine();

                    if (!int.TryParse(depInput, out int depositAmount) || depositAmount <= 0)
                    {
                        Console.WriteLine("Invalid amount.");
                    }
                    else
                    {
                        balance += depositAmount;
                        totalDeposits += depositAmount;
                        totalTransactions++;

                        Console.WriteLine($"Deposit successful! New balance: {balance}");
                    }
                    break;

                case 2:
                    if (withdrawalLimit >= 3)
                    {
                        Console.WriteLine("Withdrawal limit reached.");
                        break;
                    }

                    Console.Write("Enter withdrawal amount: ");
                    string witInput = Console.ReadLine();

                    if (!int.TryParse(witInput, out int withdrawAmount) || withdrawAmount <= 0)
                    {
                        Console.WriteLine("Invalid amount.");
                    }
                    else if (withdrawAmount > balance)
                    {
                        Console.WriteLine("Insufficient balance!");
                    }
                    else
                    {
                        balance -= withdrawAmount;
                        totalWithdrawals += withdrawAmount;
                        totalTransactions++;
                        withdrawalLimit++;

                        Console.WriteLine($"Withdrawal successful! New balance: {balance}");
                    }
                    break;

                case 3:
                    Console.WriteLine($"Current balance: {balance}");
                    break;

                case 4:
                    Console.WriteLine("Thank you for using Smart ATM!");
                    isRunning = false;
                    break;

                case 999:
                    Console.WriteLine("\n--- Admin Summary ---");
                    Console.WriteLine($"Total Deposits: {totalDeposits}");
                    Console.WriteLine($"Total Withdrawals: {totalWithdrawals}");
                    Console.WriteLine($"Number of Transactions: {totalTransactions}");
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
    }




    