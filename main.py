def calculator():
    print("\n--- Simple Calculator ---")

    num1 = float(input("Enter first number: "))
    num2 = float(input("Enter second number: "))
    operation = input("Choose operation (+, -, *, /): ")

    if operation == "+":
        result = num1 + num2
    elif operation == "-":
        result = num1 - num2
    elif operation == "*":
        result = num1 * num2
    elif operation == "/":
        if num2 == 0:
            print("Error: Cannot divide by zero.")
            return
        result = num1 / num2
    else:
        print("Invalid operation.")
        return

    print("Result:", result)


def temperature_converter():
    print("\n--- Temperature Converter ---")

    choice = input("Enter C for Celsius to Fahrenheit or F for Fahrenheit to Celsius: ").upper()
    temperature = float(input("Enter temperature: "))

    if choice == "C":
        result = temperature * 1.8 + 32
        print(f"{temperature}°C = {result:.2f}°F")
    elif choice == "F":
        result = (temperature - 32) / 1.8
        print(f"{temperature}°F = {result:.2f}°C")
    else:
        print("Invalid choice.")


def student_grade_average():
    print("\n--- Student Grade Average ---")

    number_of_grades = int(input("Enter number of grades: "))

    if number_of_grades <= 0:
        print("Number of grades must be positive.")
        return

    total = 0

    for i in range(number_of_grades):
        grade = float(input(f"Enter grade {i + 1} (1-6): "))

        if grade < 1 or grade > 6:
            print("Invalid grade. Enter a grade between 1 and 6.")
            return

        total += grade

    average = total / number_of_grades

    print(f"Average: {average:.2f}")

    if average >= 3.0:
        print("The student passed.")
    else:
        print("The student failed.")


# Main Program
while True:
    print("\n========== MAIN MENU ==========")
    print("1. Simple Calculator")
    print("2. Temperature Converter")
    print("3. Student Grade Average")
    print("0. Exit")

    choice = input("Choose a task: ")

    if choice == "1":
        calculator()
    elif choice == "2":
        temperature_converter()
    elif choice == "3":
        student_grade_average()
    elif choice == "0":
        print("Goodbye!")
        break
    else:
        print("Invalid choice. Try again.")