// ========== EMPLOYEE DATA ==========

string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;


// ========== VALIDATION ==========

bool isValid = true;
string errorMessage = "";


if (isValid)
{
    // ========== CALCULATIONS ==========

    decimal netSales = grossSales - returnedProducts;
    decimal targetAchievement = (netSales / monthlyTarget) * 100;
    decimal commissionRate;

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
    // ========== REPORT ==========

    Console.WriteLine($"Employee Name: {employeeName}");
    Console.WriteLine($"Net Sales: {netSales}");
}
else
{
    Console.WriteLine(errorMessage);
}