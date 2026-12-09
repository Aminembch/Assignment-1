num1 = float(input("Enter the first number: "))
num2 = float(input("Enter the second number: "))
operations = input("Enter an operation (+, -, *, /): ")

if operations == "+":
    print("result:", num1 + num2)

elif operations == "-":
    print("result:", num1 - num2)

elif operations == "*":
    print("result:", num1 * num2)

elif operations == "/":
    if num2 != 0:
        print("result:", num1 / num2)
    else:
        print("Cannot divide by zero!!")

else:
    print("operation failed!!")