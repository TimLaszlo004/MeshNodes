import matplotlib.pyplot as plt

# Read data from file
data = []
with open('test.txt', 'r') as file:
    for line in file:
        formatted = line.strip()
        try:
            first_value = float(formatted)
            if (first_value != 0):
                second_value = 1//first_value
                data.append((first_value, second_value))
        except ValueError:
            pass  # Skip lines with invalid data

# Separate the data into two lists for plotting
first_values = [item[0] for item in data]
second_values = [item[1] for item in data]
counter = list(range(1, len(data) + 1))

# Create the first plot
plt.figure(figsize=(10, 6))
plt.plot(counter, first_values, marker='o', label='First Value')
plt.title('First Value vs Counter')
plt.xlabel('Counter')
plt.ylabel('First Value (0-1)')
plt.grid(True)
plt.legend()

# Create the second plot
plt.figure(figsize=(10, 6))
plt.plot(counter, second_values, marker='o', label='Second Value', color='orange')
plt.title('Second Value vs Counter')
plt.xlabel('Counter')
plt.ylabel('Second Value (25-800)')
plt.grid(True)
plt.legend()

plt.show()
