// ========== EMPLOYEE DATA ==========

string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;


// ========== VALIDATION ==========

bool isValid = true;
string errorMessage = "";
if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}

if (isValid)
{
    // ========== CALCULATIONS ==========

    decimal netSales = grossSales - returnedProducts;
    decimal targetAchievement = (netSales / monthlyTarget) * 100;
    decimal commissionRate;
    decimal performanceBonus = 0m;
    string performanceStatus;

    if (targetAchievement >= 150)
    {
        performanceStatus = "Outstanding";
    }
    else if (targetAchievement >= 100)
    {
        performanceStatus = "Target Achieved";
    }
    else if (targetAchievement >= 50)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }

    if (targetAchievement >= 150 && returnRate <= 5)
    {
        performanceBonus = 2000m;
    }
    if (targetAchievement < 50)
    {
        commissionRate = 0m;
    }
    else if (targetAchievement < 100)
    {
        commissionRate = 0.02m;
    }
    else if (targetAchievement < 150)
    {
        commissionRate = 0.05m;
    }
    else
    {
        commissionRate = 0.08m;
    }

    decimal originalCommission = netSales * commissionRate;
    decimal returnRate = grossSales == 0
        ? 0m
        : (returnedProducts / grossSales) * 100;

    decimal commissionDeduction = 0m;

    if (returnRate > 10)
    {
        commissionDeduction = originalCommission * 0.50m;
    }

    decimal finalCommission = originalCommission - commissionDeduction;
    decimal performanceBonus = 0m;

    if (targetAchievement >= 150 && returnRate <= 5)
    {
        performanceBonus = 2000m;
    }

    decimal finalCompensation =
        basicSalary + finalCommission + performanceBonus;
    // ========== REPORT ==========

    Console.WriteLine("==================================================");
    Console.WriteLine("          MONTHLY COMPENSATION REPORT");


    Console.WriteLine("==================================================");
    Console.WriteLine("                 SALES REPORT");
    Console.WriteLine("==================================================");
    Console.WriteLine($"Employee Name                 : {employeeName}");
    Console.WriteLine($"Basic Salary                  : {basicSalary:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Gross Sales                   : {grossSales:N2} EGP");
    Console.WriteLine($"Returned Products             : {returnedProducts:N2} EGP");
    Console.WriteLine($"Net Sales                     : {netSales:N2} EGP");
    Console.WriteLine($"Monthly Target                : {monthlyTarget:N2} EGP");
    Console.WriteLine($"Target Achievement            : {targetAchievement:N2}%");
    Console.WriteLine($"Return Rate                   : {returnRate:N2}%");
    Console.WriteLine($"Commission Rate               : {commissionRate:P0}");
    Console.WriteLine($"Original Commission           : {originalCommission:N2} EGP");
    Console.WriteLine($"Commission Deduction          : {commissionDeduction:N2} EGP");
    Console.WriteLine($"Final Commission              : {finalCommission:N2} EGP");
    Console.WriteLine($"Performance Bonus             : {performanceBonus:N2} EGP");
    Console.WriteLine($"Performance Status             : {performanceStatus}");
    
}
else
{
    Console.WriteLine(errorMessage);
}