n = int(input("How many grades? "))
total = 0

for i in range(n):
    grade = float(input("Enter your grade: "))
    total += grade

average = total / n

print("Average: %.2f" % average)

if average >= 3:
    print("The student passed.")
else:
    print("The student failed.")