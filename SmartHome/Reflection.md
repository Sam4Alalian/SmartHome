- Vad är skillnaden mellan device is Washer och (Washer)device?
Device is washer checks the type, (Washer) device casts to a type.

- Varför fungerar washer.StartWash() när device.StartWash() inte gör det?
Because device.StartWash isn't defined inside object, that's why we have to cast it to the correct type.

- Vilka två metoder tror du att du måste ändra om du lägger till en kaffebryggare?
RunMorningRoutine(devices); - ReportAllEnergy(devices);

- When changing all start and stop methods to turn on and off and calling it directly from device the program doesn't compile because it's still checking the declared type which is still object.

- Without calling base.TurnOn(), only the overriden method excutes, so IsOn remains false.

- Vilken metod kunde du ta bort ur en subklass och fortfarande anropa? Varifrån kommer den kod som körs då?
I could remove TurnOff() and the same behaviour will stay because the classes inherit the implementation from the base class Appliance

- Varför går device.TurnOn() att kompilera nu när det inte fungerade i del 2?
Because device is now declared as Appliance, and TurnOn is implemented in that base class.

- Du använder samma anrop i varje varv. Vad avgör vilken metod som körs?
The type of object determines which overriden method is executed.

- Vilken kod kunde du ta bort ur morgonrutinen och rapporten?
All the if/else we had and explicit casts.

-A protected constructor can be accessed by sub classes, while private cannot be accessed.

- Varför passar virtual för GetInfo() och abstract för GetDailyEnergyUsage()?
Because alla appliances share common info (brand and room), while GetDailyEnergyUsage should be abstract because each appliance has it's own consumption and every class must implement it.

-Varför returnerar GetTotalDailyEnergyUsage() ett tal i stället för att själv skriva ut summan? Ge ett exempel på hur du skulle kunna använda talet igen.
Because we can use the number in different places for different functionalities such as showing the monthly bill.

- Adding gaming console class was easy because controller uses Appliance base class, I only need to create a new class and register it in main.

- Next run has a private setter so it will get a compilation error if we try to assign it outside of the class

- (Appliance device in _devices) device.Schedule(time); doesn't work in SmartHomeController because the subclacces implement the method required by the interface, not from the base class.

- Checking the interface inside SmartHomeController using is reduces duplicate code and make the controller easier to maintain and extend.