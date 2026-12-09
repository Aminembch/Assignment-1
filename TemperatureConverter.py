choices = input("Choose C or F: ")

if choices == "C":
    celsius = float(input("Enter Celsius: "))
    fahrenheit = (celsius * 1.8) + 32
    print(fahrenheit, "°F")

elif choices == "F":
    fahrenheit = float(input("Enter Fahrenheit: "))
    celsius = (fahrenheit - 32) / 1.8
    print(celsius, "°C")

else:
    print("😑 you dumb enter C or F !!")