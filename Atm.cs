// დავალება: ბანკომატი (ATM). ლექცია 06, მეთოდები.

/*
ჩემი მეთოდები (სახელი და რას აკეთებს):
1) CheckPin - ამოწმებს მომხმარებლის მიერ შეყვანილ PIN-ს. სწორი PIN-ის შემთხვევაში - true; ცდების ამოწურვის შემთხვევაში - false.
2) ShowMenu - ბეჭდავს მთავარ მენიუს ეკრანზე; აბრუნებს მომხმარებლის მიერ არჩეულ მოქმედებას.
3) GetAmount - უზრუნველყოფს, მომხმარებელმა შეიყვანოს ვალიდური (0-ზე მეტი) რიცხვი
4) PrintBalance - ბეჭდავს არსებულ ბალანსს.
5) Deposit - იღებს შესატან თანხას, უმატებს ბალანსს (ref პარამეტრით) და ბეჭდავს განახლებულ ბალანსს.
6) Withdraw - ამოწმებს გასატანი თანხის შესაძლებლობას (10-ის ჯერადობა; შესაბამისი ბალანსის არსბობა); 
შესაბამისი პირობების შემთხვევაში აკლებს თანხას ბალანსს ref პარამეტრით, სხვა შემთხვევაში ბეჭდავს მიზეზ(ებ)ს.
 */


Console.OutputEncoding = System.Text.Encoding.UTF8; //


// 1. საწყისი მონაცემები

const string CorrectPin = "1234";
const int MaxAttempts = 3;
decimal balance = 500m;

// 2. PIN-ის შემოწმება

if (!CheckPin(CorrectPin, MaxAttempts))
{
    Console.WriteLine("ბარათი დაბლოკილია.");
    return;
}

bool isRunning = true;
while (isRunning)
{
    string? choice = ShowMenu();

    switch (choice)
    {
        case "1":
            PrintBalance(balance);
            break;
        case "2":
            Deposit(ref balance);
            break;
        case "3":
            Withdraw(ref balance);
            break;
        case "0":
            isRunning = false;
            break;
        default:
            Console.WriteLine("ასეთი მოქმედება არ არის.");
            break;
    }
}

static bool CheckPin(string correctPin, int maxAttempts)
{
    for (int i = 1; i <= maxAttempts; i++)
    {
        Console.Write("PIN კოდი: ");

        if (Console.ReadLine() == correctPin)
        {
            return true;
        }

        int left = maxAttempts - i;
        if (left > 0)
        {
            Console.WriteLine($"არასწორი PIN. დარჩა {left} ცდა");
        }
    }

    return false;
}


// 3. მენიუ
static string? ShowMenu()
{
    Console.WriteLine("1 - ბალანსი");
    Console.WriteLine("2 - თანხის შეტანა");
    Console.WriteLine("3 - თანხის გატანა");
    Console.WriteLine("0 - გასვლა");
    Console.Write("აირჩიე: ");
    return Console.ReadLine();
}

static decimal GetAmount(string message)
{
    while (true)
    {
        Console.Write(message);
        string? input = Console.ReadLine();

        if (decimal.TryParse(input, out decimal amount) && amount > 0)
        {
            return amount;
        }
        Console.WriteLine("გთხოვთ, შეიყვანოთ დადებითი რიცხვი.");
    }
}

static void PrintBalance(decimal balance)
{
    Console.WriteLine($"ბალანსი: {balance:F2} ₾");
}

// 4. თანხის შეყვანა
static void Deposit(ref decimal balance)
{
    decimal amount = GetAmount("რამდენი შეგაქვს: ");
    balance += amount;
    Console.WriteLine("თანხა ჩარიცხულია.");
    PrintBalance(balance);
}

// 5. თანხის გატანა

static void Withdraw(ref decimal balance)
{
    decimal amount = GetAmount("რამდენი გაგაქვს: ");
    bool isValid = true;

    if (amount % 10 != 0)
    {
        Console.WriteLine("თანხა უნდა იყოს 10-ის ჯერადი.");
        isValid = false;
    }

    if (amount > balance)
    {
        Console.WriteLine("ანგარიშზე არასაკმარისი თანხაა.");
        isValid = false;
    }

    if (!isValid)
    {
        return;
    }

    balance -= amount;
    Console.WriteLine("თანხა გაცემულია.");
    PrintBalance(balance);
}
