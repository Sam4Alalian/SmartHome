- Vad är skillnaden mellan device is Washer och (Washer)device?
Device is washer checks the type, (Washer) device casts to a type.

- Varför fungerar washer.StartWash() när device.StartWash() inte gör det?
Because device.StartWash isn't defined inside object, that's why we have to cast it to the correct type.

- Vilka två metoder tror du att du måste ändra om du lägger till en kaffebryggare?
RunMorningRoutine(devices); - ReportAllEnergy(devices);

- When changing all start and stop methods to turn on and off and calling it directly from device the program doesn't compile because it's still checking the declared type which is still object.

- Without calling base.TurnOn(), only the overriden method excutes, so IsOn remains false.