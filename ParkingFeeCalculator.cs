using System;

// ============================================================
//  Parking Fee Calculator – დავალება (04 – Conditions)
// ============================================================
//  კოდი დაწერეთ პირდაპირ ამ ფაილში, ქვემოთ მონიშნულ ადგილებში.
//  ახალი პროექტის (.csproj) შექმნა საჭირო არ არის.
//
//  გაშვება (.NET 10 SDK):
//    1. ეს ფაილი ჩადეთ ცალკე, ცარიელ საქაღალდეში
//       (იქ .csproj ფაილი არ უნდა იყოს).
//    2. გახსენით ტერმინალი ამ საქაღალდეში.
//    3. შეამოწმეთ ვერსია:   dotnet --version   (უნდა იყოს 10.x)
//    4. გაუშვით:            dotnet run ParkingFeeCalculator.cs
// ============================================================

// ₾ სიმბოლო კონსოლში სწორად რომ გამოჩნდეს
Console.OutputEncoding = System.Text.Encoding.UTF8;

// 1. const მნიშვნელობები (უფასო წუთები, ფასდაკლებები, ლიმიტები, ღამის საფასური...)
const int FreeMinutes = 15;
const int MinutesPerHour = 60;
const int MaxMinutes = 1440;
const int NightThresholdMinutes = 720;
const decimal NightServiceFee = 3.00m;
const decimal DailyMaxPrice = 20.00m;
const int WeekendDiscount = 50;
const int RegularCustomerDiscount = 10;
const int ElectricDiscount = 15;
const int MaxDiscount = 70;

// 2. მონაცემების შეყვანა და შემოწმება int.TryParse()-ით

// 1) ტრანსპორტის ტიპი
Console.Write("Vehicle Type (1-4): ");
if (!int.TryParse(Console.ReadLine(), out int vehicleType))
{
    Console.WriteLine("All inputs must be integers.");
    return;
}
if (vehicleType < 1 || vehicleType > 4)
{
    Console.WriteLine("Vehicle type must be between 1 and 4.");
    return;
}

// 2) კვირის დღე
Console.Write("Weekday (1-7): ");
if (!int.TryParse(Console.ReadLine(), out int weekday))
{
    Console.WriteLine("All inputs must be integers.");
    return;
}
if (weekday < 1 || weekday > 7)
{
    Console.WriteLine("Weekday must be between 1 and 7.");
    return;
}

// 3) პარკირების დრო
Console.Write("Parking Duration (minutes): ");
if (!int.TryParse(Console.ReadLine(), out int minutes))
{
    Console.WriteLine("All inputs must be integers.");
    return;
}
if (minutes < 1 || minutes > MaxMinutes)
{
    Console.WriteLine($"Parking duration must be between 1 and {MaxMinutes} minutes.");
    return;
}

// 4) მუდმივი მომხმარებელი
Console.Write("Regular Customer (1-Yes, 0-No): ");
if (!int.TryParse(Console.ReadLine(), out int regular))
{
    Console.WriteLine("All inputs must be integers.");
    return;
}
if (regular is not (0 or 1))
{
    Console.WriteLine("Regular customer value must be 1 or 0.");
    return;
}

// 5) ელექტროტრანსპორტი
Console.Write("Electric Vehicle (1-Yes, 0-No): ");
if (!int.TryParse(Console.ReadLine(), out int electric))
{
    Console.WriteLine("All inputs must be integers.");
    return;
}
if (electric is not (0 or 1))
{
    Console.WriteLine("Electric vehicle value must be 1 or 0.");
    return;
}


// 3. ტრანსპორტის სახელი და საათობრივი ტარიფი — switch expression

// ტრანსპორტის სახელი და ტარიფი (switch expression)
string vehicleName = vehicleType switch
{
    1 => "Car",
    2 => "Motorcycle",
    3 => "Bus",
    4 => "Truck",
    _ => "Unknown"
};

decimal hourlyRate = vehicleType switch
{
    1 => 2.00m,
    2 => 1.00m,
    3 => 5.00m,
    4 => 7.00m,
    _ => 0m
};

bool isWeekend = weekday is 6 or 7;
bool isRegular = regular == 1;
bool isElectric = electric == 1;
bool isHeavyVehicle = vehicleType is 3 or 4;



// 4. დაწყებული საათების დათვლა — %

// წესი 1 და 2 — დაწყებული საათები, პირველი 15 წუთი უფასოა
int chargedHours;
if (minutes <= FreeMinutes)
{
    chargedHours = 0;
}
else
{
    chargedHours = minutes / MinutesPerHour;
    if (minutes % MinutesPerHour != 0)
    {
        chargedHours++;
    }
}

decimal basePrice = chargedHours * hourlyRate;

// წესი 8 — ღამის მომსახურება (ემატება ფასდაკლებამდე)
decimal nightFee = 0m;
if (minutes > NightThresholdMinutes)
{
    nightFee = NightServiceFee;
}


// 5. ფასდაკლებები და დამატებითი პირობები — if / else, &&, ||, is

// წესი 3, 4, 5, 9 — ფასდაკლებები ემატება ერთმანეთს
int totalDiscount = 0;
if (isWeekend)
{
    totalDiscount += WeekendDiscount;
}
if (isRegular)
{
    totalDiscount += RegularCustomerDiscount;
}
if (isElectric && !isHeavyVehicle)
{
    totalDiscount += ElectricDiscount;
}

// წესი 6 — მაქსიმალური ფასდაკლება 70%
if (totalDiscount > MaxDiscount)
{
    totalDiscount = MaxDiscount;
}

decimal finalPrice = (basePrice + nightFee) * (100 - totalDiscount) / 100m;

// წესი 7 — დღიური მაქსიმუმი 20 ₾ (ფასდაკლების შემდეგ)
if (finalPrice > DailyMaxPrice)
{
    finalPrice = DailyMaxPrice;
}

finalPrice = Math.Round(finalPrice, 2, MidpointRounding.AwayFromZero);



// 6. შედეგის დაბეჭდვა — String Interpolation

// შედეგის გამოტანა
Console.WriteLine();
Console.WriteLine($"Vehicle: {vehicleName}");
Console.WriteLine($"Day Type: {(isWeekend ? "Weekend" : "Weekday")}");
Console.WriteLine($"Charged Hours: {chargedHours}");
Console.WriteLine();
Console.WriteLine($"Base Price: {basePrice:F2} ₾");
Console.WriteLine($"Night Service Fee: {nightFee:F2} ₾");
Console.WriteLine($"Total Discount: {totalDiscount}%");
Console.WriteLine();
Console.WriteLine($"Final Price: {finalPrice:F2} ₾");

