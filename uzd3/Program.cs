using ZhurnaluIerakstitajs;

// Izveido Calculator instanci ar ConsoleLogger, kas reģistrē ziņojumus konsolē.
var calc1 = new Calculator(new ConsoleLogger());
calc1.Add(2, 3); // Veic saskaitīšanu un izvada rezultātu konsolē.

Console.WriteLine(); // Tukša rinda, lai atdalītu izvadi.

// Izveido MemoryLogger instanci, kas saglabā ziņojumus atmiņā.
var memory = new MemoryLogger();
var calc2 = new Calculator(memory); // Izveido Calculator instanci ar MemoryLogger.
calc2.Add(10, 5); // Veic saskaitīšanu un saglabā ziņojumu atmiņā.
calc2.Add(1, 1); // Veic vēl vienu saskaitīšanu un saglabā ziņojumu atmiņā.

// Izvada visus saglabātos ziņojumus no MemoryLogger.
foreach (string line in memory.GetMessages())
{
    Console.WriteLine(line); // Izvada katru saglabāto ziņojumu konsolē.
}
